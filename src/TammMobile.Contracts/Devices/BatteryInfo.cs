using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public class BatteryInfo
    {
        public BatteryInfo()
            : this(null, null, false, BatteryType.Single, false)
        {
        }

        public BatteryInfo(bool authorization)
            : this(null, null, authorization, BatteryType.Single, false)
        {
        }

        public BatteryInfo(bool authorization, BatteryType batteryType)
            : this(null, null, authorization, batteryType, false)
        {
        }

        public BatteryInfo(EstimatedSeconds remainingUseTime)
            : this(remainingUseTime, null, false, BatteryType.Single, false)
        {
        }

        public BatteryInfo(int? initialCapacity, bool authorization)
            : this(null, initialCapacity, authorization, BatteryType.Single, false)
        {
        }

        public BatteryInfo(EstimatedSeconds remainingUseTime, int? initialCapacity, bool authorization, BatteryType batteryType)
            : this(remainingUseTime, initialCapacity, authorization, batteryType, false)
        {
        }

        public BatteryInfo(EstimatedSeconds remainingUseTime, int? initialCapacity, bool authorization, BatteryType batteryType, bool isToBeInitialized)
        {
            RemainingUseTime = remainingUseTime;
            InitialCapacity = initialCapacity != null ? initialCapacity : null;
            Authorization = authorization;
            BatteryType = batteryType;
            IsToBeInitialized = isToBeInitialized;
        }

        public int? InitialCapacity { get; set; }

        public bool Authorization { get; private set; }

        public EstimatedSeconds RemainingUseTime { get; private set; }

        public BatteryType BatteryType { get; private set; }

        public bool IsToBeInitialized { get; private set; }
    }
}