using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SmartClientManager.Models;
using SmartClientManager.Services;
using Xunit;

namespace SmartClientManager.Tests
{
    public class FileAndEncryptionTests : IDisposable
    {
        private readonly string _tempDirectory;

        public FileAndEncryptionTests()
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), $"SmartClientManagerTests_{Guid.NewGuid():N}");
            Directory.CreateDirectory(_tempDirectory);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        private static (AuthenticationService Auth, FileService FileService, EncryptionService Encryption) CreateServicesAsAdmin()
        {
            var auth = new AuthenticationService();
            auth.Login("admin", "Admin@123");
            var encryption = new EncryptionService();
            var fileService = new FileService(auth, encryption);
            return (auth, fileService, encryption);
        }

        private static List<Client> SampleClients()
        {
            return new List<Client>
            {
                new("CL-0001", "Alpha Software Ltd", "123, \"Main\" Street, Colombo", "+94 77 123 4567", "alpha@example.com", ProductCategory.Software),
                new("CL-0002", "Beta Hardware", "45 Kandy Road, Peradeniya", "0812389000", "beta@example.com", ProductCategory.LaptopsAndPC)
            };
        }

        [Fact]
        public void EncryptionService_EncryptAndDecrypt_RestoresOriginalPayload()
        {
            var encryption = new EncryptionService();
            byte[] original = Encoding.UTF8.GetBytes("Sensitive client data payload for AES-256 test");

            byte[] encrypted = encryption.Encrypt(original, "StrongPass#2026");
            byte[] decrypted = encryption.Decrypt(encrypted, "StrongPass#2026");

            Assert.NotEqual(original, encrypted);
            Assert.Equal(original, decrypted);
        }

        [Fact]
        public void FileService_SaveAndLoadCsv_PreservesAllFieldsWithoutPlaintextOnDisk()
        {
            var (_, fileService, _) = CreateServicesAsAdmin();
            List<Client> input = SampleClients();
            string path = Path.Combine(_tempDirectory, "clients.csv.enc");

            fileService.SaveClients(path, input, ClientFileFormat.Csv, "Pass1234!");

            string rawDiskText = Encoding.UTF8.GetString(File.ReadAllBytes(path));
            Assert.DoesNotContain("alpha@example.com", rawDiskText);
            Assert.DoesNotContain("Alpha Software Ltd", rawDiskText);

            IReadOnlyList<Client> loaded = fileService.LoadClients(path, ClientFileFormat.Csv, "Pass1234!");

            Assert.Equal(2, loaded.Count);
            Assert.Equal("123, \"Main\" Street, Colombo", loaded[0].Address);
            Assert.Equal(ProductCategory.LaptopsAndPC, loaded[1].Category);
        }

        [Fact]
        public void FileService_SaveAndLoadJson_PreservesAllFieldsWithoutPlaintextOnDisk()
        {
            var (_, fileService, _) = CreateServicesAsAdmin();
            List<Client> input = SampleClients();
            string path = Path.Combine(_tempDirectory, "clients.json.enc");

            fileService.SaveClients(path, input, ClientFileFormat.Json, "JsonSecret99");

            string rawDiskText = Encoding.UTF8.GetString(File.ReadAllBytes(path));
            Assert.DoesNotContain("beta@example.com", rawDiskText);

            IReadOnlyList<Client> loaded = fileService.LoadClients(path, ClientFileFormat.Json, "JsonSecret99");

            Assert.Equal(2, loaded.Count);
            Assert.Equal("CL-0001", loaded[0].ClientId);
            Assert.Equal(ProductCategory.Software, loaded[0].Category);
            Assert.Equal("CL-0002", loaded[1].ClientId);
            Assert.Equal(ProductCategory.LaptopsAndPC, loaded[1].Category);
        }

        [Fact]
        public void FileService_LoadWithWrongPasswordOrCorruptedOrMissingFile_ThrowsExpectedErrors()
        {
            var (_, fileService, _) = CreateServicesAsAdmin();
            List<Client> input = SampleClients();
            string validPath = Path.Combine(_tempDirectory, "valid.json.enc");
            fileService.SaveClients(validPath, input, ClientFileFormat.Json, "CorrectKey123");

            // 1. Wrong password
            Assert.Throws<CryptographicException>(() =>
                fileService.LoadClients(validPath, ClientFileFormat.Json, "WrongKey123"));

            // 2. Corrupted encrypted file bytes
            string corruptedPath = Path.Combine(_tempDirectory, "corrupted.json.enc");
            byte[] tampered = File.ReadAllBytes(validPath);
            tampered[tampered.Length - 5] ^= 0xFF;
            File.WriteAllBytes(corruptedPath, tampered);

            Assert.Throws<CryptographicException>(() =>
                fileService.LoadClients(corruptedPath, ClientFileFormat.Json, "CorrectKey123"));

            // 3. Invalid non-encrypted file
            string plainPath = Path.Combine(_tempDirectory, "not_encrypted.txt");
            File.WriteAllText(plainPath, "plaintext invalid file");

            Assert.Throws<InvalidDataException>(() =>
                fileService.LoadClients(plainPath, ClientFileFormat.Csv, "CorrectKey123"));

            // 4. Missing file
            string missingPath = Path.Combine(_tempDirectory, "does_not_exist.csv.enc");
            Assert.Throws<FileNotFoundException>(() =>
                fileService.LoadClients(missingPath, ClientFileFormat.Csv, "CorrectKey123"));
        }
    }
}
