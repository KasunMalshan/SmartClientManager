using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    /// <summary>
    /// Main application shell featuring sidebar navigation, role-aware dashboard metrics,
    /// and hosted sub-screens for registration, search/management, encrypted file I/O, and printing.
    /// </summary>
    public partial class DashboardForm : Form
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IClientService _clientService;
        private readonly IFileService _fileService;
        private readonly PrintService _printService;
        private Form? _activeChildForm;

        public bool LoggedOut { get; private set; }

        public DashboardForm(
            IAuthenticationService authenticationService,
            IClientService clientService,
            IFileService fileService,
            PrintService printService)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
            _clientService = clientService
                ?? throw new ArgumentNullException(nameof(clientService));
            _fileService = fileService
                ?? throw new ArgumentNullException(nameof(fileService));
            _printService = printService
                ?? throw new ArgumentNullException(nameof(printService));

            InitializeComponent();
            ApplyStylesAndSessionInfo();
            ShowDashboardHome();
        }

        private void ApplyStylesAndSessionInfo()
        {
            ThemeHelper.StylePrimaryButton(btnQuickRegister);
            ThemeHelper.StyleSecondaryButton(btnQuickSearch);
            ThemeHelper.StyleSecondaryButton(btnQuickPrint);
            ThemeHelper.StyleSecondaryButton(btnQuickFiles);
            ThemeHelper.StyleSuccessButton(btnLoadDemoClients);
            ThemeHelper.StyleDataGridView(dgvCategoryBreakdown);

            dgvCategoryBreakdown.AutoGenerateColumns = false;
            dgvCategoryBreakdown.Columns.Clear();
            dgvCategoryBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CategorySummaryRow.Category),
                HeaderText = "Product Category",
                FillWeight = 65
            });
            dgvCategoryBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CategorySummaryRow.Count),
                HeaderText = "Clients",
                FillWeight = 35
            });

            User? user = _authenticationService.CurrentUser;
            if (user is not null)
            {
                lblCurrentUserName.Text = user.Name;
                lblCurrentUserRole.Text = $"{user.Role.ToString().ToUpperInvariant()} ACCOUNT";
                lblWelcomeTitle.Text = $"Welcome, {user.Name}";
                lblKpiRoleValue.Text = user.Role.ToString();

                bool canManageFiles = user.CanManageFiles;
                btnNavFiles.Text = canManageFiles ? "Import / Export" : "Import / Export (Admin)";
                btnQuickFiles.Enabled = canManageFiles;
                lblKpiPermissions.Text = user.Role == UserRole.Admin
                    ? "Add, Update, Search, Delete, Print, Save/Load"
                    : "Add Clients, Search Clients, Print Records";
            }
        }

        private void ShowDashboardHome()
        {
            CloseActiveChildForm();
            pnlChildContainer.Visible = false;
            pnlDashboardHome.Visible = true;
            SetActiveNavButton(btnNavDashboard);
            RefreshDashboardStats();
        }

        private void ShowRegisterClient()
        {
            var form = new ClientForm(_clientService);
            form.ClientSaved += (_, _) => RefreshDashboardStats();
            OpenChildForm(form, btnNavRegister);
        }

        private void ShowClientList(bool searchFocused)
        {
            var form = new ClientListForm(_authenticationService, _clientService, searchFocused);
            form.ClientsChanged += (_, _) => RefreshDashboardStats();
            OpenChildForm(form, searchFocused ? btnNavSearch : btnNavManage);
        }

        private void ShowFileManagement()
        {
            var form = new FileManagementForm(_authenticationService, _clientService, _fileService);
            form.ClientsChanged += (_, _) => RefreshDashboardStats();
            OpenChildForm(form, btnNavFiles);
        }

        private void ShowPrintOptions()
        {
            var form = new PrintOptionsForm(_clientService, _printService);
            OpenChildForm(form, btnNavPrint);
        }

        private void OpenChildForm(Form childForm, Button activeNavButton)
        {
            CloseActiveChildForm();

            pnlDashboardHome.Visible = false;
            pnlChildContainer.Visible = true;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            _activeChildForm = childForm;
            pnlChildContainer.Controls.Add(childForm);
            childForm.Show();

            SetActiveNavButton(activeNavButton);
        }

        private void CloseActiveChildForm()
        {
            if (_activeChildForm is not null)
            {
                pnlChildContainer.Controls.Remove(_activeChildForm);
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }
        }

        private void SetActiveNavButton(Button activeButton)
        {
            Button[] navButtons =
            {
                btnNavDashboard,
                btnNavRegister,
                btnNavManage,
                btnNavSearch,
                btnNavFiles,
                btnNavPrint
            };

            foreach (Button btn in navButtons)
            {
                bool isActive = ReferenceEquals(btn, activeButton);
                btn.BackColor = isActive ? ThemeHelper.SidebarActive : ThemeHelper.SidebarBackground;
                btn.ForeColor = isActive ? Color.White : Color.FromArgb(226, 232, 240);
                btn.Font = new Font("Segoe UI", 10f, isActive ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void RefreshDashboardStats()
        {
            int total = _clientService.GetTotalClientCount();
            lblKpiTotalValue.Text = total.ToString();

            IReadOnlyDictionary<ProductCategory, int> breakdown = _clientService.GetCategoryBreakdown();
            var rows = breakdown
                .Select(pair => new CategorySummaryRow(pair.Key.ToDisplayName(), pair.Value))
                .ToList();

            dgvCategoryBreakdown.DataSource = rows;

            var top = breakdown.OrderByDescending(p => p.Value).FirstOrDefault();
            if (total == 0 || top.Value == 0)
            {
                lblKpiTopCatValue.Text = "None yet";
                lblKpiTopCatSub.Text = "Register clients to view stats";
            }
            else
            {
                lblKpiTopCatValue.Text = top.Key.ToDisplayName();
                lblKpiTopCatSub.Text = $"{top.Value} client(s) registered";
            }
        }

        private void BtnLoadDemoClients_Click(object? sender, EventArgs e)
        {
            var demoClients = new[]
            {
                new Client("CL-0001", "Zara Fernando", "42 Galle Road, Colombo 03", "+94 77 234 5678", "zara.fernando@example.com", ProductCategory.Software),
                new Client("CL-0002", "Apex Tech Solutions", "118 Union Place, Colombo 02", "+94 11 269 8844", "procurement@apextech.lk", ProductCategory.LaptopsAndPC),
                new Client("CL-0003", "Aaron Perera", "15 Temple Road, Kandy", "+94 71 456 7890", "aaron.perera@example.com", ProductCategory.Games),
                new Client("CL-0004", "Beacon Office Supplies", "88 Negombo Road, Wattala", "+94 11 293 1122", "orders@beaconoffice.lk", ProductCategory.OfficeTools),
                new Client("CL-0005", "Nadia Silva", "205 High Level Road, Nugegoda", "+94 76 890 1234", "nadia.silva@example.com", ProductCategory.Accessories)
            };

            int addedCount = 0;
            foreach (Client demo in demoClients)
            {
                if (_clientService.GetClientById(demo.ClientId) is null)
                {
                    _clientService.AddClient(demo);
                    addedCount++;
                }
            }

            RefreshDashboardStats();

            string msg = addedCount > 0
                ? $"Loaded {addedCount} sample client record(s) into memory."
                : "All sample demo client IDs (CL-0001 through CL-0005) are already loaded.";
            MessageBox.Show(this, msg, "Sample Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                this,
                "Log out and return to the login screen?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            _authenticationService.Logout();
            LoggedOut = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CloseActiveChildForm();
            base.OnFormClosed(e);
        }

        private sealed class CategorySummaryRow
        {
            public CategorySummaryRow(string category, int count)
            {
                Category = category;
                Count = count;
            }

            public string Category { get; }
            public int Count { get; }
        }
    }
}
