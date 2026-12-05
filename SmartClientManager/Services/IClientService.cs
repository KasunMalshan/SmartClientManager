using System.Collections.Generic;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Search criteria modes supported by client search.
    /// </summary>
    public enum ClientSearchType
    {
        All = 0,
        ClientId = 1,
        ClientName = 2,
        ProductCategory = 3
    }

    /// <summary>
    /// Contract for managing client registration, search, updates, and deletion.
    /// </summary>
    public interface IClientService
    {
        string GenerateNextClientId();
        void AddClient(Client client);
        void UpdateClient(Client updatedClient);
        bool DeleteClient(string clientId);
        Client? GetClientById(string clientId);
        IReadOnlyList<Client> GetAllClients(bool orderByName = false);
        IReadOnlyList<Client> SearchByClientId(string clientIdQuery);
        IReadOnlyList<Client> SearchByName(string partialName);
        IReadOnlyList<Client> SearchByCategory(ProductCategory category);
        IReadOnlyList<Client> Search(ClientSearchType searchType, string? textQuery = null, ProductCategory? category = null);
        void ReplaceAllClients(IEnumerable<Client> clients);
        int GetTotalClientCount();
        IReadOnlyDictionary<ProductCategory, int> GetCategoryBreakdown();
    }
}
