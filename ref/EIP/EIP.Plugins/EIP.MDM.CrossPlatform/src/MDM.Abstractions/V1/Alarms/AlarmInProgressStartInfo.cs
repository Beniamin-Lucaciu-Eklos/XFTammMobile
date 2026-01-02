using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class AlarmInProgressStartInfo : AlarmInProgressReferenceV1, IAlarmInProgressStartInfo
    {
        /// <summary>
        /// Start Date
        /// </summary>
        public DateTime? StartDate { get; set; }
    }
}
