using System;
using System.Security.Cryptography;
using SmartClientManager.Helpers;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Abstract base class providing salted PBKDF2-SHA256 password hashing, registration validation,
    /// login verification, and polymorphic role-based service authorization.
    /// </summary>
    public abstract class AuthenticationServiceBase : IAuthenticationService
    {
        private const int SaltSizeBytes = 16;
        private const int HashSizeBytes = 32;
        private const int Pbkdf2Iterations = 100_000;

        public User? CurrentUser { get; protected set; }

        public bool IsAuthenticated => CurrentUser is not null;

        public User RegisterUser(string fullName, string username, string password, UserRole role)
        {
            if (!ValidationHelper.IsValidName(fullName))
            {
                throw new ArgumentException("Full Name must be between 2 and 100 characters.", nameof(fullName));
            }

            if (!ValidationHelper.IsValidUsername(username))
            {
                throw new ArgumentException(
                    "Username must be 3 to 50 characters and contain only letters, numbers, '.', '-', or '_'.",
                    nameof(username));
            }

            if (!ValidationHelper.IsValidEncryptionPassword(password))
            {
                throw new ArgumentException("Password must be at least 6 characters long.", nameof(password));
            }

            string normalizedUsername = username.Trim();
            if (FindUserByUsername(normalizedUsername) is not null)
            {
                throw new InvalidOperationException($"Username '{normalizedUsername}' is already registered.");
            }

            string userId = GenerateUserId();
            User user = CreateUserEntity(userId, fullName.Trim(), normalizedUsername, password, role);
            SaveUser(user);
            return user;
        }

        public User? Login(string username, string password)
        {
            TryLogin(username, password, out User? user, out _);
            return user;
        }

        public bool TryLogin(string username, string password, out User? user, out string errorMessage)
        {
            user = null;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Please enter both username and password.";
                return false;
            }

            User? storedUser = FindUserByUsername(username.Trim());
            if (storedUser is null || !VerifyPassword(password, storedUser))
            {
                errorMessage = "Invalid username or password.";
                return false;
            }

            CurrentUser = storedUser;
            user = storedUser;
            errorMessage = string.Empty;
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public void EnsureCanAddClients()
        {
            User user = RequireAuthenticatedUser();
            if (!user.CanAddClients)
            {
                throw CreateAccessDenied(user, "register new clients");
            }
        }

        public void EnsureCanUpdateClients()
        {
            User user = RequireAuthenticatedUser();
            if (!user.CanUpdateClients)
            {
                throw CreateAccessDenied(user, "update existing client records");
            }
        }

        public void EnsureCanDeleteClients()
        {
            User user = RequireAuthenticatedUser();
            if (!user.CanDeleteClients)
            {
                throw CreateAccessDenied(user, "delete client records");
            }
        }

        public void EnsureCanSearchClients()
        {
            User user = RequireAuthenticatedUser();
            if (!user.CanSearchClients)
            {
                throw CreateAccessDenied(user, "search or view client records");
            }
        }

        public void EnsureCanPrintRecords()
        {
            User user = RequireAuthenticatedUser();
            if (!user.CanPrintRecords)
            {
                throw CreateAccessDenied(user, "print client records");
            }
        }

        public void EnsureCanManageFiles()
        {
            User user = RequireAuthenticatedUser();
            if (!user.CanManageFiles)
            {
                throw CreateAccessDenied(user, "save or load client data files");
            }
        }

        protected abstract User? FindUserByUsername(string username);
        protected abstract void SaveUser(User user);
        protected virtual string GenerateUserId() => $"USR-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

        protected static User CreateUserEntity(
            string id,
            string fullName,
            string username,
            string plainPassword,
            UserRole role)
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSizeBytes);
            byte[] hashBytes = DerivePasswordHash(plainPassword, saltBytes);

            string saltBase64 = Convert.ToBase64String(saltBytes);
            string hashBase64 = Convert.ToBase64String(hashBytes);

            return CreateUserFromHash(id, fullName, username, hashBase64, saltBase64, role);
        }

        protected static User CreateUserFromHash(
            string id,
            string fullName,
            string username,
            string passwordHash,
            string passwordSalt,
            UserRole role)
        {
            return role == UserRole.Admin
                ? new AdminUser(id, fullName, username, passwordHash, passwordSalt)
                : new StaffUser(id, fullName, username, passwordHash, passwordSalt);
        }

        private static bool VerifyPassword(string plainPassword, User storedUser)
        {
            byte[] saltBytes = Convert.FromBase64String(storedUser.PasswordSalt);
            byte[] expectedHash = Convert.FromBase64String(storedUser.PasswordHash);
            byte[] actualHash = DerivePasswordHash(plainPassword, saltBytes);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }

        private User RequireAuthenticatedUser()
        {
            if (CurrentUser is null)
            {
                throw new UnauthorizedAccessException("Authentication required. Please log in to continue.");
            }

            return CurrentUser;
        }

        private static UnauthorizedAccessException CreateAccessDenied(User user, string actionDescription)
        {
            return new UnauthorizedAccessException(
                $"Access denied. Users with the '{user.Role}' role are not authorized to {actionDescription}.");
        }

        private static byte[] DerivePasswordHash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Pbkdf2Iterations,
                HashAlgorithmName.SHA256,
                HashSizeBytes);
        }
    }
}
