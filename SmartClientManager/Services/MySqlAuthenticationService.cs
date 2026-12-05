using System;
using MySqlConnector;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// MySQL-backed <see cref="IAuthenticationService"/> that stores registered accounts
    /// in the <c>users</c> table with salted PBKDF2-SHA256 password hashes.
    /// </summary>
    public class MySqlAuthenticationService : AuthenticationServiceBase
    {
        private readonly string _connectionString;

        public MySqlAuthenticationService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("MySQL connection string cannot be empty.", nameof(connectionString));
            }

            _connectionString = connectionString;
            SeedDefaultUsersIfEmpty();
        }

        private void SeedDefaultUsersIfEmpty()
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM users;", conn);
            long count = Convert.ToInt64(countCmd.ExecuteScalar());
            if (count > 0)
            {
                return;
            }

            User admin = CreateUserEntity("USR-001", "System Administrator", "admin", "Admin@123", UserRole.Admin);
            User staff = CreateUserEntity("USR-002", "Front Desk Staff", "staff", "Staff@123", UserRole.Staff);

            InsertUser(conn, admin);
            InsertUser(conn, staff);
        }

        protected override User? FindUserByUsername(string username)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
                SELECT user_id, full_name, username, password_hash, password_salt, role
                FROM users
                WHERE LOWER(username) = LOWER(@username)
                LIMIT 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);

            using MySqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            string userId = reader.GetString(0);
            string fullName = reader.GetString(1);
            string storedUsername = reader.GetString(2);
            string passwordHash = reader.GetString(3);
            string passwordSalt = reader.GetString(4);
            string roleText = reader.GetString(5);

            UserRole role = Enum.TryParse(roleText, ignoreCase: true, out UserRole parsedRole)
                ? parsedRole
                : UserRole.Staff;

            return CreateUserFromHash(userId, fullName, storedUsername, passwordHash, passwordSalt, role);
        }

        protected override void SaveUser(User user)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            try
            {
                InsertUser(conn, user);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException($"Username '{user.Username}' is already registered.", ex);
            }
        }

        private static void InsertUser(MySqlConnection conn, User user)
        {
            const string sql = @"
                INSERT INTO users (user_id, full_name, username, password_hash, password_salt, role, created_at)
                VALUES (@userId, @fullName, @username, @passwordHash, @passwordSalt, @role, @createdAt);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", user.Id);
            cmd.Parameters.AddWithValue("@fullName", user.Name);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@passwordSalt", user.PasswordSalt);
            cmd.Parameters.AddWithValue("@role", user.Role.ToString());
            cmd.Parameters.AddWithValue("@createdAt", DateTime.Now);
            cmd.ExecuteNonQuery();
        }
    }
}
