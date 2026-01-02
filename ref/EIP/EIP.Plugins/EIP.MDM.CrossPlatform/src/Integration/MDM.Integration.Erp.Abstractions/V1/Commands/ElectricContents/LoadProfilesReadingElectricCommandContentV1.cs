using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Load Profiles Reading", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoadProfilesReadingElectricCommandContentV1 : ILoadProfilesReadingElectricCommandContentV1
    {
        /// <summary>
        /// Search criteria
        /// </summary>
        public MdmLadProfilesReadingFilterMode? Criteria { get; set; }

        /// <summary>
        /// Research start date (in the case of Period Criteria) 
        /// </summary>
        public DateTime? FromPeriod { get; set; }

        /// <summary>
        /// Research end date (in the case of Period Criteria)  
        /// </summary>
        public DateTime? ToPeriod { get; set; }
    }
}
