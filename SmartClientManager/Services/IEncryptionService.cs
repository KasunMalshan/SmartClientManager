namespace SmartClientManager.Services
{
    /// <summary>
    /// Contract for AES-256 authenticated encryption and decryption of client payloads.
    /// </summary>
    public interface IEncryptionService
    {
        byte[] Encrypt(byte[] plainBytes, string password);
        byte[] Decrypt(byte[] encryptedBytes, string password);
    }
}
