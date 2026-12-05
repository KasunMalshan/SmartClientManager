using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Forms
{
    partial class PrintOptionsForm
    {
        private IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private GroupBox grpOrderOptions = null!;
        private RadioButton rbOrderByName = null!;
        private RadioButton rbUnordered = null!;
        private Label lblOrderDescription = null!;
        private Button btnOpenPreview = null!;
        private GroupBox grpPreviewSummary = null!;
        private Label lblRecordCount = null!;
        private DataGridView dgvPrintPreviewList = null!;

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
            this.grpOrderOptions = new GroupBox();
            this.rbOrderByName = new RadioButton();
            this.rbUnordered = new RadioButton();
            this.lblOrderDescription = new Label();
            this.btnOpenPreview = new Button();
            this.grpPreviewSummary = new GroupBox();
            this.lblRecordCount = new Label();
            this.dgvPrintPreviewList = new DataGridView();

            this.pnlHeader.SuspendLayout();
            this.grpOrderOptions.SuspendLayout();
            this.grpPreviewSummary.SuspendLayout();
            ((ISupportInitialize)this.dgvPrintPreviewList).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(840, 74);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Print Client Records";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 9.5f);
            this.lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new Point(26, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Choose an ordering option and open the Print Preview dialog before printing.";

            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // grpOrderOptions
            this.grpOrderOptions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpOrderOptions.BackColor = Color.White;
            this.grpOrderOptions.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.grpOrderOptions.Location = new Point(24, 86);
            this.grpOrderOptions.Name = "grpOrderOptions";
            this.grpOrderOptions.Size = new Size(792, 132);
            this.grpOrderOptions.TabStop = false;
            this.grpOrderOptions.Text = "Print Sort Order";

            this.rbOrderByName.AutoSize = true;
            this.rbOrderByName.Checked = true;
            this.rbOrderByName.Font = new Font("Segoe UI", 10f);
            this.rbOrderByName.Location = new Point(20, 34);
            this.rbOrderByName.Name = "rbOrderByName";
            this.rbOrderByName.Text = "Ordered by Client Name (A - Z)";
            this.rbOrderByName.CheckedChanged += OrderOption_CheckedChanged;

            this.rbUnordered.AutoSize = true;
            this.rbUnordered.Font = new Font("Segoe UI", 10f);
            this.rbUnordered.Location = new Point(300, 34);
            this.rbUnordered.Name = "rbUnordered";
            this.rbUnordered.Text = "Unordered (Original Storage Order)";
            this.rbUnordered.CheckedChanged += OrderOption_CheckedChanged;

            this.lblOrderDescription.AutoSize = true;
            this.lblOrderDescription.Font = new Font("Segoe UI", 9f);
            this.lblOrderDescription.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblOrderDescription.Location = new Point(20, 74);
            this.lblOrderDescription.Name = "lblOrderDescription";
            this.lblOrderDescription.Text = "Preview below reflects the exact sequence that will appear in PrintPreviewDialog.";

            this.btnOpenPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnOpenPreview.Location = new Point(564, 72);
            this.btnOpenPreview.Name = "btnOpenPreview";
            this.btnOpenPreview.Size = new Size(206, 38);
            this.btnOpenPreview.Text = "Open Print Preview";
            this.btnOpenPreview.Click += BtnOpenPreview_Click;

            this.grpOrderOptions.Controls.Add(this.btnOpenPreview);
            this.grpOrderOptions.Controls.Add(this.lblOrderDescription);
            this.grpOrderOptions.Controls.Add(this.rbUnordered);
            this.grpOrderOptions.Controls.Add(this.rbOrderByName);

            // grpPreviewSummary
            this.grpPreviewSummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grpPreviewSummary.BackColor = Color.White;
            this.grpPreviewSummary.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.grpPreviewSummary.Location = new Point(24, 232);
            this.grpPreviewSummary.Name = "grpPreviewSummary";
            this.grpPreviewSummary.Padding = new Padding(14, 10, 14, 14);
            this.grpPreviewSummary.Size = new Size(792, 310);
            this.grpPreviewSummary.TabStop = false;
            this.grpPreviewSummary.Text = "Records Queued for Printing";

            this.lblRecordCount.Dock = DockStyle.Top;
            this.lblRecordCount.Font = new Font("Segoe UI", 9.5f);
            this.lblRecordCount.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new Size(764, 28);
            this.lblRecordCount.Text = "0 records queued.";

            this.dgvPrintPreviewList.Dock = DockStyle.Fill;
            this.dgvPrintPreviewList.Location = new Point(14, 52);
            this.dgvPrintPreviewList.Name = "dgvPrintPreviewList";
            this.dgvPrintPreviewList.Size = new Size(764, 244);

            this.grpPreviewSummary.Controls.Add(this.dgvPrintPreviewList);
            this.grpPreviewSummary.Controls.Add(this.lblRecordCount);

            // PrintOptionsForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ClientSize = new Size(840, 560);
            this.Controls.Add(this.grpPreviewSummary);
            this.Controls.Add(this.grpOrderOptions);
            this.Controls.Add(this.pnlHeader);
            this.Name = "PrintOptionsForm";
            this.Text = "Print Client Records";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpOrderOptions.ResumeLayout(false);
            this.grpOrderOptions.PerformLayout();
            this.grpPreviewSummary.ResumeLayout(false);
            ((ISupportInitialize)this.dgvPrintPreviewList).EndInit();
            this.ResumeLayout(false);
        }
    }
}
