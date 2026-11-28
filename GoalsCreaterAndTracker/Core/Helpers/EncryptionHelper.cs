using System.Security.Cryptography;
using System.Text;

public static class EncryptionHelper
{
    public static string Encrypt(string plainKey)
    {
        if (string.IsNullOrWhiteSpace(plainKey)) return string.Empty;
        byte[] bytes = Encoding.UTF8.GetBytes(plainKey);
        byte[] encrypted = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(encrypted);
    }

    public static string Decrypt(string encryptedBase64)
    {
        if (string.IsNullOrWhiteSpace(encryptedBase64)) return string.Empty;
        try
        {
            byte[] encrypted = Convert.FromBase64String(encryptedBase64);
            byte[] decrypted = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(decrypted);
        }
        catch
        {
            // Returns empty if moved to another Windows account/PC where decryption fails
            return string.Empty;
        }
    }
}