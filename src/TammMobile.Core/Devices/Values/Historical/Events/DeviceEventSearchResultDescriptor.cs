namespace TammMobile.Core.Devices
{
    /// <summary>
    /// Normalized Trace Data to be stored on Csv and on database
    /// </summary>
    public class DeviceEventSearchResultDescriptor : DeviceSearchResultDescriptor
    {
        public DeviceEvent Event { get; set; }
    }
}
