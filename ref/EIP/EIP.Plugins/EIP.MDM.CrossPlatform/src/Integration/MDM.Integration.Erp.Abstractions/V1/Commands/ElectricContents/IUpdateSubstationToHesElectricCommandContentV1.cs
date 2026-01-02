namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IUpdateSubstationToHesElectricCommandContentV1 : ICommandContent
    {
        /// <summary>
        /// Code of the Substation
        /// </summary>
        string SubstationCode { get; set; }

        /// <summary>
        /// Substation description
        /// </summary>
        string SubstationDescription { get; set; }

        /// <summary>
        /// Set of data needed to identify geographically the Substation Location (Geographical Area Code)
        /// </summary>
        string GeographicalAreaCode { get; set; }

        /// <summary>
        /// Location where is placed this substation
        /// </summary>
        string Location { get; set; }

        /// <summary>
        /// Street where the substation is placed
        /// </summary>
        string Street { get; set; }

        /// <summary>
        /// House number of the location where substation is placed
        /// </summary>
        string HouseNumber { get; set; }

        /// <summary>
        /// Normative Area of the location where substation is placed
        /// </summary>
        string NormativeArea { get; set; }

        /// <summary>
        /// X coordinate where the substation is located
        /// </summary>
        string XCoordinate { get; set; }

        /// <summary>
        /// Y coordinate where the substation is located
        /// </summary>
        string YCoordinate { get; set; }

        /// <summary>
        /// Z coordinate where the substation is located
        /// </summary>
        string ZCoordinate { get; set; }
    }
}
