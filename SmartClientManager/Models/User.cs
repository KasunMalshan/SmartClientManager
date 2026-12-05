using System;

namespace SmartClientManager.Models
{
    /// <summary>
    /// Authorization roles supported by Smart Client Manager.
    /// </summary>
    public enum UserRole
    {
        Staff = 0,
        Admin = 1
    }

    /// <summary>
    /// Abstract base class for authenticated application users.
    /// Demonstrates inheritance from <see cref="Person"/> and polymorphic role permissions.
    /// </summary>
    public abstract class User : Person
    {
        private string _username = string.Empty;

        protected User(string id, string fullName, string username, string passwordHash, string passwordSalt)
            : base(id, fullName)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username cannot be empty.", nameof(username));
            }

            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));
            }

            if (string.IsNullOrWhiteSpace(passwordSalt))
            {
                throw new ArgumentException("Password salt cannot be empty.", nameof(passwordSalt));
            }

            _username = username.Trim();
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
        }

        public string Username => _username;

        /// <summary>
        /// Base64-encoded PBKDF2 password hash; plaintext passwords are never stored.
        /// </summary>
        public string PasswordHash { get; }

        /// <summary>
        /// Base64-encoded per-user cryptographic salt.
        /// </summary>
        public string PasswordSalt { get; }

        public abstract UserRole Role { get; }

        public virtual bool CanAddClients => true;
        public virtual bool CanSearchClients => true;
        public virtual bool CanPrintRecords => true;
        public abstract bool CanUpdateClients { get; }
        public abstract bool CanDeleteClients { get; }
        public abstract bool CanManageFiles { get; }

        public override string GetSummary()
        {
            return $"{Name} ({Username}) - Role: {Role}";
        }
    }

    /// <summary>
    /// Administrator user with full access to all six system tasks.
    /// </summary>
    public sealed class AdminUser : User
    {
        public AdminUser(string id, string fullName, string username, string passwordHash, string passwordSalt)
            : base(id, fullName, username, passwordHash, passwordSalt)
        {
        }

        public override UserRole Role => UserRole.Admin;
        public override bool CanUpdateClients => true;
        public override bool CanDeleteClients => true;
        public override bool CanManageFiles => true;
    }

    /// <summary>
    /// Staff user restricted to adding clients, searching clients, and printing records.
    /// </summary>
    public sealed class StaffUser : User
    {
        public StaffUser(string id, string fullName, string username, string passwordHash, string passwordSalt)
            : base(id, fullName, username, passwordHash, passwordSalt)
        {
        }

        public override UserRole Role => UserRole.Staff;
        public override bool CanUpdateClients => false;
        public override bool CanDeleteClients => false;
        public override bool CanManageFiles => false;
    }
}
