using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class AlarmInProgressV1 : AlarmInProgressReferenceV1, IAlarmInProgressStartInfo
    {
        /// <summary>
        /// Source
        /// </summary>
        public MdmAlarmSource AlarmSource { get; set; }

        /// <summary>
        /// Alarm Category
        /// </summary>
        public MdmAlarmCategory AlarmCategory { get; set; }

        /// <summary>
        /// Alarm Type
        /// </summary>
        public MdmAlarmType AlarmType { get; set; }

        /// <summary>
        /// Alarm Value
        /// </summary>
        public int AlarmValue { get; set; }


        /// <summary>
        /// Alarm Severity
        /// </summary>
        public MdmAlarmSeverity AlarmSeverity { get; set; }

        /// <summary>
        /// Start Date
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Manual resolution, when applicable
        /// </summary>
        public DateTime? ManualResolutionDate { get; set; }

        /// <summary>
        /// Alarm counter, with increment depending on specific alarm
        /// </summary>
        public int AlarmCounter { get; set; }

        /// <summary>
        /// Reference date of the AlarmCounter
        /// </summary>
        public DateTime? CounterDate { get; set; }

        /// <summary>
        /// Counter to autosolve the alarm, with increment depending on specific alarm
        /// </summary>
        public int AutoresolveCounter { get; set; }

        /// <summary>
        /// Configuration in use
        /// </summary>
        public string Configuration { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// Update date (format yyyyMMddHHmmss)
        /// </summary>
        public DateTime? UpdateDate { get; set; }
    }
}
