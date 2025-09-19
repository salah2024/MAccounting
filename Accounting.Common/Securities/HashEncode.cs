using System.Text;
using System.Security.Cryptography;

namespace Accounting.Common.Securities;

public static class HashEncode
{
    public static string HashPassword(string password)
    {
        Byte[] MainBytes;
        Byte[] EncodeBytes;

        MD5 md5;
        md5 = new MD5CryptoServiceProvider();
        MainBytes = ASCIIEncoding.Default.GetBytes(password);
        EncodeBytes = md5.ComputeHash(MainBytes);
        return BitConverter.ToString(EncodeBytes);
    }
}