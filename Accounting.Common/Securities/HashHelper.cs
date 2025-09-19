using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Common.Securities;

public class HashHelper
{
    private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();

    public static string CreateHash(string password)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        using var argon2 = new Konscious.Security.Cryptography.Argon2id(passwordBytes);

        argon2.DegreeOfParallelism = Environment.ProcessorCount > 4 ? 4 : Environment.ProcessorCount;
        argon2.MemorySize = 65536; // 64 mb
        argon2.Iterations = 4;

        byte[] salt = GenerateRandomSalt(16);
        argon2.Salt = salt;

        byte[] hash = argon2.GetBytes(32);
        return $"$argon2id$v=19$m={argon2.MemorySize},t={argon2.Iterations},p={argon2.DegreeOfParallelism}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool CompareHash(string password, string storedHash)
    {
        // نمونه‌ای از هش ذخیره‌شده: 
        // $argon2id$v=19$m=65536,t=4,p=4$saltBase64$hashBase64

        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            throw new ArgumentException("Password and stored hash cannot be null or empty.");

        var parts = storedHash.Split('$');
        if (parts.Length != 6 || parts[1] != "argon2id")
            throw new FormatException("Invalid hash format.");

        // استخراج پارامترها
        var parameters = parts[3].Split(',');
        int memorySize = int.Parse(parameters[0].Split('=')[1]);
        int iterations = int.Parse(parameters[1].Split('=')[1]);
        int parallelism = int.Parse(parameters[2].Split('=')[1]);

        byte[] salt = Convert.FromBase64String(parts[4]);
        byte[] storedHashBytes = Convert.FromBase64String(parts[5]);

        // تولید هش جدید با استفاده از اطلاعات استخراج شده
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        using var argon2 = new Konscious.Security.Cryptography.Argon2id(passwordBytes)
        {
            DegreeOfParallelism = parallelism,
            MemorySize = memorySize,
            Iterations = iterations,
            Salt = salt
        };

        byte[] computedHash = argon2.GetBytes(storedHashBytes.Length);

        // مقایسه هش‌ها
        return CryptographicOperations.FixedTimeEquals(storedHashBytes, computedHash);
    }

    static byte[] GenerateRandomSalt(int length)
    {
        if (length <= 0)
            throw new ArgumentException("Salt length must be a positive integer.");

        byte[] salt = new byte[length];
        Rng.GetBytes(salt);
        return salt;
    }
}