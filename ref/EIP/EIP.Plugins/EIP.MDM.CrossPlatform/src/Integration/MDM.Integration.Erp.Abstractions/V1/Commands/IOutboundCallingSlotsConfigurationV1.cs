namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public interface IOutboundCallingSlotsConfigurationV1
    {
        /// <summary>
        /// Start time (hour 0-23)
        /// </summary>
        uint? StartTime { get; set; }

        /// <summary>
        /// End time (hour 0-23)
        /// </summary>
        uint? EndTime { get; set; }

        /// <summary>
        /// Duration of the window in which to attempt the call
        /// </summary>
        uint? AttemptCallWindow { get; set; }

        /// <summary>
        /// Duration of the call attempt abort window
        /// </summary>
        uint? InterruptWindow { get; set; }
    }
}
