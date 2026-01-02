using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    /// <summary>
    /// Content about command request of type "Remove Supply Point from hes" (for all services)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RemoveSupplyPointFromHesCommandContentV1 : IRemoveSupplyPointFromHesCommandContentV1
    {
    }
}
