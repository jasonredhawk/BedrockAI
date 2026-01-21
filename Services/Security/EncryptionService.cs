using System.Security.Cryptography;
using System.Text;
using Microsoft.Maui.Storage;

namespace BedrockAI.Services.Security;

public interface IEncryptionService
{
    string Protect(string plaintext);
    string Unprotect(string protectedText);
}

public class EncryptionService : IEncryptionService
{
    private const string KeyStorageName = "BedrockAI.EncryptionKey";

    public string Protect(string plaintext)
    {
        var key = GetOrCreateKey();
        using var aes = Aes.Create();
        aes.Key = key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        var cipherBytes = encryptor.TransformFinalBlock(plaintextBytes, 0, plaintextBytes.Length);

        return $"{Convert.ToBase64String(aes.IV)}:{Convert.ToBase64String(cipherBytes)}";
    }

    public string Unprotect(string protectedText)
    {
        var key = GetOrCreateKey();
        var parts = protectedText.Split(':', 2);
        if (parts.Length != 2)
        {
            throw new CryptographicException("Encrypted payload is invalid.");
        }

        var iv = Convert.FromBase64String(parts[0]);
        var cipherBytes = Convert.FromBase64String(parts[1]);

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }

    private static byte[] GetOrCreateKey()
    {
        var existingKey = SecureStorage.Default.GetAsync(KeyStorageName).Result;
        if (!string.IsNullOrEmpty(existingKey))
        {
            return Convert.FromBase64String(existingKey);
        }

        using var rng = RandomNumberGenerator.Create();
        var key = new byte[32];
        rng.GetBytes(key);

        SecureStorage.Default.SetAsync(KeyStorageName, Convert.ToBase64String(key)).Wait();
        return key;
    }
}
