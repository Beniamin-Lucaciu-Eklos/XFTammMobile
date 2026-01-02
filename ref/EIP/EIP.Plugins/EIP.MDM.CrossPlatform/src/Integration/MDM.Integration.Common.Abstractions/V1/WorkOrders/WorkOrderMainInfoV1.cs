using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Main info of Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderMainInfoV1 : IWorkOrderMainInfoV1
    {
        /// <summary>
        /// Work order identifier
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Request Id, chosen by caller, should be unique
        /// </summary>
        [TrnMap(MdmProperty.RequestId)]
        public string RequestId { get; set; }

        /// <summary>
        /// Reference to external Work order
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(RequestId), RequestId).Add(nameof(ExternalId), ExternalId);
        }
    }
}