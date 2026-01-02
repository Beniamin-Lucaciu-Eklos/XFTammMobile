namespace TammMobile.Core.Devices.Comm
{
    public class DLMSManualCommunicationParameters
    {
        private byte? _pushSetupIndex;
        private ushort? _delay;

        public byte? pushSetupIndex
        {
            get { return _pushSetupIndex; }
            set { _pushSetupIndex = value; }
        }

        public ushort? delay
        {
            get { return _delay; }
            set { _delay = value; }
        }
    }
}
