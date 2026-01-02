namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public class OutboundCallingSlotsConfigurationV1 : IOutboundCallingSlotsConfigurationV1
    {
        /// <summary>
        /// Start time (hour 0-23)
        /// </summary>
        public uint? StartTime { get; set; }

        /// <summary>
        /// End time (hour 0-23)
        /// </summary>
        public uint? EndTime { get; set; }

        /// <summary>
        /// Duration of the window in which to attempt the call
        /// </summary>
        public uint? AttemptCallWindow { get; set; }

        /// <summary>
        /// Duration of the call attempt abort window
        /// </summary>
        public uint? InterruptWindow { get; set; }
    }
}
