using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SmartClientManager.Helpers;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Serializes client records to CSV or JSON completely in memory, encrypts the payload
    /// with AES-256 via <see cref="IEncryptionService"/> before writing, and enforces Admin-only access.
    /// </summary>
    public class FileService : IFileService
    {
        private static readonly string[] CsvHeaders =
        {
            "ClientId",
            "ClientName",
            "Address",
            "PhoneNumber",
            "Email",
            "Category",
            "RegisteredAt",
            "UpdatedAt"
        };

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        private readonly IAuthenticationService _authenticationService;
        private readonly IEncryptionService _encryptionService;

        public FileService(IAuthenticationService authenticationService, IEncryptionService encryptionService)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
            _encryptionService = encryptionService
                ?? throw new ArgumentNullException(nameof(encryptionService));
        }

        public void SaveClients(
            string filePath,
            IReadOnlyList<Client> clients,
            ClientFileFormat format,
            string encryptionPassword)
        {
            _authenticationService.EnsureCanManageFiles();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Target file path cannot be empty.", nameof(filePath));
            }

            if (clients is null)
            {
                throw new ArgumentNullException(nameof(clients));
            }

            if (!ValidationHelper.IsValidEncryptionPassword(encryptionPassword))
            {
                throw new ArgumentException("Encryption password must be at least 6 characters long.", nameof(encryptionPassword));
            }

            // Serialize strictly in memory so unencrypted client data never touches disk.
            string serializedPayload = format switch
            {
                ClientFileFormat.Csv => SerializeToCsv(clients),
                ClientFileFormat.Json => SerializeToJson(clients),
                _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported file format.")
            };

            byte[] plainBytes = Encoding.UTF8.GetBytes(serializedPayload);
            byte[] encryptedBytes = _encryptionService.Encrypt(plainBytes, encryptionPassword);

            string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllBytes(filePath, encryptedBytes);
        }

        public IReadOnlyList<Client> LoadClients(
            string filePath,
            ClientFileFormat expectedFormat,
            string encryptionPassword)
        {
            _authenticationService.EnsureCanManageFiles();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Source file path cannot be empty.", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' could not be found.", filePath);
            }

            if (string.IsNullOrWhiteSpace(encryptionPassword))
            {
                throw new ArgumentException("Decryption password is required.", nameof(encryptionPassword));
            }

            byte[] encryptedBytes = File.ReadAllBytes(filePath);
            byte[] plainBytes = _encryptionService.Decrypt(encryptedBytes, encryptionPassword);
            string decryptedText = Encoding.UTF8.GetString(plainBytes);

            return expectedFormat switch
            {
                ClientFileFormat.Csv => DeserializeFromCsv(decryptedText),
                ClientFileFormat.Json => DeserializeFromJson(decryptedText),
                _ => throw new ArgumentOutOfRangeException(nameof(expectedFormat), expectedFormat, "Unsupported file format.")
            };
        }

        private static string SerializeToCsv(IReadOnlyList<Client> clients)
        {
            var sb = new StringBuilder();
            sb.AppendLine(CsvHelper.FormatRow(CsvHeaders));

            foreach (Client client in clients)
            {
                sb.AppendLine(CsvHelper.FormatRow(new[]
                {
                    client.ClientId,
                    client.ClientName,
                    client.Address,
                    client.PhoneNumber,
                    client.Email,
                    client.CategoryDisplay,
                    client.RegisteredAt.ToString("O", CultureInfo.InvariantCulture),
                    client.UpdatedAt.ToString("O", CultureInfo.InvariantCulture)
                }));
            }

            return sb.ToString();
        }

        private static IReadOnlyList<Client> DeserializeFromCsv(string csvContent)
        {
            string trimmedStart = csvContent.TrimStart();
            if (trimmedStart.StartsWith("[") || trimmedStart.StartsWith("{"))
            {
                throw new InvalidDataException("The decrypted content appears to be JSON rather than the selected CSV format.");
            }

            List<List<string>> rows = CsvHelper.ParseCsv(csvContent);
            if (rows.Count == 0)
            {
                throw new InvalidDataException("The decrypted CSV file does not contain a header row.");
            }

            List<string> headerRow = rows[0];
            if (headerRow.Count != CsvHeaders.Length)
            {
                throw new InvalidDataException("Invalid CSV column count. Expected Smart Client Manager CSV columns.");
            }

            for (int i = 0; i < CsvHeaders.Length; i++)
            {
                if (!string.Equals(headerRow[i].Trim(), CsvHeaders[i], StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException($"Invalid CSV header column '{headerRow[i]}' (expected '{CsvHeaders[i]}').");
                }
            }

            var clients = new List<Client>();
            var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int rowIndex = 1; rowIndex < rows.Count; rowIndex++)
            {
                List<string> row = rows[rowIndex];
                if (row.Count != CsvHeaders.Length)
                {
                    throw new InvalidDataException($"CSV row {rowIndex + 1} has {row.Count} columns instead of {CsvHeaders.Length}.");
                }

                if (!ProductCategoryExtensions.TryParseCategory(row[5], out ProductCategory category))
                {
                    throw new InvalidDataException($"Invalid product category '{row[5]}' on CSV row {rowIndex + 1}.");
                }

                if (!DateTime.TryParse(row[6], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime registeredAt))
                {
                    throw new InvalidDataException($"Invalid registration timestamp on CSV row {rowIndex + 1}.");
                }

                if (!DateTime.TryParse(row[7], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime updatedAt))
                {
                    throw new InvalidDataException($"Invalid update timestamp on CSV row {rowIndex + 1}.");
                }

                var client = new Client(
                    row[0],
                    row[1],
                    row[2],
                    row[3],
                    row[4],
                    category,
                    registeredAt,
                    updatedAt);

                if (!seenIds.Add(client.ClientId))
                {
                    throw new InvalidDataException($"Duplicate Client ID '{client.ClientId}' found in CSV file.");
                }

                clients.Add(client);
            }

            return clients;
        }

        private static string SerializeToJson(IReadOnlyList<Client> clients)
        {
            var payload = new ClientFilePayload
            {
                FormatVersion = "1.0",
                ExportedAtUtc = DateTime.UtcNow,
                Clients = new List<ClientFileRecord>(clients.Count)
            };

            foreach (Client client in clients)
            {
                payload.Clients.Add(new ClientFileRecord
                {
                    ClientId = client.ClientId,
                    ClientName = client.ClientName,
                    Address = client.Address,
                    PhoneNumber = client.PhoneNumber,
                    Email = client.Email,
                    Category = client.CategoryDisplay,
                    RegisteredAt = client.RegisteredAt,
                    UpdatedAt = client.UpdatedAt
                });
            }

            return JsonSerializer.Serialize(payload, JsonOptions);
        }

        private static IReadOnlyList<Client> DeserializeFromJson(string jsonContent)
        {
            ClientFilePayload? payload;
            try
            {
                payload = JsonSerializer.Deserialize<ClientFilePayload>(jsonContent, JsonOptions);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("The decrypted content is not valid JSON for the selected JSON format.", ex);
            }

            if (payload?.Clients is null)
            {
                throw new InvalidDataException("The decrypted JSON file is missing the required client list.");
            }

            var clients = new List<Client>(payload.Clients.Count);
            var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (ClientFileRecord record in payload.Clients)
            {
                if (!ProductCategoryExtensions.TryParseCategory(record.Category, out ProductCategory category))
                {
                    throw new InvalidDataException($"Invalid product category '{record.Category}' in JSON file.");
                }

                var client = new Client(
                    record.ClientId ?? string.Empty,
                    record.ClientName ?? string.Empty,
                    record.Address ?? string.Empty,
                    record.PhoneNumber ?? string.Empty,
                    record.Email ?? string.Empty,
                    category,
                    record.RegisteredAt == default ? DateTime.Now : record.RegisteredAt,
                    record.UpdatedAt == default ? DateTime.Now : record.UpdatedAt);

                if (!seenIds.Add(client.ClientId))
                {
                    throw new InvalidDataException($"Duplicate Client ID '{client.ClientId}' found in JSON file.");
                }

                clients.Add(client);
            }

            return clients;
        }

        private sealed class ClientFilePayload
        {
            [JsonPropertyName("formatVersion")]
            public string? FormatVersion { get; set; }

            [JsonPropertyName("exportedAtUtc")]
            public DateTime ExportedAtUtc { get; set; }

            [JsonPropertyName("clients")]
            public List<ClientFileRecord>? Clients { get; set; }
        }

        private sealed class ClientFileRecord
        {
            [JsonPropertyName("clientId")]
            public string? ClientId { get; set; }

            [JsonPropertyName("clientName")]
            public string? ClientName { get; set; }

            [JsonPropertyName("address")]
            public string? Address { get; set; }

            [JsonPropertyName("phoneNumber")]
            public string? PhoneNumber { get; set; }

            [JsonPropertyName("email")]
            public string? Email { get; set; }

            [JsonPropertyName("category")]
            public string? Category { get; set; }

            [JsonPropertyName("registeredAt")]
            public DateTime RegisteredAt { get; set; }

            [JsonPropertyName("updatedAt")]
            public DateTime UpdatedAt { get; set; }
        }
    }
}
