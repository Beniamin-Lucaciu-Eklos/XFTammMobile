using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceClassAndCategory
    {
        public string DeviceId { get; set; }

        /// <summary>
        /// External meter size class (SinglePhase, ThreePhase, ThreePhaseSemiDirect, Gme, etc.)
        /// </summary>
        public AlarmSizeClassKind AlarmSizeClass { get; set; }

        /// <summary>
        /// Physical delivery point category
        /// </summary>
        public MdmPhysicalDeliveryPointsCategory? PhysicalDeliveryPointsCategory { get; set; }
    }
}
