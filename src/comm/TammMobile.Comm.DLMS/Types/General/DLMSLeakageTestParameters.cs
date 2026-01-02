namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSLeakageTestParameters
    {
        public ushort TestDuration { get; set; }
        public ushort GasFlow { get; set; }

        public override string ToString()
        {
            return string.Format("TestDuration:{0}, GasFlow:{1}", this.TestDuration, this.GasFlow);
        }
    }
}
