using System;
using System.Collections.Generic;
using SmartClientManager.Models;
using SmartClientManager.Services;
using Xunit;

namespace SmartClientManager.Tests
{
    public class ClientServiceTests
    {
        private static (AuthenticationService Auth, ClientService Service) CreateAdminClientService()
        {
            var auth = new AuthenticationService();
            User? admin = auth.Login("admin", "Admin@123");
            Assert.NotNull(admin);
            return (auth, new ClientService(auth));
        }

        [Fact]
        public void RegisterClient_WithValidDetails_SucceedsAndGeneratesUniqueIds()
        {
            var (_, service) = CreateAdminClientService();

            string firstId = service.GenerateNextClientId();
            var first = new Client(firstId, "Alice Wijesinghe", "12 Park Street, Colombo", "+94 77 111 2233", "alice@example.com", ProductCategory.Software);
            service.AddClient(first);

            string secondId = service.GenerateNextClientId();
            var second = new Client(secondId, "Brian Jayawardena", "45 Kandy Road, Kadawatha", "+94 71 222 3344", "brian@example.com", ProductCategory.LaptopsAndPC);
            service.AddClient(second);

            Assert.Equal("CL-0001", firstId);
            Assert.Equal("CL-0002", secondId);
            Assert.Equal(2, service.GetTotalClientCount());
            Assert.Equal("Alice Wijesinghe", service.GetClientById("CL-0001")?.ClientName);
        }

        [Fact]
        public void RegisterClient_WithDuplicateClientId_ThrowsInvalidOperationException()
        {
            var (_, service) = CreateAdminClientService();

            service.AddClient(new Client("CL-0100", "Initial Client", "10 Main Road, Galle", "0771234567", "one@example.com", ProductCategory.Games));

            var duplicate = new Client("cl-0100", "Duplicate Client", "20 Main Road, Galle", "0779876543", "two@example.com", ProductCategory.Accessories);

            Assert.Throws<InvalidOperationException>(() => service.AddClient(duplicate));
        }

        [Fact]
        public void UpdateClient_AsAdmin_UpdatesFieldsAndPreservesStoragePosition()
        {
            var (_, service) = CreateAdminClientService();

            service.AddClient(new Client("CL-0001", "First Client", "Address One, City", "0771111111", "first@example.com", ProductCategory.Software));
            service.AddClient(new Client("CL-0002", "Second Client", "Address Two, City", "0772222222", "second@example.com", ProductCategory.OfficeTools));

            var updated = new Client("CL-0001", "First Client Updated", "New Address 99, City", "0779999999", "updated@example.com", ProductCategory.Accessories);
            service.UpdateClient(updated);

            IReadOnlyList<Client> all = service.GetAllClients(orderByName: false);
            Assert.Equal(2, all.Count);
            Assert.Equal("CL-0001", all[0].ClientId);
            Assert.Equal("First Client Updated", all[0].ClientName);
            Assert.Equal(ProductCategory.Accessories, all[0].Category);
            Assert.Equal("updated@example.com", all[0].Email);
        }

        [Fact]
        public void SearchByName_WithPartialMatch_ReturnsMatchingClientsCaseInsensitively()
        {
            var (_, service) = CreateAdminClientService();

            service.AddClient(new Client("CL-0001", "Nimal Perera", "10 Lake Rd, Colombo", "0771111111", "nimal@example.com", ProductCategory.Software));
            service.AddClient(new Client("CL-0002", "Kasun Perera", "22 Hill Rd, Kandy", "0772222222", "kasun@example.com", ProductCategory.Games));
            service.AddClient(new Client("CL-0003", "Amaya Silva", "33 Beach Rd, Negombo", "0773333333", "amaya@example.com", ProductCategory.OfficeTools));

            IReadOnlyList<Client> results = service.SearchByName("perera");

            Assert.Equal(2, results.Count);
            Assert.Contains(results, c => c.ClientId == "CL-0001");
            Assert.Contains(results, c => c.ClientId == "CL-0002");
        }

        [Fact]
        public void SearchByCategory_ReturnsOnlyMatchingCategory()
        {
            var (_, service) = CreateAdminClientService();

            service.AddClient(new Client("CL-0001", "Client A", "10 Lake Rd, Colombo", "0771111111", "a@example.com", ProductCategory.LaptopsAndPC));
            service.AddClient(new Client("CL-0002", "Client B", "22 Hill Rd, Kandy", "0772222222", "b@example.com", ProductCategory.Games));
            service.AddClient(new Client("CL-0003", "Client C", "33 Beach Rd, Negombo", "0773333333", "c@example.com", ProductCategory.LaptopsAndPC));

            IReadOnlyList<Client> results = service.SearchByCategory(ProductCategory.LaptopsAndPC);

            Assert.Equal(2, results.Count);
            Assert.All(results, c => Assert.Equal(ProductCategory.LaptopsAndPC, c.Category));
        }

        [Fact]
        public void SearchByClientId_ReturnsMatchingClient()
        {
            var (_, service) = CreateAdminClientService();

            service.AddClient(new Client("CL-0001", "Client A", "10 Lake Rd, Colombo", "0771111111", "a@example.com", ProductCategory.Software));
            service.AddClient(new Client("CL-0025", "Client B", "22 Hill Rd, Kandy", "0772222222", "b@example.com", ProductCategory.Accessories));

            IReadOnlyList<Client> results = service.SearchByClientId("0025");

            Assert.Single(results);
            Assert.Equal("CL-0025", results[0].ClientId);
        }

        [Fact]
        public void DeleteClient_AsAdmin_RemovesRecord()
        {
            var (_, service) = CreateAdminClientService();
            service.AddClient(new Client("CL-0001", "Client To Remove", "10 Lake Rd, Colombo", "0771111111", "remove@example.com", ProductCategory.Software));

            bool deleted = service.DeleteClient("CL-0001");

            Assert.True(deleted);
            Assert.Equal(0, service.GetTotalClientCount());
            Assert.Null(service.GetClientById("CL-0001"));
        }
    }
}
