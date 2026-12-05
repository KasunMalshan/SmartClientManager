using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartClientManager.Data
{
    /// <summary>
    /// Reads MySQL database configuration from <c>appsettings.json</c>.
    /// </summary>
    public sealed class DatabaseConfig
    {
        public const string DefaultConnectionString =
            "Server=localhost;Port=3306;Database=smart_client_manager;User ID=root;Password=;";

        public bool UseMySql { get; set; } = true;
        public string ConnectionString { get; set; } = DefaultConnectionString;

        public static DatabaseConfig Load(string? baseDirectory = null)
        {
            string root = baseDirectory ?? AppDomain.CurrentDomain.BaseDirectory;
            string configPath = Path.Combine(root, "appsettings.json");

            if (!File.Exists(configPath))
            {
                return new DatabaseConfig();
            }

            try
            {
                string json = File.ReadAllText(configPath);
                var wrapper = JsonSerializer.Deserialize<AppSettingsWrapper>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (wrapper?.Database is null)
                {
                    return new DatabaseConfig();
                }

                if (string.IsNullOrWhiteSpace(wrapper.Database.ConnectionString))
                {
                    wrapper.Database.ConnectionString = DefaultConnectionString;
                }

                return wrapper.Database;
            }
            catch (Exception)
            {
                return new DatabaseConfig();
            }
        }

        private sealed class AppSettingsWrapper
        {
            [JsonPropertyName("Database")]
            public DatabaseConfig? Database { get; set; }
        }
    }
}
