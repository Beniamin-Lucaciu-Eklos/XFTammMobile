using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Diagnostics reset", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public interface IDiagnosticsResetElectricCommandContentV1
    {
        /// <summary>
        /// (Ampere transformer) Primary element ratio transformer (KAPI)
        /// </summary>
        uint? PrimaryElementRatioTransformer { get; set; }

        /// <summary>
        /// (Ampere transformer) Secondary element ratio transformer (KASI)
        /// </summary>
        uint? SecondaryElementRatioTransformer { get; set; }
    }
}
