using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PlantV1 : PlantMainInfoV1
    {
        /// <summary>
        /// Start date plant activity
        /// </summary>
        [TrnMap(MdmProperty.ActivationDate)]
        public DateTime? ActivationDate { get; set; }

        /// <summary>
        /// End date plant activity (null if still active)
        /// </summary>
        [TrnMap(MdmProperty.ClosureDate)]
        public DateTime? ClosureDate { get; set; }

        /// <summary>
        /// Company to which the plant is associated
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }
    }
}
