using System;
using Tsm;
using Tsm.Iec;

namespace TammMobile.Comm.IEC21.Types
{
    public class ElsterEncryptedAuthentication : IecAuthentication
    {
        private readonly string secret;

        public ElsterEncryptedAuthentication(char passwordCommandTypeIdentifier, string secret)
        {
            PasswordCommandTypeIdentifier = passwordCommandTypeIdentifier;
            this.secret = secret ?? throw new ArgumentNullException(nameof(secret));
        }

        public char PasswordCommandTypeIdentifier { get; private set; }

        /// <summary>
        /// Any challenge (even an empty one) is valid in plain auth
        /// </summary>
        /// <param name="chan">Channel (unused)</param>
        /// <param name="challenge">Challenge (unused)</param>
        /// <returns></returns>
        public bool IsChallengeValid(IecChannel chan, string challenge)
        {
            return true;
        }

        /// <summary>
        /// Generate authentication data
        /// </summary>
        /// <param name="chan">Channel (unused)</param>
        /// <param name="challenge">Challenge (unused)</param>
        /// <returns></returns>
        public string GenerateAuthData(IecChannel chan, string challenge)
        {
            try
            {
                if (challenge[0] == '(')
                    challenge = challenge.Substring(1, challenge.Length - 1);
                if (challenge[challenge.Length - 1] == ')')
                    challenge = challenge.Substring(0, challenge.Length - 1);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }

            char[] d = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
            char[] b = new char[8];
            for (int i = 0; i < 16; i += 2)
            {
                int f = top(challenge[i]);
                int s = top(challenge[i + 1]);
                b[i / 2] = (char)(f * 16 + s);
            }
            char[] v = new char[16];
            char[] r = new char[16];
            for (int i = 0; i < 8; i++)
            {
                v[i] = (char)(b[i] ^ secret[i]);
            }
            for (int i = 0; i < 8; i++)
            {
                int u = v[i] + v[i + 7];
                u %= 256;
                v[i + 8] = (char)u;

                r[i * 2] = d[u / 16];
                r[i * 2 + 1] = d[u % 16];
            }
            string ret = new string(r);
            return "(" + ret + ")";
        }

        private int top(char c)
        {
            char[] d = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
            string s = c.ToString();
            char x = s.ToUpper()[0];
            int r = 0;
            for (int i = 0; i < 16; i++)
            {
                if (x == d[i])
                {
                    r = i;
                    break;
                }
            }
            return r;
        }
    }
}
