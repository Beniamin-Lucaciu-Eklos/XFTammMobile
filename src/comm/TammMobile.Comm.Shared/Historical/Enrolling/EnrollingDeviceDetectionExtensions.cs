using System.Collections.Generic;
using TammMobile.Core.Devices.Values.Historical.Enrolling;

namespace TammMobile.Comm.Shared.Historical.Enrolling
{
    public static class EnrollingDeviceDetectionExtensions
    {
        public static List<DeviceDetection> MapToDeviceDetected<TCapture>(this IEnumerable<TCapture> captureObjects)
        where TCapture : EnrollingCaptureObject
        {
            var devices = new List<DeviceDetection>();

            if (captureObjects is not null)
            {
                foreach (var captureObject in captureObjects)
                {
                    var deviceDetected = new DeviceDetection
                    {
                        PeerLdn = captureObject.PeerLdn,
                        Timestamp = captureObject.LocalDateTime
                    };

                    devices.Add(deviceDetected);
                }
            }

            return devices;
        }
    }
}
