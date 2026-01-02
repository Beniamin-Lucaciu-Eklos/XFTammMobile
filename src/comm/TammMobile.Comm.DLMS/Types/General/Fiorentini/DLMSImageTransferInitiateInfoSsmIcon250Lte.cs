using System.IO;
using TammMobile.Comm.Dlms.Types.General;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General.Fiorentini
{
    public class DLMSImageTransferInitiateInfoSsmIcon250Lte : DLMSImageTransferInitiateInfo
    {
        private static readonly byte[] ImageIdentifierBERHeader = { 0x04, 29 };

        public DLMSImageTransferInitiateInfoSsmIcon250Lte()
            : this(null, null, 0, System.DateTime.MinValue)
        {
        }

        public DLMSImageTransferInitiateInfoSsmIcon250Lte(byte[] kdl, byte[] hashTag, uint imageLength, System.DateTime activationDate)
            : base(kdl, hashTag, imageLength, activationDate)
        {

        }

        protected override byte[] BuildIdentifier()
        {
            byte[] identifier = new byte[2 + KDL.Length + HashTag.Length + 12];
            byte[] ssmLastBytes = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            DlmsDate ad = new DlmsDate((ushort)ActivationDate.Year,
                                       (DlmsDateTimeConstants.Month)ActivationDate.Month,
                                       (byte)ActivationDate.Day,
                                       DlmsDateTimeConstants.DayOfWeek.NotSpecified);

            using (MemoryStream ms = new MemoryStream(identifier))
            {
                ms.Write(ImageIdentifierBERHeader, 0, ImageIdentifierBERHeader.Length);
                ms.Write(KDL, 0, KDL.Length);
                ms.Write(HashTag, 0, HashTag.Length);
                ms.Write(ad.ToDlmsByteArray(), 0, 5);
                ms.Write(ssmLastBytes, 0, 7);
            }

            return identifier;
        }
    }
}
