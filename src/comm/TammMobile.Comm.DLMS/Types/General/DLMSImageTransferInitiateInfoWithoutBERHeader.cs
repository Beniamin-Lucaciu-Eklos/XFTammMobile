using System.IO;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSImageTransferInitiateInfoWithoutBERHeader : DLMSImageTransferInitiateInfo
    {
        public DLMSImageTransferInitiateInfoWithoutBERHeader()
            : this(null, null, 0, System.DateTime.MinValue)
        {
        }

        public DLMSImageTransferInitiateInfoWithoutBERHeader(byte[] kdl, byte[] hashTag, uint imageLength, System.DateTime activationDate)
            : base(kdl, hashTag, imageLength, activationDate)
        {

        }

        protected override byte[] BuildIdentifier()
        {
            byte[] identifier = new byte[KDL.Length + HashTag.Length + 5];
            using (MemoryStream ms = new MemoryStream(identifier))
            {
                ms.Write(KDL, 0, KDL.Length);
                ms.Write(HashTag, 0, HashTag.Length);
                ms.Write(new Tsm.Dlms.Type.DlmsDate(ActivationDate).ToDlmsByteArray(), 0, 5);
            }

            return identifier;
        }
    }
}