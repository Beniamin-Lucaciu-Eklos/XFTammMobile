namespace Terranova.Tamm.Abstractions.V1.DeviceEvents;

public static class DeviceEventInfoV1Extensions
{
    public static int? GetEgId(this DeviceEventInfoV1 deviceEventInfo)
    {
        return (int?)deviceEventInfo?.Value;
    }
}
