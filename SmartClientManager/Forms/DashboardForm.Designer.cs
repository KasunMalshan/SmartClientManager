using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Forms
{
    partial class DashboardForm
    {
        private IContainer? components = null;

        private Panel pnlSidebar = null!;
        private Panel pnlBrandHeader = null!;
        private Label lblAppName = null!;
        private Label lblAppSub = null!;
        private Panel pnlUserCard = null!;
        private Label lblCurrentUserName = null!;
        private Label lblCurrentUserRole = null!;
        private Panel pnlNavButtons = null!;
        private Button btnNavDashboard = null!;
        private Button btnNavRegister = null!;
        private Button btnNavManage = null!;
        private Button btnNavSearch = null!;
        private Button btnNavFiles = null!;
        private Button btnNavPrint = null!;
        private Button btnLogout = null!;
        private Panel pnlContentHost = null!;
        private Panel pnlDashboardHome = null!;
        private Panel pnlHomeHeader = null!;
        private Label lblWelcomeTitle = null!;
        private Label lblWelcomeSubtitle = null!;
        private TableLayoutPanel tblKpiCards = null!;
        private Panel pnlKpiTotal = null!;
        private Label lblKpiTotalCaption = null!;
        private Label lblKpiTotalValue = null!;
        private Panel pnlKpiRole = null!;
        private Label lblKpiRoleCaption = null!;
        private Label lblKpiRoleValue = null!;
        private Label lblKpiPermissions = null!;
        private Panel pnlKpiTopCat = null!;
        private Label lblKpiTopCatCaption = null!;
        private Label lblKpiTopCatValue = null!;
        private Label lblKpiTopCatSub = null!;
        private TableLayoutPanel tblHomeBottom = null!;
        private Panel pnlBreakdownCard = null!;
        private Label lblBreakdownTitle = null!;
        private DataGridView dgvCategoryBreakdown = null!;
        private Panel pnlQuickActionsCard = null!;
        private Label lblQuickActionsTitle = null!;
        private Button btnQuickRegister = null!;
        private Button btnQuickSearch = null!;
        private Button btnQuickPrint = null!;
        private Button btnQuickFiles = null!;
        private Button btnLoadDemoClients = null!;
        private Panel pnlChildContainer = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new Panel();
            this.pnlBrandHeader = new Panel();
            this.lblAppName = new Label();
            this.lblAppSub = new Label();
            this.pnlUserCard = new Panel();
            this.lblCurrentUserName = new Label();
            this.lblCurrentUserRole = new Label();
            this.pnlNavButtons = new Panel();
            this.btnNavDashboard = new Button();
            this.btnNavRegister = new Button();
            this.btnNavManage = new Button();
            this.btnNavSearch = new Button();
            this.btnNavFiles = new Button();
            this.btnNavPrint = new Button();
            this.btnLogout = new Button();
            this.pnlContentHost = new Panel();
            this.pnlChildContainer = new Panel();
            this.pnlDashboardHome = new Panel();
            this.pnlHomeHeader = new Panel();
            this.lblWelcomeTitle = new Label();
            this.lblWelcomeSubtitle = new Label();
            this.tblKpiCards = new TableLayoutPanel();
            this.pnlKpiTotal = new Panel();
            this.lblKpiTotalCaption = new Label();
            this.lblKpiTotalValue = new Label();
            this.pnlKpiRole = new Panel();
            this.lblKpiRoleCaption = new Label();
            this.lblKpiRoleValue = new Label();
            this.lblKpiPermissions = new Label();
            this.pnlKpiTopCat = new Panel();
            this.lblKpiTopCatCaption = new Label();
            this.lblKpiTopCatValue = new Label();
            this.lblKpiTopCatSub = new Label();
            this.tblHomeBottom = new TableLayoutPanel();
            this.pnlBreakdownCard = new Panel();
            this.lblBreakdownTitle = new Label();
            this.dgvCategoryBreakdown = new DataGridView();
            this.pnlQuickActionsCard = new Panel();
            this.lblQuickActionsTitle = new Label();
            this.btnQuickRegister = new Button();
            this.btnQuickSearch = new Button();
            this.btnQuickPrint = new Button();
            this.btnQuickFiles = new Button();
            this.btnLoadDemoClients = new Button();

            this.pnlSidebar.SuspendLayout();
            this.pnlBrandHeader.SuspendLayout();
            this.pnlUserCard.SuspendLayout();
            this.pnlNavButtons.SuspendLayout();
            this.pnlContentHost.SuspendLayout();
            this.pnlDashboardHome.SuspendLayout();
            this.pnlHomeHeader.SuspendLayout();
            this.tblKpiCards.SuspendLayout();
            this.pnlKpiTotal.SuspendLayout();
            this.pnlKpiRole.SuspendLayout();
            this.pnlKpiTopCat.SuspendLayout();
            this.tblHomeBottom.SuspendLayout();
            this.pnlBreakdownCard.SuspendLayout();
            ((ISupportInitialize)this.dgvCategoryBreakdown).BeginInit();
            this.pnlQuickActionsCard.SuspendLayout();
            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Location = new Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new Size(240, 720);

            this.pnlBrandHeader.Dock = DockStyle.Top;
            this.pnlBrandHeader.Name = "pnlBrandHeader";
            this.pnlBrandHeader.Padding = new Padding(18, 20, 18, 12);
            this.pnlBrandHeader.Size = new Size(240, 82);

            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            this.lblAppName.ForeColor = Color.White;
            this.lblAppName.Location = new Point(18, 18);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Text = "Smart Client Manager";

            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new Font("Segoe UI", 8.5f);
            this.lblAppSub.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblAppSub.Location = new Point(20, 48);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Text = "Client Registration System";

            this.pnlBrandHeader.Controls.Add(this.lblAppSub);
            this.pnlBrandHeader.Controls.Add(this.lblAppName);

            this.pnlUserCard.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlUserCard.Dock = DockStyle.Top;
            this.pnlUserCard.Name = "pnlUserCard";
            this.pnlUserCard.Padding = new Padding(18, 12, 18, 12);
            this.pnlUserCard.Size = new Size(240, 68);

            this.lblCurrentUserName.AutoSize = true;
            this.lblCurrentUserName.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.lblCurrentUserName.ForeColor = Color.White;
            this.lblCurrentUserName.Location = new Point(18, 12);
            this.lblCurrentUserName.Name = "lblCurrentUserName";
            this.lblCurrentUserName.Text = "User";

            this.lblCurrentUserRole.AutoSize = true;
            this.lblCurrentUserRole.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            this.lblCurrentUserRole.ForeColor = Color.FromArgb(96, 165, 250);
            this.lblCurrentUserRole.Location = new Point(18, 36);
            this.lblCurrentUserRole.Name = "lblCurrentUserRole";
            this.lblCurrentUserRole.Text = "ROLE";

            this.pnlUserCard.Controls.Add(this.lblCurrentUserRole);
            this.pnlUserCard.Controls.Add(this.lblCurrentUserName);

            this.btnLogout.Dock = DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(248, 113, 113);
            this.btnLogout.Location = new Point(0, 672);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new Padding(18, 0, 0, 0);
            this.btnLogout.Size = new Size(240, 48);
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += BtnLogout_Click;

            this.pnlNavButtons.Dock = DockStyle.Fill;
            this.pnlNavButtons.Name = "pnlNavButtons";
            this.pnlNavButtons.Padding = new Padding(10, 16, 10, 10);

            ConfigureSidebarNavButton(this.btnNavPrint, "Print Records", 290);
            ConfigureSidebarNavButton(this.btnNavFiles, "Import / Export", 238);
            ConfigureSidebarNavButton(this.btnNavSearch, "Search Clients", 186);
            ConfigureSidebarNavButton(this.btnNavManage, "Manage Clients", 134);
            ConfigureSidebarNavButton(this.btnNavRegister, "Register Client", 82);
            ConfigureSidebarNavButton(this.btnNavDashboard, "Dashboard", 30);

            this.btnNavDashboard.Click += (_, _) => ShowDashboardHome();
            this.btnNavRegister.Click += (_, _) => ShowRegisterClient();
            this.btnNavManage.Click += (_, _) => ShowClientList(searchFocused: false);
            this.btnNavSearch.Click += (_, _) => ShowClientList(searchFocused: true);
            this.btnNavFiles.Click += (_, _) => ShowFileManagement();
            this.btnNavPrint.Click += (_, _) => ShowPrintOptions();

            this.pnlNavButtons.Controls.Add(this.btnNavPrint);
            this.pnlNavButtons.Controls.Add(this.btnNavFiles);
            this.pnlNavButtons.Controls.Add(this.btnNavSearch);
            this.pnlNavButtons.Controls.Add(this.btnNavManage);
            this.pnlNavButtons.Controls.Add(this.btnNavRegister);
            this.pnlNavButtons.Controls.Add(this.btnNavDashboard);

            this.pnlSidebar.Controls.Add(this.pnlNavButtons);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.pnlUserCard);
            this.pnlSidebar.Controls.Add(this.pnlBrandHeader);

            // pnlContentHost
            this.pnlContentHost.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlContentHost.Dock = DockStyle.Fill;
            this.pnlContentHost.Location = new Point(240, 0);
            this.pnlContentHost.Name = "pnlContentHost";
            this.pnlContentHost.Size = new Size(940, 720);

            this.pnlChildContainer.Dock = DockStyle.Fill;
            this.pnlChildContainer.Name = "pnlChildContainer";
            this.pnlChildContainer.Visible = false;

            this.pnlDashboardHome.Dock = DockStyle.Fill;
            this.pnlDashboardHome.Name = "pnlDashboardHome";
            this.pnlDashboardHome.Padding = new Padding(24, 18, 24, 24);

            // pnlHomeHeader
            this.pnlHomeHeader.Dock = DockStyle.Top;
            this.pnlHomeHeader.Name = "pnlHomeHeader";
            this.pnlHomeHeader.Size = new Size(892, 74);

            this.lblWelcomeTitle.AutoSize = true;
            this.lblWelcomeTitle.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            this.lblWelcomeTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblWelcomeTitle.Location = new Point(0, 4);
            this.lblWelcomeTitle.Name = "lblWelcomeTitle";
            this.lblWelcomeTitle.Text = "Dashboard Overview";

            this.lblWelcomeSubtitle.AutoSize = true;
            this.lblWelcomeSubtitle.Font = new Font("Segoe UI", 10f);
            this.lblWelcomeSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblWelcomeSubtitle.Location = new Point(2, 40);
            this.lblWelcomeSubtitle.Name = "lblWelcomeSubtitle";
            this.lblWelcomeSubtitle.Text = "Monitor client registrations, role permissions, and category metrics.";

            this.pnlHomeHeader.Controls.Add(this.lblWelcomeSubtitle);
            this.pnlHomeHeader.Controls.Add(this.lblWelcomeTitle);

            // tblKpiCards
            this.tblKpiCards.ColumnCount = 3;
            this.tblKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            this.tblKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            this.tblKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            this.tblKpiCards.Dock = DockStyle.Top;
            this.tblKpiCards.Name = "tblKpiCards";
            this.tblKpiCards.RowCount = 1;
            this.tblKpiCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            this.tblKpiCards.Size = new Size(892, 132);

            // Card 1: Total Clients
            this.pnlKpiTotal.BackColor = Color.White;
            this.pnlKpiTotal.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiTotal.Dock = DockStyle.Fill;
            this.pnlKpiTotal.Margin = new Padding(0, 6, 10, 10);
            this.pnlKpiTotal.Padding = new Padding(18);

            this.lblKpiTotalCaption.AutoSize = true;
            this.lblKpiTotalCaption.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblKpiTotalCaption.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblKpiTotalCaption.Location = new Point(16, 16);
            this.lblKpiTotalCaption.Text = "TOTAL REGISTERED CLIENTS";

            this.lblKpiTotalValue.AutoSize = true;
            this.lblKpiTotalValue.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
            this.lblKpiTotalValue.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblKpiTotalValue.Location = new Point(16, 46);
            this.lblKpiTotalValue.Text = "0";

            this.pnlKpiTotal.Controls.Add(this.lblKpiTotalValue);
            this.pnlKpiTotal.Controls.Add(this.lblKpiTotalCaption);

            // Card 2: Role & Permissions
            this.pnlKpiRole.BackColor = Color.White;
            this.pnlKpiRole.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiRole.Dock = DockStyle.Fill;
            this.pnlKpiRole.Margin = new Padding(5, 6, 5, 10);
            this.pnlKpiRole.Padding = new Padding(18);

            this.lblKpiRoleCaption.AutoSize = true;
            this.lblKpiRoleCaption.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblKpiRoleCaption.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblKpiRoleCaption.Location = new Point(16, 16);
            this.lblKpiRoleCaption.Text = "ACTIVE SESSION ROLE";

            this.lblKpiRoleValue.AutoSize = true;
            this.lblKpiRoleValue.Font = new Font("Segoe UI", 17f, FontStyle.Bold);
            this.lblKpiRoleValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblKpiRoleValue.Location = new Point(16, 44);
            this.lblKpiRoleValue.Text = "Admin";

            this.lblKpiPermissions.AutoSize = true;
            this.lblKpiPermissions.Font = new Font("Segoe UI", 8.5f);
            this.lblKpiPermissions.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblKpiPermissions.Location = new Point(16, 82);
            this.lblKpiPermissions.Text = "Full system permissions";

            this.pnlKpiRole.Controls.Add(this.lblKpiPermissions);
            this.pnlKpiRole.Controls.Add(this.lblKpiRoleValue);
            this.pnlKpiRole.Controls.Add(this.lblKpiRoleCaption);

            // Card 3: Top Category
            this.pnlKpiTopCat.BackColor = Color.White;
            this.pnlKpiTopCat.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiTopCat.Dock = DockStyle.Fill;
            this.pnlKpiTopCat.Margin = new Padding(10, 6, 0, 10);
            this.pnlKpiTopCat.Padding = new Padding(18);

            this.lblKpiTopCatCaption.AutoSize = true;
            this.lblKpiTopCatCaption.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblKpiTopCatCaption.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblKpiTopCatCaption.Location = new Point(16, 16);
            this.lblKpiTopCatCaption.Text = "TOP PRODUCT CATEGORY";

            this.lblKpiTopCatValue.AutoSize = true;
            this.lblKpiTopCatValue.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblKpiTopCatValue.ForeColor = Color.FromArgb(22, 163, 74);
            this.lblKpiTopCatValue.Location = new Point(16, 44);
            this.lblKpiTopCatValue.Text = "None yet";

            this.lblKpiTopCatSub.AutoSize = true;
            this.lblKpiTopCatSub.Font = new Font("Segoe UI", 8.5f);
            this.lblKpiTopCatSub.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblKpiTopCatSub.Location = new Point(16, 82);
            this.lblKpiTopCatSub.Text = "0 client(s)";

            this.pnlKpiTopCat.Controls.Add(this.lblKpiTopCatSub);
            this.pnlKpiTopCat.Controls.Add(this.lblKpiTopCatValue);
            this.pnlKpiTopCat.Controls.Add(this.lblKpiTopCatCaption);

            this.tblKpiCards.Controls.Add(this.pnlKpiTotal, 0, 0);
            this.tblKpiCards.Controls.Add(this.pnlKpiRole, 1, 0);
            this.tblKpiCards.Controls.Add(this.pnlKpiTopCat, 2, 0);

            // tblHomeBottom
            this.tblHomeBottom.ColumnCount = 2;
            this.tblHomeBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            this.tblHomeBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            this.tblHomeBottom.Dock = DockStyle.Fill;
            this.tblHomeBottom.Name = "tblHomeBottom";
            this.tblHomeBottom.RowCount = 1;
            this.tblHomeBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // Left Bottom: Category Breakdown
            this.pnlBreakdownCard.BackColor = Color.White;
            this.pnlBreakdownCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlBreakdownCard.Dock = DockStyle.Fill;
            this.pnlBreakdownCard.Margin = new Padding(0, 8, 10, 0);
            this.pnlBreakdownCard.Padding = new Padding(16);

            this.lblBreakdownTitle.Dock = DockStyle.Top;
            this.lblBreakdownTitle.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            this.lblBreakdownTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblBreakdownTitle.Size = new Size(460, 34);
            this.lblBreakdownTitle.Text = "Clients by Product Category";

            this.dgvCategoryBreakdown.Dock = DockStyle.Fill;
            this.dgvCategoryBreakdown.Name = "dgvCategoryBreakdown";

            this.pnlBreakdownCard.Controls.Add(this.dgvCategoryBreakdown);
            this.pnlBreakdownCard.Controls.Add(this.lblBreakdownTitle);

            // Right Bottom: Quick Actions
            this.pnlQuickActionsCard.BackColor = Color.White;
            this.pnlQuickActionsCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlQuickActionsCard.Dock = DockStyle.Fill;
            this.pnlQuickActionsCard.Margin = new Padding(10, 8, 0, 0);
            this.pnlQuickActionsCard.Padding = new Padding(18);

            this.lblQuickActionsTitle.AutoSize = true;
            this.lblQuickActionsTitle.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            this.lblQuickActionsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblQuickActionsTitle.Location = new Point(18, 16);
            this.lblQuickActionsTitle.Text = "Quick Actions";

            this.btnQuickRegister.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnQuickRegister.Location = new Point(18, 60);
            this.btnQuickRegister.Size = new Size(320, 40);
            this.btnQuickRegister.Text = "+ Register New Client";
            this.btnQuickRegister.Click += (_, _) => ShowRegisterClient();

            this.btnQuickSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnQuickSearch.Location = new Point(18, 112);
            this.btnQuickSearch.Size = new Size(320, 40);
            this.btnQuickSearch.Text = "Search & Manage Clients";
            this.btnQuickSearch.Click += (_, _) => ShowClientList(searchFocused: true);

            this.btnQuickPrint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnQuickPrint.Location = new Point(18, 164);
            this.btnQuickPrint.Size = new Size(320, 40);
            this.btnQuickPrint.Text = "Print Client Directory";
            this.btnQuickPrint.Click += (_, _) => ShowPrintOptions();

            this.btnQuickFiles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnQuickFiles.Location = new Point(18, 216);
            this.btnQuickFiles.Size = new Size(320, 40);
            this.btnQuickFiles.Text = "Save / Load Encrypted Data";
            this.btnQuickFiles.Click += (_, _) => ShowFileManagement();

            this.btnLoadDemoClients.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnLoadDemoClients.Location = new Point(18, 282);
            this.btnLoadDemoClients.Size = new Size(320, 38);
            this.btnLoadDemoClients.Text = "Load Sample Clients (In-Memory Demo)";
            this.btnLoadDemoClients.Click += BtnLoadDemoClients_Click;

            this.pnlQuickActionsCard.Controls.Add(this.btnLoadDemoClients);
            this.pnlQuickActionsCard.Controls.Add(this.btnQuickFiles);
            this.pnlQuickActionsCard.Controls.Add(this.btnQuickPrint);
            this.pnlQuickActionsCard.Controls.Add(this.btnQuickSearch);
            this.pnlQuickActionsCard.Controls.Add(this.btnQuickRegister);
            this.pnlQuickActionsCard.Controls.Add(this.lblQuickActionsTitle);

            this.tblHomeBottom.Controls.Add(this.pnlBreakdownCard, 0, 0);
            this.tblHomeBottom.Controls.Add(this.pnlQuickActionsCard, 1, 0);

            this.pnlDashboardHome.Controls.Add(this.tblHomeBottom);
            this.pnlDashboardHome.Controls.Add(this.tblKpiCards);
            this.pnlDashboardHome.Controls.Add(this.pnlHomeHeader);

            this.pnlContentHost.Controls.Add(this.pnlChildContainer);
            this.pnlContentHost.Controls.Add(this.pnlDashboardHome);

            // DashboardForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1180, 720);
            this.MinimumSize = new Size(960, 620);
            this.Controls.Add(this.pnlContentHost);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "DashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Smart Client Manager - Dashboard";

            this.pnlSidebar.ResumeLayout(false);
            this.pnlBrandHeader.ResumeLayout(false);
            this.pnlBrandHeader.PerformLayout();
            this.pnlUserCard.ResumeLayout(false);
            this.pnlUserCard.PerformLayout();
            this.pnlNavButtons.ResumeLayout(false);
            this.pnlContentHost.ResumeLayout(false);
            this.pnlDashboardHome.ResumeLayout(false);
            this.pnlHomeHeader.ResumeLayout(false);
            this.pnlHomeHeader.PerformLayout();
            this.tblKpiCards.ResumeLayout(false);
            this.pnlKpiTotal.ResumeLayout(false);
            this.pnlKpiTotal.PerformLayout();
            this.pnlKpiRole.ResumeLayout(false);
            this.pnlKpiRole.PerformLayout();
            this.pnlKpiTopCat.ResumeLayout(false);
            this.pnlKpiTopCat.PerformLayout();
            this.tblHomeBottom.ResumeLayout(false);
            this.pnlBreakdownCard.ResumeLayout(false);
            ((ISupportInitialize)this.dgvCategoryBreakdown).EndInit();
            this.pnlQuickActionsCard.ResumeLayout(false);
            this.pnlQuickActionsCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private static void ConfigureSidebarNavButton(Button button, string text, int top)
        {
            button.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button.BackColor = Color.FromArgb(15, 23, 42);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            button.ForeColor = Color.FromArgb(226, 232, 240);
            button.Location = new Point(10, top);
            button.Padding = new Padding(14, 0, 0, 0);
            button.Size = new Size(220, 44);
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleLeft;
        }
    }
}
