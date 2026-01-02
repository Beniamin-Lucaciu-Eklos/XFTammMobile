using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents
{
    /// <summary>
    /// Request of massive local or remote work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyManagmentGasCommandContentV1
    {
        /// <summary>
        /// Type Command
        /// </summary>
        public MdmCommandActionKind? TypeCommand { get; set; }
        /// <summary>
        /// Reason
        /// </summary>
        public MdmCommandReasonKind? Reason { get; set; }
        /// <summary>
        /// Start Validity command
        /// </summary>
        public DateTime From { get; set; }
        /// <summary>
        /// End Validity command
        /// </summary>
        public DateTime To { get; set; }
        /// <summary>
        /// Password
        /// </summary>
        public String Password { get; set; }
        /// <summary>
        /// Close Billing Period
        /// </summary>
        public bool CloseBillingPeriod { get; set; }
    }
}
