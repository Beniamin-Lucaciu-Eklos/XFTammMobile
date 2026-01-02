using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    /// <summary>
    /// Content about command request of type "Add Device To SupplyPoint Link to hes" (for all services)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AddDeviceToSupplyPointLinkToHesCommandContentV1 : IDeviceToSupplyPointLinkInfoCommandContentV1
    {
        public DateTime? InstallationDate { get; set; }

        public DateTime? RemovalDate { get; set; }
    }
}
