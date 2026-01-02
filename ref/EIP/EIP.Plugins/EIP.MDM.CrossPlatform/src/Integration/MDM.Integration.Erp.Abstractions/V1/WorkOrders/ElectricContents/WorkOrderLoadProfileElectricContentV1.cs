using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Load Profile infos correlated to Work order
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class WorkOrderLoadProfileElectricContentV1 : WorkOrderLoadProfileContentBaseV1
    {
        /// <summary>
        /// Reference Day
        /// </summary>
        public MdmElectricLoadProfileType? Type { get; set; }

        /// <summary>
        /// Sample frequency: usually set to 15 for Electricity
        /// </summary>
        public int? SampleFrequency { get; set; }

        /// <summary>
        /// Samples: Timestamp value will map the hour.
        /// Can receive full or partial Load Profiles 
        /// </summary>
        public List<WorkOrderLoadProfileSampleV1> Samples { get; set; }

        /// <summary>
        /// Token validity
        /// </summary>
        public uint? NumberOfTokenValidityDays { get; set; }
    }
}
