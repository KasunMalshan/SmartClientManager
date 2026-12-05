using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Forms
{
    partial class LoginForm
    {
        private IContainer? components = null;

        private Panel pnlLeftBrand = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private Label lblBrandFeatures = null!;
        private Panel pnlRightForm = null!;
        private Label lblHeading = null!;
        private Label lblSubheading = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Label lblError = null!;
        private Button btnLogin = null!;
        private Button btnRegisterAccount = null!;
        private Button btnExit = null!;
        private Panel pnlDemoHint = null!;
        private Label lblDemoHint = null!;
        private Label lblStorageMode = null!;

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
            this.pnlLeftBrand = new Panel();
            this.lblBrandTitle = new Label();
            this.lblBrandSubtitle = new Label();
            this.lblBrandFeatures = new Label();
            this.pnlRightForm = new Panel();
            this.lblHeading = new Label();
            this.lblSubheading = new Label();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.chkShowPassword = new CheckBox();
            this.lblError = new Label();
            this.btnLogin = new Button();
            this.btnRegisterAccount = new Button();
            this.btnExit = new Button();
            this.pnlDemoHint = new Panel();
            this.lblDemoHint = new Label();
            this.lblStorageMode = new Label();

            this.pnlLeftBrand.SuspendLayout();
            this.pnlRightForm.SuspendLayout();
            this.pnlDemoHint.SuspendLayout();
            this.SuspendLayout();

            // pnlLeftBrand
            this.pnlLeftBrand.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlLeftBrand.Dock = DockStyle.Left;
            this.pnlLeftBrand.Location = new Point(0, 0);
            this.pnlLeftBrand.Name = "pnlLeftBrand";
            this.pnlLeftBrand.Padding = new Padding(28, 42, 28, 28);
            this.pnlLeftBrand.Size = new Size(300, 480);

            this.lblBrandTitle.AutoSize = false;
            this.lblBrandTitle.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
            this.lblBrandTitle.ForeColor = Color.White;
            this.lblBrandTitle.Location = new Point(28, 42);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new Size(244, 72);
            this.lblBrandTitle.Text = "Smart Client\nManager";

            this.lblBrandSubtitle.AutoSize = false;
            this.lblBrandSubtitle.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            this.lblBrandSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblBrandSubtitle.Location = new Point(28, 122);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new Size(244, 42);
            this.lblBrandSubtitle.Text = "Client Registration System (CRS)\nStandalone .NET 8 Desktop Edition";

            this.lblBrandFeatures.AutoSize = false;
            this.lblBrandFeatures.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.lblBrandFeatures.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblBrandFeatures.Location = new Point(28, 195);
            this.lblBrandFeatures.Name = "lblBrandFeatures";
            this.lblBrandFeatures.Size = new Size(244, 210);
            this.lblBrandFeatures.Text =
                "• Role-Based Access Control\n\n" +
                "• Fast Client Search & Filtering\n\n" +
                "• AES-256 Encrypted CSV & JSON\n\n" +
                "• Ordered & Unordered Printing";

            this.pnlLeftBrand.Controls.Add(this.lblBrandFeatures);
            this.pnlLeftBrand.Controls.Add(this.lblBrandSubtitle);
            this.pnlLeftBrand.Controls.Add(this.lblBrandTitle);

            // pnlRightForm
            this.pnlRightForm.BackColor = Color.White;
            this.pnlRightForm.Dock = DockStyle.Fill;
            this.pnlRightForm.Location = new Point(300, 0);
            this.pnlRightForm.Name = "pnlRightForm";
            this.pnlRightForm.Size = new Size(460, 480);

            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new Font("Segoe UI", 17f, FontStyle.Bold);
            this.lblHeading.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblHeading.Location = new Point(44, 38);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "Sign In";

            this.lblSubheading.AutoSize = true;
            this.lblSubheading.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.lblSubheading.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSubheading.Location = new Point(46, 74);
            this.lblSubheading.Name = "lblSubheading";
            this.lblSubheading.Text = "Enter your Admin or Staff credentials to continue.";

            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblUsername.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblUsername.Location = new Point(46, 118);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Text = "Username";

            this.txtUsername.Font = new Font("Segoe UI", 10.5f);
            this.txtUsername.Location = new Point(46, 142);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new Size(364, 29);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblPassword.Location = new Point(46, 186);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password";

            this.txtPassword.Font = new Font("Segoe UI", 10.5f);
            this.txtPassword.Location = new Point(46, 210);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(364, 29);
            this.txtPassword.UseSystemPasswordChar = true;

            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new Font("Segoe UI", 9f);
            this.chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
            this.chkShowPassword.Location = new Point(46, 248);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

            this.lblError.AutoSize = false;
            this.lblError.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblError.ForeColor = Color.FromArgb(220, 38, 38);
            this.lblError.Location = new Point(46, 276);
            this.lblError.Name = "lblError";
            this.lblError.Size = new Size(364, 34);
            this.lblError.Text = string.Empty;

            this.btnLogin.Location = new Point(46, 314);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(156, 38);
            this.btnLogin.Text = "Login";
            this.btnLogin.Click += BtnLogin_Click;

            this.btnRegisterAccount.Location = new Point(210, 314);
            this.btnRegisterAccount.Name = "btnRegisterAccount";
            this.btnRegisterAccount.Size = new Size(116, 38);
            this.btnRegisterAccount.Text = "Register";
            this.btnRegisterAccount.Click += BtnRegisterAccount_Click;

            this.btnExit.Location = new Point(334, 314);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new Size(76, 38);
            this.btnExit.Text = "Exit";
            this.btnExit.Click += BtnExit_Click;

            this.pnlDemoHint.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlDemoHint.Location = new Point(46, 366);
            this.pnlDemoHint.Name = "pnlDemoHint";
            this.pnlDemoHint.Padding = new Padding(10);
            this.pnlDemoHint.Size = new Size(364, 66);

            this.lblDemoHint.Dock = DockStyle.Fill;
            this.lblDemoHint.Font = new Font("Segoe UI", 8.5f);
            this.lblDemoHint.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblDemoHint.Name = "lblDemoHint";
            this.lblDemoHint.Text =
                "Default Accounts (for demonstration):\n" +
                "• Admin:  admin  /  Admin@123\n" +
                "• Staff:  staff  /  Staff@123";

            this.lblStorageMode.AutoSize = true;
            this.lblStorageMode.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            this.lblStorageMode.ForeColor = Color.FromArgb(22, 163, 74);
            this.lblStorageMode.Location = new Point(46, 444);
            this.lblStorageMode.Name = "lblStorageMode";
            this.lblStorageMode.Text = "Database: Connected";

            this.pnlDemoHint.Controls.Add(this.lblDemoHint);

            this.pnlRightForm.Controls.Add(this.lblStorageMode);
            this.pnlRightForm.Controls.Add(this.pnlDemoHint);
            this.pnlRightForm.Controls.Add(this.btnExit);
            this.pnlRightForm.Controls.Add(this.btnRegisterAccount);
            this.pnlRightForm.Controls.Add(this.btnLogin);
            this.pnlRightForm.Controls.Add(this.lblError);
            this.pnlRightForm.Controls.Add(this.chkShowPassword);
            this.pnlRightForm.Controls.Add(this.txtPassword);
            this.pnlRightForm.Controls.Add(this.lblPassword);
            this.pnlRightForm.Controls.Add(this.txtUsername);
            this.pnlRightForm.Controls.Add(this.lblUsername);
            this.pnlRightForm.Controls.Add(this.lblSubheading);
            this.pnlRightForm.Controls.Add(this.lblHeading);

            // LoginForm
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(760, 480);
            this.Controls.Add(this.pnlRightForm);
            this.Controls.Add(this.pnlLeftBrand);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Smart Client Manager - Login";

            this.pnlLeftBrand.ResumeLayout(false);
            this.pnlRightForm.ResumeLayout(false);
            this.pnlRightForm.PerformLayout();
            this.pnlDemoHint.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
