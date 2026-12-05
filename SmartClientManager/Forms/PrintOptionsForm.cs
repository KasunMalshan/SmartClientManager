using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    /// <summary>
    /// Allows users to choose Ordered (alphabetical by name) or Unordered (original storage order)
    /// printing and launches <see cref="PrintPreviewDialog"/> via <see cref="PrintService"/>.
    /// </summary>
    public partial class PrintOptionsForm : Form
    {
        private readonly IClientService _clientService;
        private readonly PrintService _printService;

        public PrintOptionsForm(IClientService clientService, PrintService printService)
        {
            _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));
            _printService = printService ?? throw new ArgumentNullException(nameof(printService));

            InitializeComponent();
            ThemeHelper.StylePrimaryButton(btnOpenPreview);
            ConfigurePreviewGrid();
            RefreshPreviewList();
        }

        private void ConfigurePreviewGrid()
        {
            ThemeHelper.StyleDataGridView(dgvPrintPreviewList);
            dgvPrintPreviewList.AutoGenerateColumns = false;
            dgvPrintPreviewList.Columns.Clear();

            dgvPrintPreviewList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.ClientId),
                HeaderText = "Client ID",
                FillWeight = 14
            });
            dgvPrintPreviewList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.ClientName),
                HeaderText = "Client Name",
                FillWeight = 22
            });
            dgvPrintPreviewList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.CategoryDisplay),
                HeaderText = "Category",
                FillWeight = 16
            });
            dgvPrintPreviewList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.PhoneNumber),
                HeaderText = "Phone",
                FillWeight = 16
            });
            dgvPrintPreviewList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Client.Email),
                HeaderText = "Email",
                FillWeight = 32
            });
        }

        private void RefreshPreviewList()
        {
            bool orderByName = rbOrderByName.Checked;
            IReadOnlyList<Client> clients = _clientService.GetAllClients(orderByName);

            dgvPrintPreviewList.DataSource = new List<Client>(clients);
            string modeLabel = orderByName
                ? "Ordered alphabetically by Client Name"
                : "Unordered (Original storage order)";
            lblRecordCount.Text = $"{clients.Count} client record(s) queued — {modeLabel}.";
            btnOpenPreview.Enabled = clients.Count > 0;
        }

        private void OrderOption_CheckedChanged(object? sender, EventArgs e)
        {
            RefreshPreviewList();
        }

        private void BtnOpenPreview_Click(object? sender, EventArgs e)
        {
            try
            {
                _printService.ShowPrintPreview(this, rbOrderByName.Checked);
            }
            catch (Exception ex) when (
                ex is InvalidOperationException ||
                ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"Could not open print preview: {ex.Message}",
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
