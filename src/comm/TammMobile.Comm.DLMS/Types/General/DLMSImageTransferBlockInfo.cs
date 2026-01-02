namespace TammMobile.Comm.Dlms.Types.General
{
    public struct DLMSImageTransferBlockInfo
    {
        public DLMSImageTransferBlockInfo(uint blockNumber, byte[] block)
        {
            this.BlockNumber = blockNumber;
            this.Block = block;
        }

        public Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(BlockNumber), new Tsm.Dlms.Type.DlmsOctetString(Block));
            }
        }

        public uint BlockNumber { get; set; }

        public byte[] Block { get; set; }
    }
}