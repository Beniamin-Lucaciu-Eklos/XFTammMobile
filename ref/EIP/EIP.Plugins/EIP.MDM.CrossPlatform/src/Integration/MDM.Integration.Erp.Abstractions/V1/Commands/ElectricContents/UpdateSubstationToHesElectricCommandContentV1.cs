using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Update substation to hes", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UpdateSubstationToHesElectricCommandContentV1 : IUpdateSubstationToHesElectricCommandContentV1
    {
        /// <summary>
        /// Code of the Substation
        /// </summary>
        public string SubstationCode { get; set; }

        /// <summary>
        /// Substation description
        /// </summary>
        public string SubstationDescription { get; set; }

        /// <summary>
        /// Set of data needed to identify geographically the Substation Location (Geographical Area Code)
        /// </summary>
        public string GeographicalAreaCode { get; set; }

        /// <summary>
        /// Location where is placed this substation
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Street where the substation is placed
        /// </summary>
        public string Street { get; set; }

        /// <summary>
        /// House number of the location where substation is placed
        /// </summary>
        public string HouseNumber { get; set; }

        /// <summary>
        /// Normative Area of the location where substation is placed
        /// </summary>
        public string NormativeArea { get; set; }

        /// <summary>
        /// X coordinate where the substation is located
        /// </summary>
        public string XCoordinate { get; set; }

        /// <summary>
        /// Y coordinate where the substation is located
        /// </summary>
        public string YCoordinate { get; set; }

        /// <summary>
        /// Z coordinate where the substation is located
        /// </summary>
        public string ZCoordinate { get; set; }
    }
}
