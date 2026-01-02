using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    /// <summary>
    /// Content about command request of type "Remove Device To Supply Point Link from hes" (for all services)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RemoveDeviceToSupplyPointLinkFromHesCommandContentV1 : IRemoveDeviceToSupplyPointLinkFromHesCommandContentV1
    {
        public DateTime? RemovalDate { get; set; }
    }
}
