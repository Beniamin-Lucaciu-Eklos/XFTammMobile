using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Load Profile: sample
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class WorkOrderLoadProfileSampleV1
    {
        /// <summary>
        /// Timestamp
        /// </summary>
        public DateTime? Timestamp { get; set; }
        /// <summary>
        /// Value
        /// </summary>
        public double? Value { get; set; }
        /// <summary>
        /// Validity
        /// </summary>
        public MdmLoadProfileSampleValidityKind? Validity { get; set; }
    }
}
