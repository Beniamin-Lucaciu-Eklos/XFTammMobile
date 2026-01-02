using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    ///specialized finalize content
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class WorkForceOrderFinalizeActionContentV1
    {
        /// <summary>
        /// Work order result
        /// </summary>
        public byte[] WorkForceResult { get; set; }

        public string Note { get; set; }
    }
}