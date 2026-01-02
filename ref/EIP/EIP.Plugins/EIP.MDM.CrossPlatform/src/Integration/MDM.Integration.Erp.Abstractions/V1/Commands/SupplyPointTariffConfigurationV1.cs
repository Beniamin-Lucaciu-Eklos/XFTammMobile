using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Supply point tariff configuration
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointTariffConfigurationV1 : IWeekTariffConfigurationV1, ITrnDto
    {
        /// <summary>
        /// Supply point code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Tariff code
        /// </summary>
        [TrnMap(MdmProperty.TariffCode)]
        public string TariffCode { get; set; }

        /// <summary>
        /// Tariff configurations
        /// </summary>
        [TrnMap(MdmProperty.TariffConfigurations)]
        public List<DayTariffConfigurationV1> TariffConfigurations { get; set; }
    }
}
