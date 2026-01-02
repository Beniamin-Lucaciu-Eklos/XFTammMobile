using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSRFDeviceAddress
    {
        private byte[] Content { get; set; }

        public DLMSRFDeviceAddress(ushort disco)
        {
            Initialize(disco);
        }

        public DLMSRFDeviceAddress(byte[] content)
        {
            Initialize(content);
        }

        private void Initialize(ushort disco)
        {
            byte[] bytesDisco = BitConverter.GetBytes(disco);
            if (!BitConverter.IsLittleEndian)
                Array.Reverse(bytesDisco);

            Content = new byte[6];
            Buffer.BlockCopy(bytesDisco, 0, Content, 0, 2);
            UtilityCode = disco;
            InstallerDiscretionalData = new byte[4];
            Buffer.BlockCopy(Content, 2, InstallerDiscretionalData, 0, 4);
        }

        private void Initialize(byte[] content)
        {
            Content = content;
            byte[] bytesDisco = new byte[2];
            InstallerDiscretionalData = new byte[4];

            if (Content.Length > 0)
            {
                Buffer.BlockCopy(Content, 0, bytesDisco, 0, 2);
                UtilityCode = BitConverter.ToUInt16(bytesDisco, 0);
                Buffer.BlockCopy(Content, 2, InstallerDiscretionalData, 0, 4);
            }
        }

        public ushort UtilityCode { get; private set; }

        public byte[] InstallerDiscretionalData { get; private set; }

        public static implicit operator byte[](DLMSRFDeviceAddress deviceAddress)
        {
            return deviceAddress.Content;
        }

        public override string ToString()
        {
            return string.Format("Utility code:{0}, Installer Discretional Data:{1}", UtilityCode, InstallerDiscretionalData.ValueToString());
        }
    }
}
