using System;
using System.Security.Cryptography;
using System.Text;

namespace Terranova.CrossPlatform.Core.Abstractions;

public static partial class SecurityExtensions
{
    public const int DefaultSaltLength = 32;
    public const int DefaultHashIterations = 1000;
    public const int DefaultPseudoRandomKeyBytes = 32;

    public static bool CheckHashedPassword(this string hashedPassword, string cleanPassword)
    {
        byte[] byHashedPasswordWithSalt = hashedPassword.FromBase64();
        byte[] bySalt = new byte[DefaultSaltLength];
        Buffer.BlockCopy(byHashedPasswordWithSalt, byHashedPasswordWithSalt.Length - DefaultSaltLength, bySalt, 0, DefaultSaltLength);
        byte[] byCleanPassword = Encoding.UTF8.GetBytes(cleanPassword);
        byte[] byComputedHashedPassword = HashPassword(byCleanPassword, bySalt, DefaultHashIterations);
        string computedHashedPesswordWithSalt = byComputedHashedPassword.Append(bySalt).ToBase64();

        return computedHashedPesswordWithSalt == hashedPassword;
    }

    public static string HashPassword(this string password)
    {
        byte[] byPassword = Encoding.UTF8.GetBytes(password);
        byte[] bySalt = GenerateSalt(DefaultSaltLength);
        byte[] byHashedPassword = HashPassword(byPassword, bySalt, DefaultHashIterations);
        byte[] byHashedPasswordWithSalt = byHashedPassword.Append(bySalt);

        return byHashedPasswordWithSalt.ToBase64();
    }

    public static byte[] HashPassword(this byte[] password, byte[] salt, int iterations)
    {
        using (var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, salt, iterations))
        {
            return rfc2898DeriveBytes.GetBytes(DefaultPseudoRandomKeyBytes);
        }
    }

    public static byte[] GenerateSalt(this int length)
    {
        using (var randomNumberGenerator = new RNGCryptoServiceProvider())
        {
            var randomNumber = new byte[length];
            randomNumberGenerator.GetBytes(randomNumber);
            return randomNumber;
        }
    }
}