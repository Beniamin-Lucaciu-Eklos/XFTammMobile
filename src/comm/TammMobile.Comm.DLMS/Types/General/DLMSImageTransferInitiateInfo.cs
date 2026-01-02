using System.IO;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSImageTransferInitiateInfo
    {
        private static readonly byte[] ImageIdentifierBERHeader = { 0x04, 29 };

        public DLMSImageTransferInitiateInfo()
            : this(null, null, 0, System.DateTime.MinValue)
        {
        }

        public DLMSImageTransferInitiateInfo(byte[] kdl, byte[] hashTag, uint imageLength, System.DateTime activationDate)
        {
            KDL = kdl;
            HashTag = hashTag;
            ImageLength = imageLength;
            ActivationDate = activationDate;
        }

        public DlmsData TypedValue
        {
            get
            {
                byte[] identifier = BuildIdentifier();
                return new DlmsStruct(new DlmsOctetString(identifier), new DlmsDoubleLongUnsigned(ImageLength));
            }
        }

        public byte[] KDL { get; set; }

        public byte[] HashTag { get; set; }

        public uint ImageLength { get; set; }

        public System.DateTime ActivationDate { get; set; }

        protected virtual byte[] BuildIdentifier()
        {
            byte[] identifier = new byte[2 + KDL.Length + HashTag.Length + 5];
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
            }

            return identifier;
        }
    }
}