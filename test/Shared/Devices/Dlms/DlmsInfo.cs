namespace TammMobile.Tests.Core.Devices.Dlms
{
    public class DlmsInfo
    {
        public string Ldn { get; set; }

        public string Pdr { get; set; }

        public uint ImFrameCounter { get; set; }

        public uint MgFrameCounter { get; set; }

        public override string ToString()
        {
            return $"Ldn:{Ldn} - IM FrameCounter-,{ImFrameCounter} - MG FrameCounter-,{MgFrameCounter}";
        }
    }
}
