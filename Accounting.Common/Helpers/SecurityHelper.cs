using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Cryptography;
using System.Text;

namespace Accounting.Common.Helpers;

public static class SecurityHelper
{
    private const string Key = "hRd48Wn+sQNGHU94m+v6wSMYJ0nwGIV8qTTxOuW71ac=";
    private const string IV = "28ugmuPzirrlQM5jrWKDVQ==";
    private static readonly RandomNumberGenerator random = RandomNumberGenerator.Create();

    public static string Getsha256Hash(string value)
    {
        var algoritm = new SHA256CryptoServiceProvider();
        var byteValue = Encoding.UTF8.GetBytes(value);
        var byteHash = algoritm.ComputeHash(byteValue);
        return Convert.ToBase64String(byteHash);
    }

    public static string EncryptString(this string plainText)
    {
        var keyBytes = Convert.FromBase64String(Key);
        var ivBytes = Convert.FromBase64String(IV);

        using var aesAlg = Aes.Create();
        aesAlg.Key = keyBytes;
        aesAlg.IV = ivBytes;

        var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

        using var msEncrypt = new MemoryStream();
        using var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
        using var swEncrypt = new StreamWriter(csEncrypt);
        // نوشتن متن رمزگذاری‌شده در جریان
        swEncrypt.Write(plainText);
        swEncrypt.Flush();
        csEncrypt.FlushFinalBlock();

        // تبدیل آرایه بایت‌ها به رشته Base64
        return Convert.ToBase64String(msEncrypt.ToArray());
    }

    public static string DecryptString(this string cipherTextBase64)
    {
        var keyBytes = Convert.FromBase64String(Key);
        var ivBytes = Convert.FromBase64String(IV);

        // تبدیل متن Base64 رمزگذاری‌شده به آرایه بایتی
        var cipherTextBytes = Convert.FromBase64String(cipherTextBase64);

        using var aesAlg = Aes.Create();
        aesAlg.Key = keyBytes;
        aesAlg.IV = ivBytes;

        var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

        using var msDecrypt = new MemoryStream(cipherTextBytes);
        using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
        using var srDecrypt = new StreamReader(csDecrypt);
        // خواندن و بازگرداندن متن رمزگشایی‌شده
        return srDecrypt.ReadToEnd();
    }
}