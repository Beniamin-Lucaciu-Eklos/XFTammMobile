using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class BatteryInfo
    {
        public BatteryInfo()
            : this(null, null, false, BatteryTypes.Single, false)
        {
        }

        public BatteryInfo(bool authorization)
            : this(null, null, authorization, BatteryTypes.Single, false)
        {
        }

        public BatteryInfo(bool authorization, BatteryTypes batteryType)
            : this(null, null, authorization, batteryType, false)
        {
        }

        public BatteryInfo(EstimatedSeconds remainingUseTime)
            : this(remainingUseTime, null, false, BatteryTypes.Single, false)
        {
        }

        public BatteryInfo(int? initialCapacity, bool authorization)
            : this(null, initialCapacity, authorization, BatteryTypes.Single, false)
        {
        }

        public BatteryInfo(EstimatedSeconds remainingUseTime, int? initialCapacity, bool authorization, BatteryTypes batteryType)
            : this(remainingUseTime, initialCapacity, authorization, batteryType, false)
        {
        }

        public BatteryInfo(EstimatedSeconds remainingUseTime, int? initialCapacity, bool authorization, BatteryTypes batteryType, bool isToBeInitialized)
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

        public BatteryTypes BatteryType { get; private set; }

        public bool IsToBeInitialized { get; private set; }
    }
}