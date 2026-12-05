using System;
using MySqlConnector;

namespace SmartClientManager.Data
{
    /// <summary>
    /// Ensures the target MySQL database and required <c>users</c> and <c>clients</c> tables exist.
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void Initialize(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("MySQL connection string cannot be empty.", nameof(connectionString));
            }

            var fullBuilder = new MySqlConnectionStringBuilder(connectionString);
            string databaseName = string.IsNullOrWhiteSpace(fullBuilder.Database)
                ? "smart_client_manager"
                : fullBuilder.Database;

            // Connect without selecting database first so we can create it if missing.
            var serverBuilder = new MySqlConnectionStringBuilder(connectionString)
            {
                Database = string.Empty
            };

            string safeDbName = EscapeIdentifier(databaseName);
            using (var serverConn = new MySqlConnection(serverBuilder.ConnectionString))
            {
                serverConn.Open();
                using var createDbCmd = new MySqlCommand(
                    $"CREATE DATABASE IF NOT EXISTS `{safeDbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
                    serverConn);
                createDbCmd.ExecuteNonQuery();
            }

            fullBuilder.Database = databaseName;
            using var dbConn = new MySqlConnection(fullBuilder.ConnectionString);
            dbConn.Open();

            const string createUsersTableSql = @"
                CREATE TABLE IF NOT EXISTS users (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    user_id VARCHAR(32) NOT NULL UNIQUE,
                    full_name VARCHAR(100) NOT NULL,
                    username VARCHAR(50) NOT NULL UNIQUE,
                    password_hash VARCHAR(128) NOT NULL,
                    password_salt VARCHAR(64) NOT NULL,
                    role VARCHAR(20) NOT NULL,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                ) ENGINE=InnoDB;";

            const string createClientsTableSql = @"
                CREATE TABLE IF NOT EXISTS clients (
                    storage_order INT AUTO_INCREMENT PRIMARY KEY,
                    client_id VARCHAR(20) NOT NULL UNIQUE,
                    client_name VARCHAR(100) NOT NULL,
                    address VARCHAR(250) NOT NULL,
                    phone_number VARCHAR(30) NOT NULL,
                    email VARCHAR(150) NOT NULL,
                    category VARCHAR(40) NOT NULL,
                    registered_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    INDEX idx_clients_name (client_name),
                    INDEX idx_clients_category (category)
                ) ENGINE=InnoDB;";

            using (var usersCmd = new MySqlCommand(createUsersTableSql, dbConn))
            {
                usersCmd.ExecuteNonQuery();
            }

            using (var clientsCmd = new MySqlCommand(createClientsTableSql, dbConn))
            {
                clientsCmd.ExecuteNonQuery();
            }
        }

        private static string EscapeIdentifier(string identifier)
        {
            return identifier.Replace("`", "``");
        }
    }
}
