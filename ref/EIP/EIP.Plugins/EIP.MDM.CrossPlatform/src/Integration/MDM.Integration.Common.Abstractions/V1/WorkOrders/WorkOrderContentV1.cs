using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Specialized info of a local or remote work order's creation request 
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderContentV1 : MdmStringRawContentV1
    {
    }
}
