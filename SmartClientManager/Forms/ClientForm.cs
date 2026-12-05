using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    /// <summary>
    /// Handles both new Client Registration and Admin Update Client workflows.
    /// Can be embedded inside <see cref="DashboardForm"/> or opened as a modal edit dialog.
    /// </summary>
    public partial class ClientForm : Form
    {
        private readonly IClientService _clientService;
        private readonly Client? _editingClient;
        private readonly bool _isEditMode;

        public event EventHandler? ClientSaved;

        public ClientForm(IClientService clientService, Client? existingClient = null)
        {
            _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));
            _editingClient = existingClient;
            _isEditMode = existingClient is not null;

            InitializeComponent();
            ApplyThemeAndSetup();
            LoadFormState();
        }

        private void ApplyThemeAndSetup()
        {
            ThemeHelper.StylePrimaryButton(btnSave);
            ThemeHelper.StyleSecondaryButton(btnGenerateId);
            ThemeHelper.StyleSecondaryButton(btnReset);
            ThemeHelper.StyleSecondaryButton(btnCancel);

            cmbCategory.DataSource = new BindingSource(ProductCategoryExtensions.GetAllDisplayItems(), null);
            cmbCategory.DisplayMember = "Value";
            cmbCategory.ValueMember = "Key";
        }

        private void LoadFormState()
        {
            lblStatus.Text = string.Empty;

            if (_isEditMode && _editingClient is not null)
            {
                Text = $"Update Client - {_editingClient.ClientId}";
                lblTitle.Text = "Update Client Details";
                lblSubtitle.Text = $"Editing existing client record '{_editingClient.ClientId}' (Admin access).";
                btnSave.Text = "Save Changes";
                btnReset.Text = "Revert";
                btnCancel.Visible = true;

                txtClientId.Text = _editingClient.ClientId;
                txtClientId.ReadOnly = true;
                txtClientId.BackColor = Color.FromArgb(241, 245, 249);
                btnGenerateId.Enabled = false;

                txtClientName.Text = _editingClient.ClientName;
                txtPhone.Text = _editingClient.PhoneNumber;
                txtEmail.Text = _editingClient.Email;
                txtAddress.Text = _editingClient.Address;
                cmbCategory.SelectedValue = _editingClient.Category;
            }
            else
            {
                Text = "Client Registration";
                lblTitle.Text = "Client Registration";
                lblSubtitle.Text = "Register a new client record and select one of the five product categories.";
                btnSave.Text = "Register Client";
                btnReset.Text = "Clear Form";
                btnCancel.Visible = false;

                txtClientId.Text = _clientService.GenerateNextClientId();
                cmbCategory.SelectedIndex = 0;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            btnCancel.Visible = _isEditMode || TopLevel;
        }

        private void BtnGenerateId_Click(object? sender, EventArgs e)
        {
            txtClientId.Text = _clientService.GenerateNextClientId();
            lblStatus.Text = string.Empty;
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            if (_isEditMode)
            {
                LoadFormState();
                return;
            }

            txtClientName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cmbCategory.SelectedIndex = 0;
            txtClientId.Text = _clientService.GenerateNextClientId();
            lblStatus.Text = string.Empty;
            txtClientName.Focus();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            lblStatus.ForeColor = ThemeHelper.DangerRed;
            lblStatus.Text = string.Empty;

            IReadOnlyList<string> errors = ValidationHelper.ValidateClientInputs(
                txtClientId.Text,
                txtClientName.Text,
                txtAddress.Text,
                txtPhone.Text,
                txtEmail.Text);

            if (errors.Count > 0)
            {
                string combinedErrors = string.Join(Environment.NewLine, errors);
                lblStatus.Text = errors[0];
                MessageBox.Show(
                    this,
                    combinedErrors,
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ProductCategory category = cmbCategory.SelectedValue is ProductCategory selectedCategory
                ? selectedCategory
                : ProductCategory.Software;

            try
            {
                var client = new Client(
                    txtClientId.Text,
                    txtClientName.Text,
                    txtAddress.Text,
                    txtPhone.Text,
                    txtEmail.Text,
                    category);

                if (_isEditMode)
                {
                    _clientService.UpdateClient(client);
                    ClientSaved?.Invoke(this, EventArgs.Empty);

                    MessageBox.Show(
                        this,
                        $"Client '{client.ClientId}' was updated successfully.",
                        "Client Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    _clientService.AddClient(client);
                    ClientSaved?.Invoke(this, EventArgs.Empty);

                    lblStatus.ForeColor = ThemeHelper.SuccessGreen;
                    lblStatus.Text = $"Client '{client.ClientId}' ({client.ClientName}) registered successfully.";

                    MessageBox.Show(
                        this,
                        $"Client '{client.ClientId}' registered successfully.",
                        "Registration Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    if (TopLevel && Modal)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        ResetAfterRegistration();
                    }
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is UnauthorizedAccessException)
            {
                lblStatus.ForeColor = ThemeHelper.DangerRed;
                lblStatus.Text = ex.Message;
                MessageBox.Show(
                    this,
                    ex.Message,
                    _isEditMode ? "Update Failed" : "Registration Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ResetAfterRegistration()
        {
            txtClientName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cmbCategory.SelectedIndex = 0;
            txtClientId.Text = _clientService.GenerateNextClientId();
            txtClientName.Focus();
        }
    }
}
