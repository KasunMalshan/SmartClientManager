using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SmartClientManager.Helpers;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Provides in-memory client management with strict input validation, duplicate ID prevention,
    /// storage-order preservation, and service-layer role authorization.
    /// </summary>
    public class ClientService : IClientService
    {
        private readonly List<Client> _clients = new();
        private readonly IAuthenticationService _authenticationService;

        public ClientService(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
        }

        public string GenerateNextClientId()
        {
            int nextNumber = 1;

            foreach (Client client in _clients)
            {
                if (client.ClientId.StartsWith("CL-", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(client.ClientId.Substring(3), out int parsedNumber) &&
                    parsedNumber >= nextNumber)
                {
                    nextNumber = parsedNumber + 1;
                }
            }

            string candidate;
            do
            {
                candidate = $"CL-{nextNumber:D4}";
                nextNumber++;
            }
            while (ExistsById(candidate));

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

            if (ExistsById(client.ClientId))
            {
                throw new InvalidOperationException($"A client with ID '{client.ClientId}' already exists.");
            }

            Client storedCopy = client.Clone();
            if (storedCopy.RegisteredAt == default)
            {
                storedCopy.RegisteredAt = DateTime.Now;
            }

            storedCopy.UpdatedAt = storedCopy.RegisteredAt;
            _clients.Add(storedCopy);
        }

        public void UpdateClient(Client updatedClient)
        {
            _authenticationService.EnsureCanUpdateClients();

            if (updatedClient is null)
            {
                throw new ArgumentNullException(nameof(updatedClient));
            }

            ValidateClientModel(updatedClient);

            int index = _clients.FindIndex(c =>
                string.Equals(c.ClientId, updatedClient.ClientId, StringComparison.OrdinalIgnoreCase));

            if (index < 0)
            {
                throw new KeyNotFoundException($"No client was found with ID '{updatedClient.ClientId}'.");
            }

            Client existing = _clients[index];
            Client replacement = updatedClient.Clone();
            replacement.RegisteredAt = existing.RegisteredAt;
            replacement.UpdatedAt = DateTime.Now;

            _clients[index] = replacement;
        }

        public bool DeleteClient(string clientId)
        {
            _authenticationService.EnsureCanDeleteClients();

            if (string.IsNullOrWhiteSpace(clientId))
            {
                throw new ArgumentException("Client ID is required for deletion.", nameof(clientId));
            }

            int index = _clients.FindIndex(c =>
                string.Equals(c.ClientId, clientId.Trim(), StringComparison.OrdinalIgnoreCase));

            if (index < 0)
            {
                return false;
            }

            _clients.RemoveAt(index);
            return true;
        }

        public Client? GetClientById(string clientId)
        {
            _authenticationService.EnsureCanSearchClients();

            if (string.IsNullOrWhiteSpace(clientId))
            {
                return null;
            }

            Client? found = _clients.FirstOrDefault(c =>
                string.Equals(c.ClientId, clientId.Trim(), StringComparison.OrdinalIgnoreCase));

            return found?.Clone();
        }

        public IReadOnlyList<Client> GetAllClients(bool orderByName = false)
        {
            _authenticationService.EnsureCanSearchClients();

            IEnumerable<Client> source = orderByName
                ? _clients.OrderBy(c => c.ClientName, StringComparer.OrdinalIgnoreCase)
                          .ThenBy(c => c.ClientId, StringComparer.OrdinalIgnoreCase)
                : _clients;

            return source.Select(c => c.Clone()).ToList();
        }

        public IReadOnlyList<Client> SearchByClientId(string clientIdQuery)
        {
            _authenticationService.EnsureCanSearchClients();

            if (string.IsNullOrWhiteSpace(clientIdQuery))
            {
                return GetAllClients();
            }

            string normalized = clientIdQuery.Trim();
            return _clients
                .Where(c => c.ClientId.Contains(normalized, StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Clone())
                .ToList();
        }

        public IReadOnlyList<Client> SearchByName(string partialName)
        {
            _authenticationService.EnsureCanSearchClients();

            if (string.IsNullOrWhiteSpace(partialName))
            {
                return GetAllClients();
            }

            string normalized = partialName.Trim();
            return _clients
                .Where(c => c.ClientName.Contains(normalized, StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Clone())
                .ToList();
        }

        public IReadOnlyList<Client> SearchByCategory(ProductCategory category)
        {
            _authenticationService.EnsureCanSearchClients();

            return _clients
                .Where(c => c.Category == category)
                .Select(c => c.Clone())
                .ToList();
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

            _clients.Clear();
            _clients.AddRange(validated);
        }

        public int GetTotalClientCount()
        {
            _authenticationService.EnsureCanSearchClients();
            return _clients.Count;
        }

        public IReadOnlyDictionary<ProductCategory, int> GetCategoryBreakdown()
        {
            _authenticationService.EnsureCanSearchClients();

            var counts = new Dictionary<ProductCategory, int>();
            foreach (ProductCategory category in Enum.GetValues<ProductCategory>())
            {
                counts[category] = 0;
            }

            foreach (Client client in _clients)
            {
                counts[client.Category]++;
            }

            return counts;
        }

        private IReadOnlyList<Client> SearchCombined(string? textQuery)
        {
            if (string.IsNullOrWhiteSpace(textQuery))
            {
                return GetAllClients();
            }

            string normalized = textQuery.Trim();
            return _clients
                .Where(c =>
                    c.ClientId.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                    c.ClientName.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                    c.CategoryDisplay.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(normalized, StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Clone())
                .ToList();
        }

        private bool ExistsById(string clientId)
        {
            return _clients.Any(c =>
                string.Equals(c.ClientId, clientId.Trim(), StringComparison.OrdinalIgnoreCase));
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
