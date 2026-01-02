using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// A Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderReducedV1 : WorkOrderMainInfoV1
    {
        /// <summary>
        /// Work force order
        /// </summary>
        [TrnMap(MdmProperty.WorkForceData)]
        public byte[] WorkForceData { get; set; }

        /// <summary>
        /// Reports when an Work force order has security keys
        /// </summary>
        [TrnMap(MdmProperty.WorkForceDataHasKeys)]
        public bool? WorkForceDataHasKeys { get; set; }
    }
}