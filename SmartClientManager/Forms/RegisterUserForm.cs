using System;
using System.Windows.Forms;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public partial class RegisterUserForm : Form
    {
        private readonly IAuthenticationService _authenticationService;

        public string RegisteredUsername { get; private set; } = string.Empty;

        public RegisterUserForm(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));

            InitializeComponent();
            ThemeHelper.StylePrimaryButton(btnCreateAccount);
            ThemeHelper.StyleSecondaryButton(btnCancel);

            cmbRole.Items.Add(UserRole.Staff);
            cmbRole.Items.Add(UserRole.Admin);
            cmbRole.SelectedItem = UserRole.Staff;
        }

        private void BtnCreateAccount_Click(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                lblError.Text = "Passwords do not match.";
                txtConfirmPassword.Focus();
                return;
            }

            UserRole selectedRole = cmbRole.SelectedItem is UserRole role
                ? role
                : UserRole.Staff;

            try
            {
                User created = _authenticationService.RegisterUser(
                    txtFullName.Text,
                    txtUsername.Text,
                    txtPassword.Text,
                    selectedRole);

                RegisteredUsername = created.Username;
                MessageBox.Show(
                    this,
                    $"Account '{created.Username}' ({created.Role}) created successfully. You can now sign in.",
                    "Registration Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                lblError.Text = ex.Message;
            }
            catch (Exception ex)
            {
                lblError.Text = $"Registration failed: {ex.Message}";
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
