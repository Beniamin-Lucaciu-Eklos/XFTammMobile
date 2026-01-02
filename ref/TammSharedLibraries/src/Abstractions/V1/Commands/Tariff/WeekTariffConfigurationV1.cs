using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.Abstractions.V1.Commands.Tariff
{
    /// <summary>
    /// Content about week tariff configuration
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WeekTariffConfigurationV1 : IWeekTariffConfigurationV1
    {
        /// <summary>
        /// (Default) Tariff code
        /// </summary>
        public string TariffCode { get; set; }

        /// <summary>
        /// (Custom) List of day configurations
        /// </summary>
        public List<DayTariffConfigurationV1> TariffConfigurations { get; set; }
    }
}
