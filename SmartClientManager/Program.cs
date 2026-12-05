using System;
using System.Windows.Forms;
using SmartClientManager.Data;
using SmartClientManager.Forms;
using SmartClientManager.Services;

namespace SmartClientManager
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the Smart Client Manager Windows Forms application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!InitializeServices(
                out IAuthenticationService authenticationService,
                out IClientService clientService,
                out string storageLabel))
            {
                return;
            }

            IEncryptionService encryptionService = new EncryptionService();
            IFileService fileService = new FileService(authenticationService, encryptionService);
            var printService = new PrintService(authenticationService, clientService);

            while (true)
            {
                using var loginForm = new LoginForm(authenticationService, storageLabel);
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    break;
                }

                using var dashboardForm = new DashboardForm(
                    authenticationService,
                    clientService,
                    fileService,
                    printService);

                Application.Run(dashboardForm);

                if (!dashboardForm.LoggedOut)
                {
                    break;
                }
            }
        }

        private static bool InitializeServices(
            out IAuthenticationService authenticationService,
            out IClientService clientService,
            out string storageLabel)
        {
            DatabaseConfig config = DatabaseConfig.Load();

            if (!config.UseMySql)
            {
                authenticationService = new AuthenticationService();
                clientService = new ClientService(authenticationService);
                storageLabel = "Storage: In-Memory Mode (appsettings.json)";
                return true;
            }

            while (true)
            {
                try
                {
                    DatabaseInitializer.Initialize(config.ConnectionString);
                    authenticationService = new MySqlAuthenticationService(config.ConnectionString);
                    clientService = new MySqlClientService(authenticationService, config.ConnectionString);
                    storageLabel = "Storage: MySQL Database Connected";
                    return true;
                }
                catch (Exception ex)
                {
                    DialogResult choice = MessageBox.Show(
                        $"Could not connect to MySQL Server.\n\n" +
                        $"Details: {ex.Message}\n\n" +
                        $"Check that MySQL / XAMPP is running and verify the connection string in appsettings.json.\n\n" +
                        $"• Yes = Retry MySQL Connection\n" +
                        $"• No = Continue in Offline In-Memory Mode\n" +
                        $"• Cancel = Exit",
                        "MySQL Connection Error",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Warning);

                    if (choice == DialogResult.Yes)
                    {
                        config = DatabaseConfig.Load();
                        continue;
                    }

                    if (choice == DialogResult.No)
                    {
                        authenticationService = new AuthenticationService();
                        clientService = new ClientService(authenticationService);
                        storageLabel = "Storage: Offline In-Memory Fallback";
                        return true;
                    }

                    authenticationService = null!;
                    clientService = null!;
                    storageLabel = string.Empty;
                    return false;
                }
            }
        }
    }
}
