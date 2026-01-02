using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDevice;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about Work order request of type "End device configuration", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderEndDeviceConfigurationElectricContentV1
    {
        /// <summary>
        /// Code: <see cref="MdmEndDeviceConfigurationCode"/>
        /// </summary>
        public string Code { get; set; }
                
        /// <summary>
        /// Profile Code: <see cref="MdmEndDeviceConfigurationProfileCode"/>
        /// </summary>
        public string ProfileCode { get; set; }

        public List<EndDeviceConfigurationV1> Configurations { get; set; }
    }
}
