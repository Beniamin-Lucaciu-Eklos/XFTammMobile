using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about Work order request of type "Data reading"
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class WorkOrderDataReadingContentV1
    {
        /// <summary>
        /// Types of readings to be performed , <see cref="MdmDataReadingCode"/> for managed values
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Search criteria
        /// </summary>
        public MdmDataReadingFilterMode? Criteria { get; set; }

        /// <summary>
        /// Research start date (in the case of First or Last Criteria) 
        /// </summary>
        public DateTime? FromPeriod { get; set; }

        /// <summary>
        /// Research end date (in the case of First or Last Criteria)  
        /// </summary>
        public DateTime? ToPeriod { get; set; }

        /// <summary>
        /// Research exact date (in the case of Equal Criteria)  
        /// </summary>
        public DateTime? Day { get; set; }

        /// <summary>
        /// Research exact billing period (in the case of Billing Criteria)  
        /// </summary>
        public MdmDataReadingBillingPeriod? BillingPeriod { get; set; }

        /// <summary>
        /// Execution strategy code, see <see cref="MdmWorkOrderExecutionStrategyCode"/> 
        /// </summary>
        public string ExecutionStrategyCode { get; set; }
    }
}
