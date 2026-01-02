using SACObjects.Abstractions;
using System;

namespace SACObjects.Communications.Protocols
{
    public class CustomPasswordSnamPacket
    {
        private readonly byte[] passwordBa;
        public CustomPasswordSnamPacket(string pwd)
        {
            passwordBa = StringByteHelper.StringToByteArray(pwd);
        }

        public CustomPasswordSnamPacket(byte[] byteArray)
        {
            passwordBa = new byte[byteArray.Length];
            Array.Copy(byteArray, passwordBa, byteArray.Length);
        }

        public string Password
        {
            get { return StringByteHelper.ByteArrayToString(passwordBa); }
        }

        public byte[] StructToByteArray()
        {
            return passwordBa;
        }
    }
}
