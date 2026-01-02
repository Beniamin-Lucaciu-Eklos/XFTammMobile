using System.Security.Cryptography;

namespace TammMobile.Common.Extensions
{
    public static class SecurityExtensions
    {
        public static byte[] ComputeMD5Hash(this byte[] source)
        {
            byte[] hash;
            using (HashAlgorithm md5 = HashAlgorithm.Create("MD5"))
            {
                md5.TransformFinalBlock(source, 0, source.Length);
                hash = md5.Hash;
            }

            return hash;
        }
    }
}
