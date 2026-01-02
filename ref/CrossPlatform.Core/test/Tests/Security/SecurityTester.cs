using System.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Security
{
    public class SecurityTester
    {
        [Fact]
        public void TestHashPassword()
        {
            const string passwordToHash = "SamplePassword";

            string hashedPassword = passwordToHash.HashPassword();

            Assert.True(hashedPassword.CheckHashedPassword(passwordToHash));
        }

        [Fact(Skip = "Debug only")]
        public void TestHashPasswordDuration()
        {
            const string passwordToHash = "SamplePassword";

            HashPassword(passwordToHash, 100);

            HashPassword(passwordToHash, 50000);

            HashPassword(passwordToHash, 500000);
        }

        private void HashPassword(string password, int iterations)
        {
            var sw = new Stopwatch();

            sw.Start();
            var hashedPassword = password.HashPassword();
            sw.Stop();

            Debug.WriteLine("Password to hash : " + password);
            Debug.WriteLine("PBKDF2 Hashed Password : " + hashedPassword);
            Debug.WriteLine("Iterations : " + iterations);
            Debug.WriteLine("Elapsed Time : " + sw.ElapsedMilliseconds + "ms");
            Debug.WriteLine(null);
        }
    }
}