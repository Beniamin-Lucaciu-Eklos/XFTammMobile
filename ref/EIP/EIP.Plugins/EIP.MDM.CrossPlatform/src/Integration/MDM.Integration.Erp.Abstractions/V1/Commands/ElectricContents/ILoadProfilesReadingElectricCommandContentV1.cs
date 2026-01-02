using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface ILoadProfilesReadingElectricCommandContentV1 : ICommandContent
    {
        /// <summary>
        /// Search criteria
        /// </summary>
        MdmLadProfilesReadingFilterMode? Criteria { get; set; }

        /// <summary>
        /// Research start date (in the case of Period Criteria) 
        /// </summary>
        DateTime? FromPeriod { get; set; }

        /// <summary>
        /// Research end date (in the case of Period Criteria)  
        /// </summary>
        DateTime? ToPeriod { get; set; }
    }
}
