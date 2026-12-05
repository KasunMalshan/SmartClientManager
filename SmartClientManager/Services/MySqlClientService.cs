using System;
using System.Collections.Generic;
using System.IO;
using MySqlConnector;
using SmartClientManager.Helpers;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// MySQL-backed <see cref="IClientService"/> implementation using parameterized queries,
    /// preserving original storage order via <c>storage_order</c> and enforcing service-layer role permissions.
    /// </summary>
    public class MySqlClientService : IClientService
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly string _connectionString;

        public MySqlClientService(IAuthenticationService authenticationService, string connectionString)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("MySQL connection string cannot be empty.", nameof(connectionString));
            }

            _connectionString = connectionString;
        }

        public string GenerateNextClientId()
        {
            int nextNumber = 1;
            var existingIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using var cmd = new MySqlCommand("SELECT client_id FROM clients;", conn);
                using MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader.GetString(0);
                    existingIds.Add(id);

                    if (id.StartsWith("CL-", StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(id.Substring(3), out int parsed) &&
                        parsed >= nextNumber)
                    {
                        nextNumber = parsed + 1;
                    }
                }
            }

            string candidate;
            do
            {
                candidate = $"CL-{nextNumber:D4}";
                nextNumber++;
            }
            while (existingIds.Contains(candidate));

            return candidate;
        }

        public void AddClient(Client client)
        {
            _authenticationService.EnsureCanAddClients();

            if (client is null)
            {
                throw new ArgumentNullException(nameof(client));
            }

            ValidateClientModel(client);

            DateTime registeredAt = client.RegisteredAt == default ? DateTime.Now : client.RegisteredAt;
            DateTime updatedAt = registeredAt;

            const string sql = @"
                INSERT INTO clients (client_id, client_name, address, phone_number, email, category, registered_at, updated_at)
                VALUES (@clientId, @clientName, @address, @phoneNumber, @email, @category, @registeredAt, @updatedAt);";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@clientId", client.ClientId);
            cmd.Parameters.AddWithValue("@clientName", client.ClientName);
            cmd.Parameters.AddWithValue("@address", client.Address);
            cmd.Parameters.AddWithValue("@phoneNumber", client.PhoneNumber);
            cmd.Parameters.AddWithValue("@email", client.Email);
            cmd.Parameters.AddWithValue("@category", client.CategoryDisplay);
            cmd.Parameters.AddWithValue("@registeredAt", registeredAt);
            cmd.Parameters.AddWithValue("@updatedAt", updatedAt);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException($"A client with ID '{client.ClientId}' already exists.", ex);
            }
        }

        public void UpdateClient(Client updatedClient)
        {
            _authenticationService.EnsureCanUpdateClients();

            if (updatedClient is null)
            {
                throw new ArgumentNullException(nameof(updatedClient));
            }

            ValidateClientModel(updatedClient);

            const string sql = @"
                UPDATE clients
                SET client_name = @clientName,
                    address = @address,
                    phone_number = @phoneNumber,
                    email = @email,
                    category = @category,
                    updated_at = @updatedAt
                WHERE UPPER(client_id) = UPPER(@clientId);";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@clientId", updatedClient.ClientId);
            cmd.Parameters.AddWithValue("@clientName", updatedClient.ClientName);
            cmd.Parameters.AddWithValue("@address", updatedClient.Address);
            cmd.Parameters.AddWithValue("@phoneNumber", updatedClient.PhoneNumber);
            cmd.Parameters.AddWithValue("@email", updatedClient.Email);
            cmd.Parameters.AddWithValue("@category", updatedClient.CategoryDisplay);
            cmd.Parameters.AddWithValue("@updatedAt", DateTime.Now);

            int affected = cmd.ExecuteNonQuery();
            if (affected == 0)
            {
                throw new KeyNotFoundException($"No client was found with ID '{updatedClient.ClientId}'.");
            }
        }

        public bool DeleteClient(string clientId)
        {
            _authenticationService.EnsureCanDeleteClients();

            if (string.IsNullOrWhiteSpace(clientId))
            {
                throw new ArgumentException("Client ID is required for deletion.", nameof(clientId));
            }

            const string sql = "DELETE FROM clients WHERE UPPER(client_id) = UPPER(@clientId);";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@clientId", clientId.Trim());

            return cmd.ExecuteNonQuery() > 0;
        }

        public Client? GetClientById(string clientId)
        {
            _authenticationService.EnsureCanSearchClients();

            if (string.IsNullOrWhiteSpace(clientId))
            {
                return null;
            }

            const string sql = @"
                SELECT client_id, client_name, address, phone_number, email, category, registered_at, updated_at
                FROM clients
                WHERE UPPER(client_id) = UPPER(@clientId)
                LIMIT 1;";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@clientId", clientId.Trim());

            using MySqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? ReadClient(reader) : null;
        }

        public IReadOnlyList<Client> GetAllClients(bool orderByName = false)
        {
            _authenticationService.EnsureCanSearchClients();

            string orderClause = orderByName
                ? "ORDER BY client_name ASC, client_id ASC"
                : "ORDER BY storage_order ASC";

            string sql = $@"
                SELECT client_id, client_name, address, phone_number, email, category, registered_at, updated_at
                FROM clients
                {orderClause};";

            return ExecuteClientListQuery(sql, null);
        }

        public IReadOnlyList<Client> SearchByClientId(string clientIdQuery)
        {
            _authenticationService.EnsureCanSearchClients();

            if (string.IsNullOrWhiteSpace(clientIdQuery))
            {
                return GetAllClients();
            }

            const string sql = @"
                SELECT client_id, client_name, address, phone_number, email, category, registered_at, updated_at
                FROM clients
                WHERE LOWER(client_id) LIKE LOWER(@pattern) ESCAPE '\\'
                ORDER BY storage_order ASC;";

            string pattern = $"%{EscapeLikePattern(clientIdQuery.Trim())}%";
            return ExecuteClientListQuery(sql, cmd => cmd.Parameters.AddWithValue("@pattern", pattern));
        }

        public IReadOnlyList<Client> SearchByName(string partialName)
        {
            _authenticationService.EnsureCanSearchClients();

            if (string.IsNullOrWhiteSpace(partialName))
            {
                return GetAllClients();
            }

            const string sql = @"
                SELECT client_id, client_name, address, phone_number, email, category, registered_at, updated_at
                FROM clients
                WHERE LOWER(client_name) LIKE LOWER(@pattern) ESCAPE '\\'
                ORDER BY storage_order ASC;";

            string pattern = $"%{EscapeLikePattern(partialName.Trim())}%";
            return ExecuteClientListQuery(sql, cmd => cmd.Parameters.AddWithValue("@pattern", pattern));
        }

        public IReadOnlyList<Client> SearchByCategory(ProductCategory category)
        {
            _authenticationService.EnsureCanSearchClients();

            const string sql = @"
                SELECT client_id, client_name, address, phone_number, email, category, registered_at, updated_at
                FROM clients
                WHERE category = @category
                ORDER BY storage_order ASC;";

            return ExecuteClientListQuery(sql, cmd => cmd.Parameters.AddWithValue("@category", category.ToDisplayName()));
        }

        public IReadOnlyList<Client> Search(
            ClientSearchType searchType,
            string? textQuery = null,
            ProductCategory? category = null)
        {
            _authenticationService.EnsureCanSearchClients();

            return searchType switch
            {
                ClientSearchType.ClientId => SearchByClientId(textQuery ?? string.Empty),
                ClientSearchType.ClientName => SearchByName(textQuery ?? string.Empty),
                ClientSearchType.ProductCategory => category.HasValue
                    ? SearchByCategory(category.Value)
                    : GetAllClients(),
                _ => SearchCombined(textQuery)
            };
        }

        public void ReplaceAllClients(IEnumerable<Client> clients)
        {
            _authenticationService.EnsureCanManageFiles();

            if (clients is null)
            {
                throw new ArgumentNullException(nameof(clients));
            }

            var validated = new List<Client>();
            var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Client client in clients)
            {
                if (client is null)
                {
                    throw new InvalidDataException("Loaded data contains a null client entry.");
                }

                ValidateClientModel(client);

                if (!seenIds.Add(client.ClientId))
                {
                    throw new InvalidDataException($"Loaded data contains duplicate Client ID '{client.ClientId}'.");
                }

                validated.Add(client.Clone());
            }

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using MySqlTransaction transaction = conn.BeginTransaction();

            try
            {
                using (var deleteCmd = new MySqlCommand("DELETE FROM clients;", conn, transaction))
                {
                    deleteCmd.ExecuteNonQuery();
                }

                const string insertSql = @"
                    INSERT INTO clients (client_id, client_name, address, phone_number, email, category, registered_at, updated_at)
                    VALUES (@clientId, @clientName, @address, @phoneNumber, @email, @category, @registeredAt, @updatedAt);";

                foreach (Client client in validated)
                {
                    using var insertCmd = new MySqlCommand(insertSql, conn, transaction);
                    insertCmd.Parameters.AddWithValue("@clientId", client.ClientId);
                    insertCmd.Parameters.AddWithValue("@clientName", client.ClientName);
                    insertCmd.Parameters.AddWithValue("@address", client.Address);
                    insertCmd.Parameters.AddWithValue("@phoneNumber", client.PhoneNumber);
                    insertCmd.Parameters.AddWithValue("@email", client.Email);
                    insertCmd.Parameters.AddWithValue("@category", client.CategoryDisplay);
                    insertCmd.Parameters.AddWithValue("@registeredAt", client.RegisteredAt == default ? DateTime.Now : client.RegisteredAt);
                    insertCmd.Parameters.AddWithValue("@updatedAt", client.UpdatedAt == default ? DateTime.Now : client.UpdatedAt);
                    insertCmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public int GetTotalClientCount()
        {
            _authenticationService.EnsureCanSearchClients();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using var cmd = new MySqlCommand("SELECT COUNT(*) FROM clients;", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public IReadOnlyDictionary<ProductCategory, int> GetCategoryBreakdown()
        {
            _authenticationService.EnsureCanSearchClients();

            var counts = new Dictionary<ProductCategory, int>();
            foreach (ProductCategory category in Enum.GetValues<ProductCategory>())
            {
                counts[category] = 0;
            }

            const string sql = "SELECT category, COUNT(*) FROM clients GROUP BY category;";

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string rawCategory = reader.GetString(0);
                int count = Convert.ToInt32(reader.GetValue(1));
                if (ProductCategoryExtensions.TryParseCategory(rawCategory, out ProductCategory category))
                {
                    counts[category] = count;
                }
            }

            return counts;
        }

        private IReadOnlyList<Client> SearchCombined(string? textQuery)
        {
            if (string.IsNullOrWhiteSpace(textQuery))
            {
                return GetAllClients();
            }

            const string sql = @"
                SELECT client_id, client_name, address, phone_number, email, category, registered_at, updated_at
                FROM clients
                WHERE LOWER(client_id) LIKE LOWER(@pattern) ESCAPE '\\'
                   OR LOWER(client_name) LIKE LOWER(@pattern) ESCAPE '\\'
                   OR LOWER(category) LIKE LOWER(@pattern) ESCAPE '\\'
                   OR LOWER(email) LIKE LOWER(@pattern) ESCAPE '\\'
                ORDER BY storage_order ASC;";

            string pattern = $"%{EscapeLikePattern(textQuery.Trim())}%";
            return ExecuteClientListQuery(sql, cmd => cmd.Parameters.AddWithValue("@pattern", pattern));
        }

        private IReadOnlyList<Client> ExecuteClientListQuery(string sql, Action<MySqlCommand>? bindParameters)
        {
            var results = new List<Client>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            bindParameters?.Invoke(cmd);

            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(ReadClient(reader));
            }

            return results;
        }

        private static Client ReadClient(MySqlDataReader reader)
        {
            string clientId = reader.GetString(0);
            string clientName = reader.GetString(1);
            string address = reader.GetString(2);
            string phone = reader.GetString(3);
            string email = reader.GetString(4);
            string categoryText = reader.GetString(5);
            DateTime registeredAt = reader.GetDateTime(6);
            DateTime updatedAt = reader.GetDateTime(7);

            ProductCategory category = ProductCategoryExtensions.TryParseCategory(categoryText, out ProductCategory parsed)
                ? parsed
                : ProductCategory.Software;

            return new Client(clientId, clientName, address, phone, email, category, registeredAt, updatedAt);
        }

        private static string EscapeLikePattern(string input)
        {
            return input
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
        }

        private static void ValidateClientModel(Client client)
        {
            IReadOnlyList<string> errors = ValidationHelper.ValidateClientInputs(
                client.ClientId,
                client.ClientName,
                client.Address,
                client.PhoneNumber,
                client.Email);

            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join(Environment.NewLine, errors));
            }
        }
    }
}
