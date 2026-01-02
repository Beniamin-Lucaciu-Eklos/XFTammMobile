using TammMobile.Core.Devices;

namespace TammMobile.Common.Devices
{
    public class MiniDLDigitalOutputSettings: IMiniDLDigitalOutputSettings
    {
        public MiniDLDigitalOutputSettings(IDeviceData parent)
        {
            Mode = new DeviceValue<MiniDLDigitalOutputMode>("MiniDLDigitalOutputMode");
            Prescaler = new DeviceValue<MiniDLDigitalOutputPrescaler>("MiniDLDigitalOutputPrescaler");
            VolumeIdentifier = new DeviceValue<MiniDLDigitalOutputVolumeIdentifier>("MiniDLDigitalOutputVolumeIdentifier");
            CommandState = new DeviceValue<MiniDLDigitalOutputCommandState>("MiniDLDigitalOutputCommandSate");
            CommandLength = new DeviceValue<ushort>("MiniDLDigitalOutputCommandLength");
            CommandPeriod = new DeviceValue<ushort>("MiniDLDigitalOutputCommandPeriod");
            DiagnosticsFlags = new DeviceValue<CurrentDiagnosticsFlags>("MiniDLDigitalOutputCurrentDiagnosticsFlags");
            DiagnosticsFlags.SetValue(new CurrentDiagnosticsFlags());
        }

        public IDeviceValue<MiniDLDigitalOutputMode> Mode { get; protected set; }
        public IDeviceValue<MiniDLDigitalOutputPrescaler> Prescaler { get; protected set; }
        public IDeviceValue<MiniDLDigitalOutputVolumeIdentifier> VolumeIdentifier { get; protected set; }
        public IDeviceValue<MiniDLDigitalOutputCommandState> CommandState { get; protected set; }
        public IDeviceValue<ushort> CommandLength { get; protected set; }
        public IDeviceValue<ushort> CommandPeriod { get; protected set; }
        public IDeviceValue<CurrentDiagnosticsFlags> DiagnosticsFlags { get; protected set; }
    }
}