using System.Collections.Generic;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;
using Xunit;

namespace SmartClientManager.Tests
{
    public class PrintAndValidationTests
    {
        private static (AuthenticationService Auth, ClientService ClientService, PrintReportBuilder ReportBuilder) SetupWithSampleClients()
        {
            var auth = new AuthenticationService();
            auth.Login("staff", "Staff@123");
            var clientService = new ClientService(auth);

            // Insert intentionally out of alphabetical order
            clientService.AddClient(new Client("CL-0001", "Zara Fernando", "10 First St, City", "0771111111", "zara@example.com", ProductCategory.Software));
            clientService.AddClient(new Client("CL-0002", "Aaron Perera", "20 Second St, City", "0772222222", "aaron@example.com", ProductCategory.Games));
            clientService.AddClient(new Client("CL-0003", "Maya Silva", "30 Third St, City", "0773333333", "maya@example.com", ProductCategory.Accessories));

            var builder = new PrintReportBuilder(auth, clientService);
            return (auth, clientService, builder);
        }

        [Fact]
        public void PrintReportBuilder_OrderedByName_ReturnsAlphabeticalSequence()
        {
            var (_, _, builder) = SetupWithSampleClients();

            IReadOnlyList<Client> ordered = builder.GetClientsForReport(orderByName: true);

            Assert.Equal(3, ordered.Count);
            Assert.Equal("Aaron Perera", ordered[0].ClientName);
            Assert.Equal("Maya Silva", ordered[1].ClientName);
            Assert.Equal("Zara Fernando", ordered[2].ClientName);
        }

        [Fact]
        public void PrintReportBuilder_Unordered_PreservesOriginalStorageOrder()
        {
            var (_, _, builder) = SetupWithSampleClients();

            IReadOnlyList<Client> unordered = builder.GetClientsForReport(orderByName: false);

            Assert.Equal(3, unordered.Count);
            Assert.Equal("Zara Fernando", unordered[0].ClientName);
            Assert.Equal("Aaron Perera", unordered[1].ClientName);
            Assert.Equal("Maya Silva", unordered[2].ClientName);
        }

        [Fact]
        public void ValidationHelper_RejectsInvalidInputsAndAcceptsValidOnes()
        {
            Assert.True(ValidationHelper.IsValidEmail("student@university.edu"));
            Assert.False(ValidationHelper.IsValidEmail("invalid-email"));
            Assert.False(ValidationHelper.IsValidEmail("missing-tld@localhost"));

            Assert.True(ValidationHelper.IsValidPhoneNumber("+94 77 123 4567"));
            Assert.False(ValidationHelper.IsValidPhoneNumber("123"));
            Assert.False(ValidationHelper.IsValidPhoneNumber("abc-phone"));

            IReadOnlyList<string> errors = ValidationHelper.ValidateClientInputs(
                "",
                "A",
                "123",
                "abc",
                "bad-email");

            Assert.Equal(5, errors.Count);
        }
    }
}
