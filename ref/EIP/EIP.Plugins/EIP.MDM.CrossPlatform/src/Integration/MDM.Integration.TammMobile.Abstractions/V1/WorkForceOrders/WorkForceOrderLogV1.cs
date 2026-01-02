using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// A Work force order log
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class WorkForceOrderLogV1
    {
        /// <summary>
        /// description Log
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Result)]
        public bool Result { get; set; }

        /// <summary>
        /// additional informazion if failure
        /// </summary>
        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }

        /// <summary>
        /// Phase kind
        /// </summary>
        [TrnMap(MdmProperty.PhaseKind)]
        public TrnEnum<MdmWorkForceOrderPhaseKind> PhaseKind { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Description), Description)
                .Add(nameof(Timestamp), Timestamp)
                .Add(nameof(FailureInfo), FailureInfo);
        }
    }
}