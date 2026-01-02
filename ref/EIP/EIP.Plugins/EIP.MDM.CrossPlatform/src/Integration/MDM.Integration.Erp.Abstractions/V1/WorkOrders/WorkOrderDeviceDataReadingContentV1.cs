using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public abstract class WorkOrderDeviceDataReadingContentV1
    {
        /// <summary>
        /// Types of readings to be performed , <see cref="MdmDataReadingCode"/> for managed values
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Type of totalizers to acquire (to be used only with Code = “Totalizers”)
        /// </summary>
        public MdmDeviceDataReadingTotalizersKind? TotalizersKind { get; set; }

        /// <summary>
        /// Physical quantities of the Totalizers to be read, to be used only with Code = “Totalizers” (in absence all available ones will be read) 
        /// </summary>
        public List<MdmReadingMeasureType> TotalizerPhysicalQuantities { get; set; }

        /// <summary>
        /// Physical quantities of the Load Profiles to be read, to be used only with Code = “LoadProfiles” (in absence all available ones will be read)
        /// </summary>
        public List<MdmQuarterHourLoadProfileMeasureType> LoadProfilePhysicalQuantities { get; set; }

        /// <summary>
        /// Search period - From, to be used only with Code = “LoadProfiles” and together with the 'ToPeriod' property
        /// </summary>
        public DateTime? FromPeriod { get; set; }

        /// <summary>
        /// Search period - To, to be used only with Code = “LoadProfiles” and together with the 'FromPeriod' property
        /// </summary>
        public DateTime? ToPeriod  { get; set; }

        /// <summary>
        /// Number of depth days from the current date at the time of the search, to be used only with Code = “LoadProfiles”
        /// </summary>
        public uint? DepthDays { get; set; }


    }
}
