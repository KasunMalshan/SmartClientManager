using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SmartClientManager.Helpers;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Provides AES-256-CBC encryption paired with HMAC-SHA256 integrity verification (Encrypt-then-MAC).
    /// Keys are derived per file from the supplied password and a random 16-byte salt using PBKDF2-SHA256.
    /// </summary>
    public class EncryptionService : IEncryptionService
    {
        private static readonly byte[] MagicHeader = Encoding.ASCII.GetBytes("SCM1");
        private const int SaltSizeBytes = 16;
        private const int IvSizeBytes = 16;
        private const int HmacSizeBytes = 32;
        private const int AesKeySizeBytes = 32; // 256-bit AES key
        private const int HmacKeySizeBytes = 32;
        private const int Pbkdf2Iterations = 100_000;
        private const int MinimumCipherBlockBytes = 16;

        public byte[] Encrypt(byte[] plainBytes, string password)
        {
            if (plainBytes is null)
            {
                throw new ArgumentNullException(nameof(plainBytes));
            }

            if (!ValidationHelper.IsValidEncryptionPassword(password))
            {
                throw new ArgumentException("Encryption password must be at least 6 characters long.", nameof(password));
            }

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
            byte[] iv = RandomNumberGenerator.GetBytes(IvSizeBytes);
            (byte[] aesKey, byte[] hmacKey) = DeriveKeys(password, salt);

            byte[] cipherBytes;
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = aesKey;
                aes.IV = iv;

                using var cipherStream = new MemoryStream();
                using (var cryptoStream = new CryptoStream(cipherStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                    cryptoStream.FlushFinalBlock();
                }

                cipherBytes = cipherStream.ToArray();
            }

            // Envelope: [Magic 4B][Salt 16B][IV 16B][HMAC 32B][Ciphertext >= 16B]
            int headerWithoutHmacLength = MagicHeader.Length + SaltSizeBytes + IvSizeBytes;
            byte[] output = new byte[headerWithoutHmacLength + HmacSizeBytes + cipherBytes.Length];

            Buffer.BlockCopy(MagicHeader, 0, output, 0, MagicHeader.Length);
            Buffer.BlockCopy(salt, 0, output, MagicHeader.Length, SaltSizeBytes);
            Buffer.BlockCopy(iv, 0, output, MagicHeader.Length + SaltSizeBytes, IvSizeBytes);
            Buffer.BlockCopy(cipherBytes, 0, output, headerWithoutHmacLength + HmacSizeBytes, cipherBytes.Length);

            byte[] hmac = ComputeHmac(hmacKey, MagicHeader, salt, iv, cipherBytes);
            Buffer.BlockCopy(hmac, 0, output, headerWithoutHmacLength, HmacSizeBytes);

            CryptographicOperations.ZeroMemory(aesKey);
            CryptographicOperations.ZeroMemory(hmacKey);

            return output;
        }

        public byte[] Decrypt(byte[] encryptedBytes, string password)
        {
            if (encryptedBytes is null)
            {
                throw new ArgumentNullException(nameof(encryptedBytes));
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Decryption password is required.", nameof(password));
            }

            int minimumLength = MagicHeader.Length + SaltSizeBytes + IvSizeBytes + HmacSizeBytes + MinimumCipherBlockBytes;
            if (encryptedBytes.Length < minimumLength)
            {
                throw new InvalidDataException("The file is empty, truncated, or not a valid encrypted Smart Client Manager file.");
            }

            for (int i = 0; i < MagicHeader.Length; i++)
            {
                if (encryptedBytes[i] != MagicHeader[i])
                {
                    throw new InvalidDataException("Invalid file header. Expected an AES-256 encrypted Smart Client Manager file.");
                }
            }

            int offset = MagicHeader.Length;
            byte[] salt = new byte[SaltSizeBytes];
            Buffer.BlockCopy(encryptedBytes, offset, salt, 0, SaltSizeBytes);
            offset += SaltSizeBytes;

            byte[] iv = new byte[IvSizeBytes];
            Buffer.BlockCopy(encryptedBytes, offset, iv, 0, IvSizeBytes);
            offset += IvSizeBytes;

            byte[] expectedHmac = new byte[HmacSizeBytes];
            Buffer.BlockCopy(encryptedBytes, offset, expectedHmac, 0, HmacSizeBytes);
            offset += HmacSizeBytes;

            int cipherLength = encryptedBytes.Length - offset;
            if (cipherLength <= 0 || cipherLength % MinimumCipherBlockBytes != 0)
            {
                throw new InvalidDataException("The encrypted payload length is corrupted.");
            }

            byte[] cipherBytes = new byte[cipherLength];
            Buffer.BlockCopy(encryptedBytes, offset, cipherBytes, 0, cipherLength);

            (byte[] aesKey, byte[] hmacKey) = DeriveKeys(password, salt);

            try
            {
                byte[] actualHmac = ComputeHmac(hmacKey, MagicHeader, salt, iv, cipherBytes);
                if (!CryptographicOperations.FixedTimeEquals(actualHmac, expectedHmac))
                {
                    throw new CryptographicException(
                        "Decryption failed. The encryption password is incorrect or the file data has been corrupted.");
                }

                using Aes aes = Aes.Create();
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = aesKey;
                aes.IV = iv;

                using var plainStream = new MemoryStream();
                using (var cryptoStream = new CryptoStream(plainStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cryptoStream.Write(cipherBytes, 0, cipherBytes.Length);
                    cryptoStream.FlushFinalBlock();
                }

                return plainStream.ToArray();
            }
            catch (CryptographicException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new CryptographicException("Unable to decrypt file due to invalid key or corrupted ciphertext.", ex);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(aesKey);
                CryptographicOperations.ZeroMemory(hmacKey);
            }
        }

        private static (byte[] AesKey, byte[] HmacKey) DeriveKeys(string password, byte[] salt)
        {
            byte[] keyMaterial = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Pbkdf2Iterations,
                HashAlgorithmName.SHA256,
                AesKeySizeBytes + HmacKeySizeBytes);

            byte[] aesKey = new byte[AesKeySizeBytes];
            byte[] hmacKey = new byte[HmacKeySizeBytes];

            Buffer.BlockCopy(keyMaterial, 0, aesKey, 0, AesKeySizeBytes);
            Buffer.BlockCopy(keyMaterial, AesKeySizeBytes, hmacKey, 0, HmacKeySizeBytes);
            CryptographicOperations.ZeroMemory(keyMaterial);

            return (aesKey, hmacKey);
        }

        private static byte[] ComputeHmac(byte[] hmacKey, byte[] magic, byte[] salt, byte[] iv, byte[] cipherBytes)
        {
            using var hmac = new HMACSHA256(hmacKey);
            hmac.TransformBlock(magic, 0, magic.Length, null, 0);
            hmac.TransformBlock(salt, 0, salt.Length, null, 0);
            hmac.TransformBlock(iv, 0, iv.Length, null, 0);
            hmac.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            return hmac.Hash ?? Array.Empty<byte>();
        }
    }
}
