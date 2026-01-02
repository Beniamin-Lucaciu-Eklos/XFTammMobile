using System;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Core
{
    public static class DataExtensions
    {
        public static string EncryptPasswordForDatabase(this string password)
        {
            var encrypted = password.ToMD5(Encoding.GetEncoding("ISO-8859-1"));
            return encrypted;
        }
    }
}
