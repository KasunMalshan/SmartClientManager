using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Forms
{
    partial class FileManagementForm
    {
        private IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Panel pnlBannerLock = null!;
        private Label lblLockNotice = null!;
        private GroupBox grpSettings = null!;
        private RadioButton rbCsv = null!;
        private RadioButton rbJson = null!;
        private Label lblPassword = null!;
        private TextBox txtEncryptionPassword = null!;
        private CheckBox chkShowPassword = null!;
        private GroupBox grpSave = null!;
        private TextBox txtSavePath = null!;
        private Button btnBrowseSave = null!;
        private Button btnSaveEncrypted = null!;
        private GroupBox grpLoad = null!;
        private TextBox txtLoadPath = null!;
        private Button btnBrowseLoad = null!;
        private Button btnLoadEncrypted = null!;
        private Label lblLoadWarning = null!;
        private Label lblStatus = null!;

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
            this.pnlBannerLock = new Panel();
            this.lblLockNotice = new Label();
            this.grpSettings = new GroupBox();
            this.rbCsv = new RadioButton();
            this.rbJson = new RadioButton();
            this.lblPassword = new Label();
            this.txtEncryptionPassword = new TextBox();
            this.chkShowPassword = new CheckBox();
            this.grpSave = new GroupBox();
            this.txtSavePath = new TextBox();
            this.btnBrowseSave = new Button();
            this.btnSaveEncrypted = new Button();
            this.grpLoad = new GroupBox();
            this.txtLoadPath = new TextBox();
            this.btnBrowseLoad = new Button();
            this.btnLoadEncrypted = new Button();
            this.lblLoadWarning = new Label();
            this.lblStatus = new Label();

            this.pnlHeader.SuspendLayout();
            this.pnlBannerLock.SuspendLayout();
            this.grpSettings.SuspendLayout();
            this.grpSave.SuspendLayout();
            this.grpLoad.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(800, 74);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Encrypted File Import / Export (AES-256)";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 9.5f);
            this.lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new Point(26, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Save and load client records in CSV or JSON protected with AES-256 encryption.";

            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // pnlBannerLock
            this.pnlBannerLock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlBannerLock.BackColor = Color.FromArgb(254, 242, 242);
            this.pnlBannerLock.BorderStyle = BorderStyle.FixedSingle;
            this.pnlBannerLock.Location = new Point(24, 82);
            this.pnlBannerLock.Name = "pnlBannerLock";
            this.pnlBannerLock.Size = new Size(750, 42);
            this.pnlBannerLock.Visible = false;

            this.lblLockNotice.Dock = DockStyle.Fill;
            this.lblLockNotice.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblLockNotice.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblLockNotice.Name = "lblLockNotice";
            this.lblLockNotice.Padding = new Padding(12, 0, 12, 0);
            this.lblLockNotice.Text = "Admin authorization required: Staff users are not permitted to save or load encrypted files.";
            this.lblLockNotice.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlBannerLock.Controls.Add(this.lblLockNotice);

            // grpSettings
            this.grpSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpSettings.BackColor = Color.White;
            this.grpSettings.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.grpSettings.Location = new Point(24, 134);
            this.grpSettings.Name = "grpSettings";
            this.grpSettings.Size = new Size(750, 118);
            this.grpSettings.TabStop = false;
            this.grpSettings.Text = "1. File Format & AES-256 Encryption Key";

            this.rbCsv.AutoSize = true;
            this.rbCsv.Checked = true;
            this.rbCsv.Font = new Font("Segoe UI", 9.5f);
            this.rbCsv.Location = new Point(20, 34);
            this.rbCsv.Name = "rbCsv";
            this.rbCsv.Text = "CSV Format (Encrypted)";

            this.rbJson.AutoSize = true;
            this.rbJson.Font = new Font("Segoe UI", 9.5f);
            this.rbJson.Location = new Point(220, 34);
            this.rbJson.Name = "rbJson";
            this.rbJson.Text = "JSON Format (Encrypted)";

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblPassword.Location = new Point(20, 72);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Encryption Password (min 6 chars):";

            this.txtEncryptionPassword.Font = new Font("Segoe UI", 10f);
            this.txtEncryptionPassword.Location = new Point(275, 68);
            this.txtEncryptionPassword.Name = "txtEncryptionPassword";
            this.txtEncryptionPassword.Size = new Size(280, 27);
            this.txtEncryptionPassword.UseSystemPasswordChar = true;

            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new Font("Segoe UI", 9f);
            this.chkShowPassword.Location = new Point(570, 72);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

            this.grpSettings.Controls.Add(this.chkShowPassword);
            this.grpSettings.Controls.Add(this.txtEncryptionPassword);
            this.grpSettings.Controls.Add(this.lblPassword);
            this.grpSettings.Controls.Add(this.rbJson);
            this.grpSettings.Controls.Add(this.rbCsv);

            // grpSave
            this.grpSave.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpSave.BackColor = Color.White;
            this.grpSave.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.grpSave.Location = new Point(24, 266);
            this.grpSave.Name = "grpSave";
            this.grpSave.Size = new Size(750, 108);
            this.grpSave.TabStop = false;
            this.grpSave.Text = "2. Save & Encrypt Client Records";

            this.txtSavePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtSavePath.Font = new Font("Segoe UI", 9.5f);
            this.txtSavePath.Location = new Point(20, 34);
            this.txtSavePath.Name = "txtSavePath";
            this.txtSavePath.Size = new Size(575, 27);

            this.btnBrowseSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBrowseSave.Location = new Point(606, 33);
            this.btnBrowseSave.Name = "btnBrowseSave";
            this.btnBrowseSave.Size = new Size(124, 29);
            this.btnBrowseSave.Text = "Browse...";
            this.btnBrowseSave.Click += BtnBrowseSave_Click;

            this.btnSaveEncrypted.Location = new Point(20, 68);
            this.btnSaveEncrypted.Name = "btnSaveEncrypted";
            this.btnSaveEncrypted.Size = new Size(210, 30);
            this.btnSaveEncrypted.Text = "Save Encrypted File";
            this.btnSaveEncrypted.Click += BtnSaveEncrypted_Click;

            this.grpSave.Controls.Add(this.btnSaveEncrypted);
            this.grpSave.Controls.Add(this.btnBrowseSave);
            this.grpSave.Controls.Add(this.txtSavePath);

            // grpLoad
            this.grpLoad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpLoad.BackColor = Color.White;
            this.grpLoad.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.grpLoad.Location = new Point(24, 388);
            this.grpLoad.Name = "grpLoad";
            this.grpLoad.Size = new Size(750, 120);
            this.grpLoad.TabStop = false;
            this.grpLoad.Text = "3. Load & Decrypt Client Records";

            this.txtLoadPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtLoadPath.Font = new Font("Segoe UI", 9.5f);
            this.txtLoadPath.Location = new Point(20, 34);
            this.txtLoadPath.Name = "txtLoadPath";
            this.txtLoadPath.Size = new Size(575, 27);

            this.btnBrowseLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBrowseLoad.Location = new Point(606, 33);
            this.btnBrowseLoad.Name = "btnBrowseLoad";
            this.btnBrowseLoad.Size = new Size(124, 29);
            this.btnBrowseLoad.Text = "Browse...";
            this.btnBrowseLoad.Click += BtnBrowseLoad_Click;

            this.btnLoadEncrypted.Location = new Point(20, 72);
            this.btnLoadEncrypted.Name = "btnLoadEncrypted";
            this.btnLoadEncrypted.Size = new Size(210, 32);
            this.btnLoadEncrypted.Text = "Load & Decrypt File";
            this.btnLoadEncrypted.Click += BtnLoadEncrypted_Click;

            this.lblLoadWarning.AutoSize = true;
            this.lblLoadWarning.Font = new Font("Segoe UI", 8.5f);
            this.lblLoadWarning.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblLoadWarning.Location = new Point(242, 79);
            this.lblLoadWarning.Name = "lblLoadWarning";
            this.lblLoadWarning.Text = "Loading validates the password, decrypts in memory, and refreshes active records.";

            this.grpLoad.Controls.Add(this.lblLoadWarning);
            this.grpLoad.Controls.Add(this.btnLoadEncrypted);
            this.grpLoad.Controls.Add(this.btnBrowseLoad);
            this.grpLoad.Controls.Add(this.txtLoadPath);

            // lblStatus
            this.lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblStatus.Location = new Point(24, 520);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(750, 30);
            this.lblStatus.Text = string.Empty;

            // FileManagementForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ClientSize = new Size(800, 566);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grpLoad);
            this.Controls.Add(this.grpSave);
            this.Controls.Add(this.grpSettings);
            this.Controls.Add(this.pnlBannerLock);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FileManagementForm";
            this.Text = "File Import / Export";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBannerLock.ResumeLayout(false);
            this.grpSettings.ResumeLayout(false);
            this.grpSettings.PerformLayout();
            this.grpSave.ResumeLayout(false);
            this.grpSave.PerformLayout();
            this.grpLoad.ResumeLayout(false);
            this.grpLoad.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
