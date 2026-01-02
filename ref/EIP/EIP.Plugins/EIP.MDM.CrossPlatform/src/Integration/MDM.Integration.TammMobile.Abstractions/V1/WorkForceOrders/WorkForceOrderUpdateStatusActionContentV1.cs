using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    ///specialized update content
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOrderUpdateStatusActionContentV1
    {
        /// <summary>
        /// Id
        /// </summary>
        public MdmWorkForceOrderRequestedStatus? Status { get; set; }

        /// <summary>
        /// Download date
        /// </summary>
        public DateTime? DownloadDate { get; set; }

        /// <summary>
        /// Download date
        /// </summary>
        public string Note { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Status), Status)
                .Add(nameof(DownloadDate), DownloadDate)
                .Add(nameof(Note), Note);
        }
    }
}