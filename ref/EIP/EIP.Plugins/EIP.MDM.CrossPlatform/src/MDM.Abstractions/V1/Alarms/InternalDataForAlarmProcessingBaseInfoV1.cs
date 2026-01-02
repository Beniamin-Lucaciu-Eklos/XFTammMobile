using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class InternalDataForAlarmProcessingBaseInfoV1
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string CompanyId { get; set; }

        /// <summary>
        /// Warehouse device ID
        /// </summary>
        public string WarehouseDeviceId { get; set; }

        /// <summary>
        /// Event ID
        /// </summary>
        public int AlarmValue { get; set; }

        /// <summary>
        /// Timestamp (yyyyMMddHHmmss)
        /// </summary>
        public DateTime Timestamp { get; set; }
    }
}
