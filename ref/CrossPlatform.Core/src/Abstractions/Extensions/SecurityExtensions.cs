using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static partial class SecurityExtensions
{
    /// <summary>
    /// Computes an hash string from the input values
    /// </summary>
    /// <typeparam name="T">Type of values concatenated and hashed</typeparam>
    /// <param name="values">Values to concatenate and hash</param>
    /// <returns>Returns the hashed string of ordered values concatenation</returns>
    public static string HashSHA256<T>(this IEnumerable<T> values)
    {
        if (values is null || values.Count() == 0)
            return null;

        using (var sha256 = SHA256.Create())
        {
            string concat = string.Join(TrnSeparators.ValuesSeparator, values.OrderBy(v => v).Select(v => v.ToString()));
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(concat));
            return Convert.ToBase64String(bytes);
        }
    }

    public static string ToMD5(this string value, Encoding encoding)
    {
        using (MD5 md5 = MD5.Create())
        {
            StringBuilder sb = new StringBuilder();

            byte[] byValue = encoding.GetBytes(value);
            byte[] hash = md5.ComputeHash(byValue);

            for (int i = 0; (i <= (hash.Length - 1)); i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }

            return sb.ToString();
        }
    }
}
