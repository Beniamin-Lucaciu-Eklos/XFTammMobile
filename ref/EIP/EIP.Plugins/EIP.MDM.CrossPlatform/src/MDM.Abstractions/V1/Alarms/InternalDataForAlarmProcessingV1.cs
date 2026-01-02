using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class InternalDataForAlarmProcessingV1 : InternalDataForAlarmProcessingBaseInfoV1
    {
        /// <summary>
        ///  UTE Id
        /// </summary>
        public string UteId { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind Service { get; set; }

        /// <summary>
        /// Alarm Type
        /// </summary>
        public MdmAlarmType AlarmType { get; set; }

        /// <summary>
        /// Further info
        /// </summary>
        public string FurtherInfo { get; set; }

        /// <summary>
        /// Start Date (yyyyMMddHHmm): the record can be processed starting from this date
        /// </summary>
        public DateTime StartDate { get; set; }
    }
}
