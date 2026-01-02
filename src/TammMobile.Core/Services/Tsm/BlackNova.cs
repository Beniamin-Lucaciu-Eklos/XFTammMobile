#if DEBUG_TEST_FEATURES
using System;

namespace TammMobile.Core.Services.Tsm
{
    public static class BlackNova
    {
        private sealed class TsmRand
        {
            private uint z1;
            private uint z2;
            private uint z3;
            private uint z4;

            public uint Seed { set { z1 = z2 = z3 = z4 = value; } }

            public uint GetNext()
            {
                uint r;

                r = ((z1 << 6) ^ z1) >> 13;
                z1 = ((z1 & 0xFFFFFFFE) << 18) ^ r;
                r = ((z2 << 2) ^ z2) >> 27;
                z2 = ((z2 & 0xFFFFFFF8) << 2) ^ r;
                r = ((z3 << 13) ^ z3) >> 21;
                z3 = ((z3 & 0xFFFFFFF0) << 7) ^ r;
                r = ((z4 << 3) ^ z4) >> 12;
                z4 = ((z4 & 0xFFFFFF80) << 13) ^ r;

                return (z1 ^ z2 ^ z3 ^ z4);
            }

            public TsmRand()
            {
                z1 = 0xAAAABBBB;
                z2 = 0xBBBBAAAA;
                z3 = 0xCCCCDDDD;
                z4 = 0xDDDDCCCC;
            }

            public TsmRand(uint seed)
            { z1 = z2 = z3 = z4 = seed; }
        }

        static uint Sdbm(byte[] buf)
        {
            uint hash = 0;

            foreach (byte b in buf)
                /* hash * 65599 + b */
                hash = (hash << 6) + (hash << 16) - hash + b;

            return hash;
        }

        public static byte[] SecretKey(
            Version libraryVersion,
            global::Tsm.Tsm.ActivationMode activationMode
        )
        {
            TsmRand r = new TsmRand(
                (((uint)libraryVersion.Major) << 28) |
                (((uint)libraryVersion.Minor) << 20) |
                (((uint)libraryVersion.Build) << 4) |
                (uint)activationMode
            );

            byte[] buf = new byte[16];

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    uint val = r.GetNext();

                    buf[4 * j + 0] ^= (byte)(val >> 0);
                    buf[4 * j + 1] ^= (byte)(val >> 8);
                    buf[4 * j + 2] ^= (byte)(val >> 16);
                    buf[4 * j + 3] ^= (byte)(val >> 24);
                }

                r.Seed = Sdbm(buf);
            }

            return buf;
        }
    }
}
#endif