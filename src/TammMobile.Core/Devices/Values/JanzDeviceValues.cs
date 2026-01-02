using System;

namespace TammMobile.Core.Devices
{
    public class JanzDeviceValues : IJanzDeviceValues
    {
        public JanzDeviceValues(IDeviceValues parent)
        {
            Initialize(parent);
        }

        private void Initialize(IDeviceValues parent)
        {
            RawGRPSParameters = parent.AddDeviceValue<object>(nameof(RawGRPSParameters));
        }

        public IDeviceValue<object> RawGRPSParameters { get; protected set; }
    }
}