namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class AlarmInProgressReferenceV1
    {
        /// <summary>
        /// ID (M_ALMP)
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Reporting table alarm ID
        /// </summary>
        public string ReportingAlarmId { get; set; }
    }
}
