using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Forms
{
    partial class ClientForm
    {
        private IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Panel pnlCard = null!;
        private Label lblClientId = null!;
        private TextBox txtClientId = null!;
        private Button btnGenerateId = null!;
        private Label lblClientName = null!;
        private TextBox txtClientName = null!;
        private Label lblCategory = null!;
        private ComboBox cmbCategory = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Label lblStatus = null!;
        private Button btnSave = null!;
        private Button btnReset = null!;
        private Button btnCancel = null!;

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
            this.pnlCard = new Panel();
            this.lblClientId = new Label();
            this.txtClientId = new TextBox();
            this.btnGenerateId = new Button();
            this.lblClientName = new Label();
            this.txtClientName = new TextBox();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblPhone = new Label();
            this.txtPhone = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblStatus = new Label();
            this.btnSave = new Button();
            this.btnReset = new Button();
            this.btnCancel = new Button();

            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new Padding(24, 18, 24, 10);
            this.pnlHeader.Size = new Size(760, 76);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new Point(24, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Client Registration";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 9.5f);
            this.lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new Point(26, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Register a new client record and select a product category.";

            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // pnlCard
            this.pnlCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlCard.BackColor = Color.White;
            this.pnlCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlCard.Location = new Point(24, 84);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new Size(712, 430);

            this.lblClientId.AutoSize = true;
            this.lblClientId.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblClientId.Location = new Point(24, 24);
            this.lblClientId.Name = "lblClientId";
            this.lblClientId.Text = "Client ID *";

            this.txtClientId.Font = new Font("Segoe UI", 10f);
            this.txtClientId.Location = new Point(24, 48);
            this.txtClientId.Name = "txtClientId";
            this.txtClientId.Size = new Size(210, 27);

            this.btnGenerateId.Location = new Point(244, 47);
            this.btnGenerateId.Name = "btnGenerateId";
            this.btnGenerateId.Size = new Size(120, 29);
            this.btnGenerateId.Text = "Auto-Generate";
            this.btnGenerateId.Click += BtnGenerateId_Click;

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblCategory.Location = new Point(392, 24);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Text = "Product Category *";

            this.cmbCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new Font("Segoe UI", 10f);
            this.cmbCategory.Location = new Point(392, 48);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new Size(292, 27);

            this.lblClientName.AutoSize = true;
            this.lblClientName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblClientName.Location = new Point(24, 92);
            this.lblClientName.Name = "lblClientName";
            this.lblClientName.Text = "Client Name *";

            this.txtClientName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtClientName.Font = new Font("Segoe UI", 10f);
            this.txtClientName.Location = new Point(24, 116);
            this.txtClientName.Name = "txtClientName";
            this.txtClientName.Size = new Size(660, 27);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblPhone.Location = new Point(24, 160);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone Number *";

            this.txtPhone.Font = new Font("Segoe UI", 10f);
            this.txtPhone.Location = new Point(24, 184);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new Size(310, 27);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblEmail.Location = new Point(362, 160);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email Address *";

            this.txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtEmail.Font = new Font("Segoe UI", 10f);
            this.txtEmail.Location = new Point(362, 184);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(322, 27);

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblAddress.Location = new Point(24, 228);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Address *";

            this.txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtAddress.Font = new Font("Segoe UI", 10f);
            this.txtAddress.Location = new Point(24, 252);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = ScrollBars.Vertical;
            this.txtAddress.Size = new Size(660, 68);

            this.lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
            this.lblStatus.Location = new Point(24, 330);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(660, 36);
            this.lblStatus.Text = string.Empty;

            this.btnSave.Location = new Point(24, 374);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(165, 36);
            this.btnSave.Text = "Register Client";
            this.btnSave.Click += BtnSave_Click;

            this.btnReset.Location = new Point(200, 374);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new Size(130, 36);
            this.btnReset.Text = "Clear Form";
            this.btnReset.Click += BtnReset_Click;

            this.btnCancel.Location = new Point(342, 374);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(120, 36);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Visible = false;
            this.btnCancel.Click += BtnCancel_Click;

            this.pnlCard.Controls.Add(this.btnCancel);
            this.pnlCard.Controls.Add(this.btnReset);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.lblStatus);
            this.pnlCard.Controls.Add(this.txtAddress);
            this.pnlCard.Controls.Add(this.lblAddress);
            this.pnlCard.Controls.Add(this.txtEmail);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.txtPhone);
            this.pnlCard.Controls.Add(this.lblPhone);
            this.pnlCard.Controls.Add(this.txtClientName);
            this.pnlCard.Controls.Add(this.lblClientName);
            this.pnlCard.Controls.Add(this.cmbCategory);
            this.pnlCard.Controls.Add(this.lblCategory);
            this.pnlCard.Controls.Add(this.btnGenerateId);
            this.pnlCard.Controls.Add(this.txtClientId);
            this.pnlCard.Controls.Add(this.lblClientId);

            // ClientForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ClientSize = new Size(760, 540);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlHeader);
            this.Name = "ClientForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Client Registration";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
