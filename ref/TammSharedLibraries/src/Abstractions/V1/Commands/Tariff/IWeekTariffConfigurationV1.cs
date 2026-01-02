using System.Collections.Generic;

namespace Terranova.Tamm.Abstractions.V1.Commands.Tariff
{
    public interface IWeekTariffConfigurationV1
    {
        string TariffCode { get; set; }

        List<DayTariffConfigurationV1> TariffConfigurations { get; set; }
    }
}
