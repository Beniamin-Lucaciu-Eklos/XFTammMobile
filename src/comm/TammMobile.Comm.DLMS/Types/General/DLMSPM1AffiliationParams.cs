namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSPM1AffiliationParams
    {
        public byte MaxDurationMinutes { get; set; }
        public byte InterPacketDelay { get; set; }
        public ushort RFChannel { get; set; }

        public override string ToString()
        {
            return string.Format("MaxDuration:{0}, InterPacketDelay:{1}, RFChannel:{2}", this.MaxDurationMinutes, this.InterPacketDelay, this.RFChannel);
        }
    }
}
