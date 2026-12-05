using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    /// <summary>
    /// Allows Admin users to export/import client records in CSV or JSON format encrypted with AES-256.
    /// </summary>
    public partial class FileManagementForm : Form
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IClientService _clientService;
        private readonly IFileService _fileService;

        public event EventHandler? ClientsChanged;

        public FileManagementForm(
            IAuthenticationService authenticationService,
            IClientService clientService,
            IFileService fileService)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
            _clientService = clientService
                ?? throw new ArgumentNullException(nameof(clientService));
            _fileService = fileService
                ?? throw new ArgumentNullException(nameof(fileService));

            InitializeComponent();
            ApplyThemeAndDefaults();
            ApplyRolePermissions();
        }

        private void ApplyThemeAndDefaults()
        {
            ThemeHelper.StylePrimaryButton(btnSaveEncrypted);
            ThemeHelper.StyleSuccessButton(btnLoadEncrypted);
            ThemeHelper.StyleSecondaryButton(btnBrowseSave);
            ThemeHelper.StyleSecondaryButton(btnBrowseLoad);

            string dataFolder = GetDefaultDataDirectory();
            txtSavePath.Text = Path.Combine(dataFolder, "clients.csv.enc");
            txtLoadPath.Text = Path.Combine(dataFolder, "clients.csv.enc");

            rbCsv.CheckedChanged += FormatRadio_CheckedChanged;
            rbJson.CheckedChanged += FormatRadio_CheckedChanged;
        }

        private void ApplyRolePermissions()
        {
            bool canManageFiles = _authenticationService.CurrentUser?.CanManageFiles ?? false;
            pnlBannerLock.Visible = !canManageFiles;
            grpSettings.Enabled = canManageFiles;
            grpSave.Enabled = canManageFiles;
            grpLoad.Enabled = canManageFiles;
        }

        private ClientFileFormat SelectedFormat =>
            rbJson.Checked ? ClientFileFormat.Json : ClientFileFormat.Csv;

        private string GetDefaultDataDirectory()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        }

        private void FormatRadio_CheckedChanged(object? sender, EventArgs e)
        {
            string extension = SelectedFormat == ClientFileFormat.Json ? ".json.enc" : ".csv.enc";
            string dataFolder = GetDefaultDataDirectory();
            txtSavePath.Text = Path.Combine(dataFolder, $"clients{extension}");
        }

        private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtEncryptionPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void BtnBrowseSave_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Save Encrypted Client File",
                InitialDirectory = EnsureDataDirectory(),
                Filter = SelectedFormat == ClientFileFormat.Json
                    ? "Encrypted JSON Files (*.json.enc)|*.json.enc|All Files (*.*)|*.*"
                    : "Encrypted CSV Files (*.csv.enc)|*.csv.enc|All Files (*.*)|*.*",
                FileName = SelectedFormat == ClientFileFormat.Json ? "clients.json.enc" : "clients.csv.enc"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtSavePath.Text = dialog.FileName;
            }
        }

        private void BtnBrowseLoad_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Encrypted Client File",
                InitialDirectory = EnsureDataDirectory(),
                Filter = "Encrypted Client Files (*.enc;*.csv.enc;*.json.enc)|*.enc;*.csv.enc;*.json.enc|All Files (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtLoadPath.Text = dialog.FileName;
                if (dialog.FileName.EndsWith(".json.enc", StringComparison.OrdinalIgnoreCase))
                {
                    rbJson.Checked = true;
                }
                else if (dialog.FileName.EndsWith(".csv.enc", StringComparison.OrdinalIgnoreCase))
                {
                    rbCsv.Checked = true;
                }
            }
        }

        private void BtnSaveEncrypted_Click(object? sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            if (!ValidationHelper.IsValidEncryptionPassword(txtEncryptionPassword.Text))
            {
                ShowError("Please enter an encryption password of at least 6 characters.");
                txtEncryptionPassword.Focus();
                return;
            }

            try
            {
                IReadOnlyList<Client> clients = _clientService.GetAllClients(orderByName: false);
                if (clients.Count == 0)
                {
                    DialogResult confirmEmpty = MessageBox.Show(
                        this,
                        "There are currently 0 registered clients in memory. Save an empty encrypted file anyway?",
                        "No Client Records",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmEmpty != DialogResult.Yes)
                    {
                        return;
                    }
                }

                _fileService.SaveClients(
                    txtSavePath.Text.Trim(),
                    clients,
                    SelectedFormat,
                    txtEncryptionPassword.Text);

                txtLoadPath.Text = txtSavePath.Text.Trim();
                lblStatus.ForeColor = ThemeHelper.SuccessGreen;
                lblStatus.Text = $"Saved {clients.Count} client record(s) encrypted with AES-256 ({SelectedFormat}).";

                MessageBox.Show(
                    this,
                    $"Successfully encrypted and saved {clients.Count} client record(s) to:\n{txtSavePath.Text.Trim()}",
                    "Encrypted Save Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex) when (
                ex is UnauthorizedAccessException ||
                ex is ArgumentException ||
                ex is IOException)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnLoadEncrypted_Click(object? sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtEncryptionPassword.Text))
            {
                ShowError("Please enter the decryption password.");
                txtEncryptionPassword.Focus();
                return;
            }

            try
            {
                IReadOnlyList<Client> loadedClients = _fileService.LoadClients(
                    txtLoadPath.Text.Trim(),
                    SelectedFormat,
                    txtEncryptionPassword.Text);

                if (_clientService.GetTotalClientCount() > 0)
                {
                    DialogResult confirmReplace = MessageBox.Show(
                        this,
                        $"Successfully decrypted {loadedClients.Count} client record(s).\n\nReplace the current in-memory client list with these loaded records?",
                        "Confirm Replace Active Records",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmReplace != DialogResult.Yes)
                    {
                        return;
                    }
                }

                _clientService.ReplaceAllClients(loadedClients);
                ClientsChanged?.Invoke(this, EventArgs.Empty);

                lblStatus.ForeColor = ThemeHelper.SuccessGreen;
                lblStatus.Text = $"Loaded and decrypted {loadedClients.Count} client record(s) from {SelectedFormat}.";

                MessageBox.Show(
                    this,
                    $"Successfully decrypted and loaded {loadedClients.Count} client record(s).",
                    "Load Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (FileNotFoundException ex)
            {
                ShowError($"File not found: {ex.FileName}");
            }
            catch (CryptographicException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidDataException ex)
            {
                ShowError($"Invalid or corrupted file: {ex.Message}");
            }
            catch (Exception ex) when (
                ex is UnauthorizedAccessException ||
                ex is ArgumentException ||
                ex is IOException)
            {
                ShowError(ex.Message);
            }
        }

        private string EnsureDataDirectory()
        {
            string dir = GetDefaultDataDirectory();
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            return dir;
        }

        private void ShowError(string message)
        {
            lblStatus.ForeColor = ThemeHelper.DangerRed;
            lblStatus.Text = message;
            MessageBox.Show(this, message, "File Operation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
