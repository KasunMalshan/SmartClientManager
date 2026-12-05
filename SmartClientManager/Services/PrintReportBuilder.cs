using System;
using System.Collections.Generic;
using System.Text;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Prepares ordered or unordered client lists and report metadata for printing
    /// while enforcing print authorization in the service layer.
    /// </summary>
    public class PrintReportBuilder
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IClientService _clientService;

        public PrintReportBuilder(IAuthenticationService authenticationService, IClientService clientService)
        {
            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
            _clientService = clientService
                ?? throw new ArgumentNullException(nameof(clientService));
        }

        public IReadOnlyList<Client> GetClientsForReport(bool orderByName)
        {
            _authenticationService.EnsureCanPrintRecords();
            return _clientService.GetAllClients(orderByName);
        }

        public string BuildReportTitle(bool orderByName)
        {
            return orderByName
                ? "Smart Client Manager - Client Directory (Ordered by Name)"
                : "Smart Client Manager - Client Directory (Original Storage Order)";
        }

        public string BuildTextSummary(bool orderByName)
        {
            IReadOnlyList<Client> records = GetClientsForReport(orderByName);
            var sb = new StringBuilder();
            sb.AppendLine(BuildReportTitle(orderByName));
            sb.AppendLine($"Total Records: {records.Count}");

            foreach (Client client in records)
            {
                sb.AppendLine(
                    $"{client.ClientId} | {client.ClientName} | {client.CategoryDisplay} | {client.PhoneNumber} | {client.Email} | {client.Address}");
            }

            return sb.ToString();
        }
    }
}
