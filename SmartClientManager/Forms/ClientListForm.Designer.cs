using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Forms
{
    partial class ClientListForm
    {
        private IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Panel pnlSearchBar = null!;
        private Label lblSearchBy = null!;
        private ComboBox cmbSearchType = null!;
        private TextBox txtSearchQuery = null!;
        private ComboBox cmbSearchCategory = null!;
        private Button btnSearch = null!;
        private Button btnShowAll = null!;
        private Panel pnlActions = null!;
        private Button btnAddNew = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Button btnViewDetails = null!;
        private DataGridView dgvClients = null!;
        private Panel pnlFooter = null!;
        private Label lblResultsSummary = null!;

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
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.pnlSearchBar = new Panel();
            this.lblSearchBy = new Label();
            this.cmbSearchType = new ComboBox();
            this.txtSearchQuery = new TextBox();
            this.cmbSearchCategory = new ComboBox();
            this.btnSearch = new Button();
            this.btnShowAll = new Button();
            this.pnlActions = new Panel();
            this.btnAddNew = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnViewDetails = new Button();
            this.dgvClients = new DataGridView();
            this.pnlFooter = new Panel();
            this.lblResultsSummary = new Label();

            this.pnlHeader.SuspendLayout();
            this.pnlSearchBar.SuspendLayout();
            this.pnlActions.SuspendLayout();
            ((ISupportInitialize)this.dgvClients).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(900, 72);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Client Management";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 9.5f);
            this.lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new Point(26, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Search, view, update, or remove registered client records.";

            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // pnlSearchBar
            this.pnlSearchBar.BackColor = Color.White;
            this.pnlSearchBar.Dock = DockStyle.Top;
            this.pnlSearchBar.Location = new Point(0, 72);
            this.pnlSearchBar.Name = "pnlSearchBar";
            this.pnlSearchBar.Padding = new Padding(24, 10, 24, 10);
            this.pnlSearchBar.Size = new Size(900, 56);

            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblSearchBy.Location = new Point(24, 18);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Text = "Search by:";

            this.cmbSearchType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSearchType.Font = new Font("Segoe UI", 9.5f);
            this.cmbSearchType.Location = new Point(100, 14);
            this.cmbSearchType.Name = "cmbSearchType";
            this.cmbSearchType.Size = new Size(165, 25);
            this.cmbSearchType.SelectedIndexChanged += CmbSearchType_SelectedIndexChanged;

            this.txtSearchQuery.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtSearchQuery.Font = new Font("Segoe UI", 10f);
            this.txtSearchQuery.Location = new Point(276, 13);
            this.txtSearchQuery.Name = "txtSearchQuery";
            this.txtSearchQuery.PlaceholderText = "Enter Client ID or partial Client Name...";
            this.txtSearchQuery.Size = new Size(370, 27);
            this.txtSearchQuery.KeyDown += TxtSearchQuery_KeyDown;

            this.cmbSearchCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbSearchCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSearchCategory.Font = new Font("Segoe UI", 10f);
            this.cmbSearchCategory.Location = new Point(276, 13);
            this.cmbSearchCategory.Name = "cmbSearchCategory";
            this.cmbSearchCategory.Size = new Size(370, 27);
            this.cmbSearchCategory.Visible = false;

            this.btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSearch.Location = new Point(658, 12);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(105, 30);
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += BtnSearch_Click;

            this.btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnShowAll.Location = new Point(772, 12);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new Size(104, 30);
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.Click += BtnShowAll_Click;

            this.pnlSearchBar.Controls.Add(this.btnShowAll);
            this.pnlSearchBar.Controls.Add(this.btnSearch);
            this.pnlSearchBar.Controls.Add(this.cmbSearchCategory);
            this.pnlSearchBar.Controls.Add(this.txtSearchQuery);
            this.pnlSearchBar.Controls.Add(this.cmbSearchType);
            this.pnlSearchBar.Controls.Add(this.lblSearchBy);

            // pnlActions
            this.pnlActions.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlActions.Dock = DockStyle.Top;
            this.pnlActions.Location = new Point(0, 128);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new Size(900, 52);

            this.btnAddNew.Location = new Point(24, 10);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new Size(145, 32);
            this.btnAddNew.Text = "+ Register Client";
            this.btnAddNew.Click += BtnAddNew_Click;

            this.btnEdit.Location = new Point(180, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new Size(135, 32);
            this.btnEdit.Text = "Edit Selected";
            this.btnEdit.Click += BtnEdit_Click;

            this.btnDelete.Location = new Point(326, 10);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(140, 32);
            this.btnDelete.Text = "Delete Selected";
            this.btnDelete.Click += BtnDelete_Click;

            this.btnViewDetails.Location = new Point(478, 10);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new Size(130, 32);
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.Click += BtnViewDetails_Click;

            this.pnlActions.Controls.Add(this.btnViewDetails);
            this.pnlActions.Controls.Add(this.btnDelete);
            this.pnlActions.Controls.Add(this.btnEdit);
            this.pnlActions.Controls.Add(this.btnAddNew);

            // pnlFooter
            this.pnlFooter.BackColor = Color.White;
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Location = new Point(0, 524);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new Size(900, 36);

            this.lblResultsSummary.Dock = DockStyle.Fill;
            this.lblResultsSummary.Font = new Font("Segoe UI", 9f);
            this.lblResultsSummary.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblResultsSummary.Name = "lblResultsSummary";
            this.lblResultsSummary.Padding = new Padding(24, 0, 24, 0);
            this.lblResultsSummary.Text = "Showing 0 client record(s).";
            this.lblResultsSummary.TextAlign = ContentAlignment.MiddleLeft;

            this.pnlFooter.Controls.Add(this.lblResultsSummary);

            // dgvClients
            this.dgvClients.Dock = DockStyle.Fill;
            this.dgvClients.Location = new Point(0, 180);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.Size = new Size(900, 344);
            this.dgvClients.CellDoubleClick += DgvClients_CellDoubleClick;

            // ClientListForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ClientSize = new Size(900, 560);
            this.Controls.Add(this.dgvClients);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlActions);
            this.Controls.Add(this.pnlSearchBar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "ClientListForm";
            this.Text = "Client Management & Search";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSearchBar.ResumeLayout(false);
            this.pnlSearchBar.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            ((ISupportInitialize)this.dgvClients).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
