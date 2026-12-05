using System;
using System.Drawing;
using System.Windows.Forms;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthenticationService _authenticationService;

        public LoginForm(IAuthenticationService authenticationService, string storageLabel = "Storage: MySQL Database")
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));

            InitializeComponent();
            ThemeHelper.StylePrimaryButton(btnLogin);
            ThemeHelper.StyleSecondaryButton(btnRegisterAccount);
            ThemeHelper.StyleSecondaryButton(btnExit);

            lblStorageMode.Text = storageLabel;
            lblStorageMode.ForeColor = storageLabel.Contains("MySQL", StringComparison.OrdinalIgnoreCase)
                ? ThemeHelper.SuccessGreen
                : ThemeHelper.WarningAmber;
        }

        private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (_authenticationService.TryLogin(
                txtUsername.Text,
                txtPassword.Text,
                out User? _,
                out string errorMessage))
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            lblError.Text = errorMessage;
            txtPassword.Clear();
            txtPassword.Focus();
        }

        private void BtnRegisterAccount_Click(object? sender, EventArgs e)
        {
            using var registerForm = new RegisterUserForm(_authenticationService);
            if (registerForm.ShowDialog(this) == DialogResult.OK)
            {
                txtUsername.Text = registerForm.RegisteredUsername;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
