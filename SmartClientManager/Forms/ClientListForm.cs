using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    /// <summary>
    /// Displays registered clients in a DataGridView, supports searching by ID, partial name,
    /// and product category, and enforces Admin-only update and delete permissions.
    /// </summary>
    public partial class ClientListForm : Form
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IClientService _clientService;
        private readonly bool _searchFocusedMode;

        public event EventHandler? ClientsChanged;

        public ClientListForm(
            IAuthenticationService authenticationService,
            IClientService clientService,
            bool searchFocusedMode = false)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
            _clientService = clientService
                ?? throw new ArgumentNullException(nameof(clientService));
            _searchFocusedMode = searchFocusedMode;

            InitializeComponent();
            ConfigureGridColumns();
            ConfigureControls();
            ApplyRolePermissions();
            LoadAllClients();
        }

        private void ConfigureGridColumns()
        {
            ThemeHelper.StyleDataGridView(dgvClients);
            dgvClients.AutoGenerateColumns = false;
            dgvClients.Columns.Clear();

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.ClientId),
                HeaderText = "Client ID",
                FillWeight = 13
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.ClientName),
                HeaderText = "Client Name",
                FillWeight = 20
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.CategoryDisplay),
                HeaderText = "Category",
                FillWeight = 14
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.PhoneNumber),
                HeaderText = "Phone",
                FillWeight = 14
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.Email),
                HeaderText = "Email",
                FillWeight = 19
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.Address),
                HeaderText = "Address",
                FillWeight = 20
            });
        }

        private void ConfigureControls()
        {
            ThemeHelper.StylePrimaryButton(btnSearch);
            ThemeHelper.StyleSecondaryButton(btnShowAll);
            ThemeHelper.StyleSuccessButton(btnAddNew);
            ThemeHelper.StylePrimaryButton(btnEdit);
            ThemeHelper.StyleDangerButton(btnDelete);
            ThemeHelper.StyleSecondaryButton(btnViewDetails);

            if (_searchFocusedMode)
            {
                lblTitle.Text = "Search Results";
                lblSubtitle.Text = "Search clients by Client ID, partial Client Name, or Product Category.";
                Text = "Search Results";
            }
            else
            {
                lblTitle.Text = "Client Management";
                lblSubtitle.Text = "View, search, update, and manage registered client records.";
                Text = "Client Management";
            }

            cmbSearchType.DataSource = new BindingSource(new[]
            {
                new KeyValuePair<ClientSearchType, string>(ClientSearchType.All, "All Fields"),
                new KeyValuePair<ClientSearchType, string>(ClientSearchType.ClientId, "Client ID"),
                new KeyValuePair<ClientSearchType, string>(ClientSearchType.ClientName, "Client Name (Partial)"),
                new KeyValuePair<ClientSearchType, string>(ClientSearchType.ProductCategory, "Product Category")
            }, null);
            cmbSearchType.DisplayMember = "Value";
            cmbSearchType.ValueMember = "Key";
            cmbSearchType.SelectedIndex = _searchFocusedMode ? 2 : 0;

            cmbSearchCategory.DataSource = new BindingSource(ProductCategoryExtensions.GetAllDisplayItems(), null);
            cmbSearchCategory.DisplayMember = "Value";
            cmbSearchCategory.ValueMember = "Key";
            cmbSearchCategory.SelectedIndex = 0;

            if (_searchFocusedMode)
            {
                Shown += (_, _) => txtSearchQuery.Focus();
            }
        }

        private void ApplyRolePermissions()
        {
            User? currentUser = _authenticationService.CurrentUser;
            bool canEdit = currentUser?.CanUpdateClients ?? false;
            bool canDelete = currentUser?.CanDeleteClients ?? false;

            btnEdit.Enabled = canEdit;
            btnDelete.Enabled = canDelete;

            if (!canEdit)
            {
                btnEdit.Text = "Edit (Admin Only)";
                btnEdit.BackColor = System.Drawing.Color.FromArgb(148, 163, 184);
            }

            if (!canDelete)
            {
                btnDelete.Text = "Delete (Admin Only)";
                btnDelete.BackColor = System.Drawing.Color.FromArgb(148, 163, 184);
            }
        }

        public void LoadAllClients()
        {
            IReadOnlyList<Client> clients = _clientService.GetAllClients();
            BindGrid(clients, "Showing all registered clients");
        }

        private void ExecuteSearch()
        {
            ClientSearchType searchType = cmbSearchType.SelectedValue is ClientSearchType selectedType
                ? selectedType
                : ClientSearchType.All;

            ProductCategory? category = cmbSearchCategory.SelectedValue is ProductCategory selectedCategory
                ? selectedCategory
                : null;

            try
            {
                IReadOnlyList<Client> results = _clientService.Search(
                    searchType,
                    txtSearchQuery.Text,
                    category);

                string filterLabel = searchType switch
                {
                    ClientSearchType.ClientId => $"Search by Client ID '{txtSearchQuery.Text.Trim()}'",
                    ClientSearchType.ClientName => $"Search by partial name '{txtSearchQuery.Text.Trim()}'",
                    ClientSearchType.ProductCategory => $"Category '{category?.ToDisplayName()}'",
                    _ => string.IsNullOrWhiteSpace(txtSearchQuery.Text)
                        ? "Showing all registered clients"
                        : $"Search matching '{txtSearchQuery.Text.Trim()}'"
                };

                BindGrid(results, filterLabel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindGrid(IReadOnlyList<Client> clients, string contextLabel)
        {
            dgvClients.DataSource = new List<Client>(clients);
            string roleName = _authenticationService.CurrentUser?.Role.ToString() ?? "Guest";
            lblResultsSummary.Text = $"{contextLabel}: {clients.Count} record(s) found.   |   Signed in as: {roleName}";
        }

        private Client? GetSelectedClient()
        {
            if (dgvClients.CurrentRow?.DataBoundItem is Client client)
            {
                return client;
            }

            return null;
        }

        private void CmbSearchType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool isCategorySearch = cmbSearchType.SelectedValue is ClientSearchType type &&
                                    type == ClientSearchType.ProductCategory;

            cmbSearchCategory.Visible = isCategorySearch;
            txtSearchQuery.Visible = !isCategorySearch;
        }

        private void TxtSearchQuery_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ExecuteSearch();
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            ExecuteSearch();
        }

        private void BtnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearchQuery.Clear();
            LoadAllClients();
        }

        private void BtnAddNew_Click(object? sender, EventArgs e)
        {
            using var form = new ClientForm(_clientService);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadAllClients();
                ClientsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            EditSelectedClient();
        }

        private void EditSelectedClient()
        {
            Client? selected = GetSelectedClient();
            if (selected is null)
            {
                MessageBox.Show(this, "Please select a client record to edit.", "No Client Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _authenticationService.EnsureCanUpdateClients();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var editForm = new ClientForm(_clientService, selected);
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                ExecuteSearch();
                ClientsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            Client? selected = GetSelectedClient();
            if (selected is null)
            {
                MessageBox.Show(this, "Please select a client record to delete.", "No Client Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _authenticationService.EnsureCanDeleteClients();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                this,
                $"Are you sure you want to permanently delete client '{selected.ClientId} - {selected.ClientName}'?\n\nThis action cannot be undone.",
                "Confirm Client Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool deleted = _clientService.DeleteClient(selected.ClientId);
                if (deleted)
                {
                    MessageBox.Show(
                        this,
                        $"Client '{selected.ClientId}' was deleted.",
                        "Client Deleted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ExecuteSearch();
                    ClientsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewDetails_Click(object? sender, EventArgs e)
        {
            ShowSelectedDetails();
        }

        private void DgvClients_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (_authenticationService.CurrentUser?.CanUpdateClients == true)
            {
                EditSelectedClient();
            }
            else
            {
                ShowSelectedDetails();
            }
        }

        private void ShowSelectedDetails()
        {
            Client? selected = GetSelectedClient();
            if (selected is null)
            {
                MessageBox.Show(this, "Select a client row first to view details.", "No Client Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string details =
                $"Client ID: {selected.ClientId}\n" +
                $"Name: {selected.ClientName}\n" +
                $"Category: {selected.CategoryDisplay}\n" +
                $"Phone: {selected.PhoneNumber}\n" +
                $"Email: {selected.Email}\n" +
                $"Address: {selected.Address}\n" +
                $"Registered: {selected.RegisteredAt:yyyy-MM-dd HH:mm}\n" +
                $"Last Updated: {selected.UpdatedAt:yyyy-MM-dd HH:mm}";

            MessageBox.Show(this, details, $"Client Details - {selected.ClientId}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
