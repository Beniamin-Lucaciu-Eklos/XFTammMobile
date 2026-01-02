namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class AlarmInProgressWithDeviceDataId : AlarmInProgressV1
    {
        public long DeviceDataId { get; set; }
    }
}
