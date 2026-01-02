using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public interface IAlarmInProgressStartInfo
    {
        /// <summary>
        /// ID (M_ALMP)
        /// </summary>
        string Id { get; set; }

        /// <summary>
        /// Reporting table alarm ID
        /// </summary>
        string ReportingAlarmId { get; set; }

        /// <summary>
        /// Start Date
        /// </summary>
        DateTime? StartDate { get; set; }
    }
}
