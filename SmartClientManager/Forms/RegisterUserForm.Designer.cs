using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Forms
{
    partial class RegisterUserForm
    {
        private IContainer? components = null;

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblRole = null!;
        private ComboBox cmbRole = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblConfirmPassword = null!;
        private TextBox txtConfirmPassword = null!;
        private Label lblError = null!;
        private Button btnCreateAccount = null!;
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
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblRole = new Label();
            this.cmbRole = new ComboBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblConfirmPassword = new Label();
            this.txtConfirmPassword = new TextBox();
            this.lblError = new Label();
            this.btnCreateAccount = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new Point(28, 22);
            this.lblTitle.Text = "Register User Account";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 9.5f);
            this.lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new Point(30, 54);
            this.lblSubtitle.Text = "Create an Admin or Staff account to access Smart Client Manager.";

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblFullName.Location = new Point(30, 92);
            this.lblFullName.Text = "Full Name *";

            this.txtFullName.Font = new Font("Segoe UI", 10f);
            this.txtFullName.Location = new Point(30, 116);
            this.txtFullName.Size = new Size(380, 27);

            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblUsername.Location = new Point(30, 154);
            this.lblUsername.Text = "Username *";

            this.txtUsername.Font = new Font("Segoe UI", 10f);
            this.txtUsername.Location = new Point(30, 178);
            this.txtUsername.Size = new Size(210, 27);

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblRole.Location = new Point(256, 154);
            this.lblRole.Text = "Role *";

            this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new Font("Segoe UI", 10f);
            this.cmbRole.Location = new Point(256, 178);
            this.cmbRole.Size = new Size(154, 27);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblPassword.Location = new Point(30, 218);
            this.lblPassword.Text = "Password * (min 6 characters)";

            this.txtPassword.Font = new Font("Segoe UI", 10f);
            this.txtPassword.Location = new Point(30, 242);
            this.txtPassword.Size = new Size(380, 27);
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.lblConfirmPassword.Location = new Point(30, 280);
            this.lblConfirmPassword.Text = "Confirm Password *";

            this.txtConfirmPassword.Font = new Font("Segoe UI", 10f);
            this.txtConfirmPassword.Location = new Point(30, 304);
            this.txtConfirmPassword.Size = new Size(380, 27);
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.lblError.AutoSize = false;
            this.lblError.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblError.ForeColor = Color.FromArgb(220, 38, 38);
            this.lblError.Location = new Point(30, 340);
            this.lblError.Size = new Size(380, 34);
            this.lblError.Text = string.Empty;

            this.btnCreateAccount.Location = new Point(30, 382);
            this.btnCreateAccount.Size = new Size(240, 38);
            this.btnCreateAccount.Text = "Create Account";
            this.btnCreateAccount.Click += BtnCreateAccount_Click;

            this.btnCancel.Location = new Point(282, 382);
            this.btnCancel.Size = new Size(128, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += BtnCancel_Click;

            this.AcceptButton = this.btnCreateAccount;
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(442, 444);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreateAccount);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterUserForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Register New User";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
