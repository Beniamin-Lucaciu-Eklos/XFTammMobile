using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public abstract class CommandActionRequestBaseV1 : ITrnDto
    {
        /// <summary>
        /// Status required for the command
        /// </summary>
        public MdmCommandRequestedStatus? Status { get; set; }

        /// <summary>
        /// Timestamp of command delivery
        /// </summary>
        public DateTime? DeliveredDate { get; set; }

        /// <summary>
        /// Timestamp of command execution
        /// </summary>
        public DateTime? ExecutionDate { get; set; }

        /// <summary>
        /// Failure info for failed command
        /// </summary>
        public FailureInfoV1 FailureInfo { get; set; }
    }
}
