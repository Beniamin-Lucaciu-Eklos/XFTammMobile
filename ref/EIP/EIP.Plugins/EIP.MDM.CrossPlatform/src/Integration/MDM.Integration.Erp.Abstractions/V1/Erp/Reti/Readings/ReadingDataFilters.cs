using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.Readings
{
    /// <summary>
    /// Filters for Readings to be sent to TerranovaReadings
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class ReadingDataFilters : ITrnFilters
    {
        /// <summary>
        /// Filter for period: From - To or exact Day
        /// </summary>
        public TrnDateTimeFilter Period { get; set; }

        /// <summary>
        /// Filter Device Serial Number
        /// </summary>
        public TrnStringFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter Supply Point Code
        /// </summary>
        public TrnStringFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter Measure Type
        /// </summary>
        public TrnEnumArrayFilter<MdmReadingMeasureType> PhysicalQuantities { get; set; }
    }
}
