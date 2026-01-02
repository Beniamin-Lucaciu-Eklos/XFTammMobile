using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.GasContents
{
    /// <summary>
    /// Content about Work order request of type "Reprogramming device", with Gas service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderDeviceReprogrammingGasContentV1 : WorkOrderDeviceReprogrammingContentV1
    {
    }
}
