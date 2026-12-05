using System.Collections.Generic;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Supported encrypted data interchange formats.
    /// </summary>
    public enum ClientFileFormat
    {
        Csv = 0,
        Json = 1
    }

    /// <summary>
    /// Contract for encrypted CSV and JSON persistence of client records.
    /// </summary>
    public interface IFileService
    {
        void SaveClients(string filePath, IReadOnlyList<Client> clients, ClientFileFormat format, string encryptionPassword);
        IReadOnlyList<Client> LoadClients(string filePath, ClientFileFormat expectedFormat, string encryptionPassword);
    }
}
