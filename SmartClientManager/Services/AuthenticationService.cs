using System;
using System.Collections.Generic;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// In-memory <see cref="AuthenticationServiceBase"/> implementation used for unit tests
    /// and standalone fallback mode when MySQL is unavailable.
    /// </summary>
    public class AuthenticationService : AuthenticationServiceBase
    {
        private readonly Dictionary<string, User> _usersByUsername = new(StringComparer.OrdinalIgnoreCase);

        public AuthenticationService()
        {
            AddUser("USR-001", "System Administrator", "admin", "Admin@123", UserRole.Admin);
            AddUser("USR-002", "Front Desk Staff", "staff", "Staff@123", UserRole.Staff);
        }

        public void AddUser(string id, string fullName, string username, string plainPassword, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username cannot be empty.", nameof(username));
            }

            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                throw new ArgumentException("Password cannot be empty.", nameof(plainPassword));
            }

            string normalized = username.Trim();
            if (_usersByUsername.ContainsKey(normalized))
            {
                throw new InvalidOperationException($"Username '{normalized}' already exists.");
            }

            User user = CreateUserEntity(id, fullName, normalized, plainPassword, role);
            _usersByUsername[normalized] = user;
        }

        protected override User? FindUserByUsername(string username)
        {
            return _usersByUsername.TryGetValue(username, out User? user) ? user : null;
        }

        protected override void SaveUser(User user)
        {
            _usersByUsername[user.Username] = user;
        }
    }
}
