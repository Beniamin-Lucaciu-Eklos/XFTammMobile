using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Reprogramming load profile", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoadProfileReprogrammingElectricCommandContentV1 : ICommandContent
    {
        /// <summary>
        /// LPO execution start date
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// LPO execution end date
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// List of type of measurement sampled
        /// </summary>
        public List<MdmQuarterHourLoadProfileMeasureType> Measures { get; set; }
    }
}
