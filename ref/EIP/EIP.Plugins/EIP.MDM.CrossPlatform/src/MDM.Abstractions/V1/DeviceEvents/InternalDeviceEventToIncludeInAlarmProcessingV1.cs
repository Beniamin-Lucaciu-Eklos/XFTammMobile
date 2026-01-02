using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceEventToIncludeInAlarmProcessingV1
    {
        /// <summary>
        /// Id from the M_IEVEP
        /// </summary>
        public string Id { get; set; }

        public string CompanyId { get; set; }

        public MdmDeviceEvent Event { get; set; }

        public MdmServiceKind Service { get; set; }
    }
}
