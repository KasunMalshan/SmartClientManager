using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Handles printing and print preview of client records using <see cref="PrintDocument"/>
    /// and <see cref="PrintPreviewDialog"/>, supporting both alphabetical and original storage ordering.
    /// </summary>
    public class PrintService
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly PrintReportBuilder _reportBuilder;

        private IReadOnlyList<Client> _recordsToPrint = Array.Empty<Client>();
        private bool _orderByName;
        private int _currentIndex;
        private int _currentPageNumber;
        private string _printedBy = string.Empty;

        public PrintService(IAuthenticationService authenticationService, IClientService clientService)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
            _reportBuilder = new PrintReportBuilder(authenticationService, clientService);
        }

        public void ShowPrintPreview(IWin32Window? owner, bool orderByName)
        {
            _authenticationService.EnsureCanPrintRecords();

            _orderByName = orderByName;
            _recordsToPrint = _reportBuilder.GetClientsForReport(orderByName);
            _printedBy = _authenticationService.CurrentUser?.Name ?? "Unknown User";

            if (_recordsToPrint.Count == 0)
            {
                throw new InvalidOperationException("There are no client records available to print.");
            }

            using var printDocument = new PrintDocument();
            printDocument.DocumentName = _reportBuilder.BuildReportTitle(orderByName);
            printDocument.DefaultPageSettings.Landscape = true;
            printDocument.BeginPrint += OnBeginPrint;
            printDocument.PrintPage += OnPrintPage;

            using var previewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                Text = "Smart Client Manager - Print Preview",
                WindowState = FormWindowState.Maximized,
                UseAntiAlias = true
            };

            previewDialog.ShowDialog(owner);
        }

        private void OnBeginPrint(object? sender, PrintEventArgs e)
        {
            _currentIndex = 0;
            _currentPageNumber = 0;
        }

        private void OnPrintPage(object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics is null)
            {
                e.HasMorePages = false;
                return;
            }

            _currentPageNumber++;
            Graphics g = e.Graphics;
            Rectangle bounds = e.MarginBounds;

            using var titleFont = new Font("Segoe UI", 15f, FontStyle.Bold);
            using var subtitleFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            using var headerFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var cellFont = new Font("Segoe UI", 9f, FontStyle.Regular);
            using var footerFont = new Font("Segoe UI", 8.5f, FontStyle.Italic);

            using var headerBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var altRowBrush = new SolidBrush(Color.FromArgb(241, 245, 249));
            using var borderPen = new Pen(Color.FromArgb(203, 213, 225), 1f);
            using var stringFormat = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.LineLimit
            };

            float y = bounds.Top;

            // Title & metadata header
            g.DrawString(_reportBuilder.BuildReportTitle(_orderByName), titleFont, Brushes.Black, bounds.Left, y);
            y += titleFont.GetHeight(g) + 4f;

            string metaLine = $"Printed by: {_printedBy}   |   Generated: {DateTime.Now:yyyy-MM-dd HH:mm}   |   Total Records: {_recordsToPrint.Count}";
            g.DrawString(metaLine, subtitleFont, Brushes.DimGray, bounds.Left, y);
            y += subtitleFont.GetHeight(g) + 14f;

            // Column proportions across printable width
            int totalWidth = bounds.Width;
            int[] colWidths =
            {
                (int)(totalWidth * 0.10), // Client ID
                (int)(totalWidth * 0.18), // Name
                (int)(totalWidth * 0.13), // Category
                (int)(totalWidth * 0.14), // Phone
                (int)(totalWidth * 0.21), // Email
                totalWidth - ((int)(totalWidth * 0.10) + (int)(totalWidth * 0.18) + (int)(totalWidth * 0.13) + (int)(totalWidth * 0.14) + (int)(totalWidth * 0.21)) // Address
            };

            string[] headers = { "Client ID", "Client Name", "Category", "Phone Number", "Email", "Address" };
            const float headerRowHeight = 30f;
            const float dataRowHeight = 28f;

            g.FillRectangle(headerBrush, bounds.Left, y, totalWidth, headerRowHeight);
            float x = bounds.Left;
            for (int i = 0; i < headers.Length; i++)
            {
                var cellRect = new RectangleF(x + 6f, y + 6f, colWidths[i] - 12f, headerRowHeight - 10f);
                g.DrawString(headers[i], headerFont, Brushes.White, cellRect, stringFormat);
                x += colWidths[i];
            }

            y += headerRowHeight;

            float bottomLimit = bounds.Bottom - 30f;
            int rowOnPage = 0;

            while (_currentIndex < _recordsToPrint.Count)
            {
                if (y + dataRowHeight > bottomLimit)
                {
                    DrawFooter(g, bounds, footerFont, _currentPageNumber);
                    e.HasMorePages = true;
                    return;
                }

                Client client = _recordsToPrint[_currentIndex];
                if (rowOnPage % 2 == 1)
                {
                    g.FillRectangle(altRowBrush, bounds.Left, y, totalWidth, dataRowHeight);
                }

                string[] values =
                {
                    client.ClientId,
                    client.ClientName,
                    client.CategoryDisplay,
                    client.PhoneNumber,
                    client.Email,
                    client.Address
                };

                x = bounds.Left;
                for (int i = 0; i < values.Length; i++)
                {
                    var cellRect = new RectangleF(x + 6f, y + 5f, colWidths[i] - 12f, dataRowHeight - 8f);
                    g.DrawString(values[i], cellFont, Brushes.Black, cellRect, stringFormat);
                    x += colWidths[i];
                }

                g.DrawLine(borderPen, bounds.Left, y + dataRowHeight, bounds.Right, y + dataRowHeight);

                y += dataRowHeight;
                rowOnPage++;
                _currentIndex++;
            }

            DrawFooter(g, bounds, footerFont, _currentPageNumber);
            e.HasMorePages = false;
        }

        private static void DrawFooter(Graphics g, Rectangle bounds, Font footerFont, int pageNumber)
        {
            string footerText = $"Smart Client Manager (CRS)   •   Page {pageNumber}";
            g.DrawString(footerText, footerFont, Brushes.DimGray, bounds.Left, bounds.Bottom - 18f);
        }
    }
}
