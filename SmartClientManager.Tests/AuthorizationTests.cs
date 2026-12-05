using System;
using System.Collections.Generic;
using SmartClientManager.Models;
using SmartClientManager.Services;
using Xunit;

namespace SmartClientManager.Tests
{
    public class AuthorizationTests
    {
        [Fact]
        public void Login_WithValidAndInvalidCredentials_WorksAsExpected()
        {
            var auth = new AuthenticationService();

            Assert.False(auth.TryLogin("admin", "WrongPassword", out User? failedUser, out string error));
            Assert.Null(failedUser);
            Assert.NotEmpty(error);

            Assert.True(auth.TryLogin("staff", "Staff@123", out User? staffUser, out _));
            Assert.NotNull(staffUser);
            Assert.Equal(UserRole.Staff, staffUser!.Role);

            auth.Logout();
            Assert.False(auth.IsAuthenticated);
        }

        [Fact]
        public void DeleteClient_AsStaff_ThrowsUnauthorizedAccessExceptionInServiceLayer()
        {
            var auth = new AuthenticationService();
            var clientService = new ClientService(auth);

            // Admin adds a record
            auth.Login("admin", "Admin@123");
            clientService.AddClient(new Client("CL-0001", "Protected Client", "15 Flower Rd, Colombo", "0771234567", "prot@example.com", ProductCategory.Software));
            auth.Logout();

            // Staff logs in and attempts to delete directly via service layer
            auth.Login("staff", "Staff@123");
            Assert.Throws<UnauthorizedAccessException>(() => clientService.DeleteClient("CL-0001"));
            Assert.NotNull(clientService.GetClientById("CL-0001"));
        }

        [Fact]
        public void UpdateAndFileOperations_AsStaff_ThrowUnauthorizedAccessExceptionInServiceLayer()
        {
            var auth = new AuthenticationService();
            var clientService = new ClientService(auth);
            var encryptionService = new EncryptionService();
            var fileService = new FileService(auth, encryptionService);

            auth.Login("staff", "Staff@123");

            // Staff can add and search
            var client = new Client("CL-0010", "Staff Added Client", "25 Lotus Rd, Colombo", "0775551234", "staffadded@example.com", ProductCategory.OfficeTools);
            clientService.AddClient(client);
            Assert.Single(clientService.SearchByName("Staff Added"));

            // Staff cannot update
            Assert.Throws<UnauthorizedAccessException>(() => clientService.UpdateClient(client));

            // Staff cannot save or load encrypted files
            Assert.Throws<UnauthorizedAccessException>(() =>
                fileService.SaveClients("temp.csv.enc", new List<Client> { client }, ClientFileFormat.Csv, "Secret123!"));

            Assert.Throws<UnauthorizedAccessException>(() =>
                fileService.LoadClients("temp.csv.enc", ClientFileFormat.Csv, "Secret123!"));
        }

        [Fact]
        public void RegisterUser_CreatesAccountAndPreventsDuplicateUsername()
        {
            var auth = new AuthenticationService();

            User created = auth.RegisterUser("Kavindi Silva", "kavindi", "Pass@2026", UserRole.Staff);
            Assert.Equal("kavindi", created.Username);
            Assert.Equal(UserRole.Staff, created.Role);

            Assert.True(auth.TryLogin("kavindi", "Pass@2026", out User? loggedIn, out _));
            Assert.NotNull(loggedIn);

            Assert.Throws<InvalidOperationException>(() =>
                auth.RegisterUser("Another Kavindi", "KAVINDI", "Pass@2026", UserRole.Admin));
        }
    }
}
