using Terranova.CrossPlatform.Core.Abstractions;
namespace Terranova.Tamm.Abstractions
{
    public static class NormalizeDeviceRawInfoExtensions
    {
        public const string NotSetDeviceInfo = "###";

        public static IDeviceRawInfo NormalizeDeviceRawInfo(this IDeviceRawInfo item)
        {
            if(item is not null)
            {
                item.RemoteReadingId = item.RemoteReadingId.IfNullOrWhiteSpace(() => NotSetDeviceInfo);
                item.DeviceSerialNumber = item.DeviceSerialNumber.IfNullOrWhiteSpace(() => NotSetDeviceInfo);
            }

            return item;
        }
    }
}
