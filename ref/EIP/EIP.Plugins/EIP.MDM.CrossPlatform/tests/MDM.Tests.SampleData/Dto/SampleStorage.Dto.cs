using System;
using System.Collections.Generic;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46
{
    public static partial class SampleStorage
    {
        public static class Dto
        {
            public static string FirstName = "Mario";

            public static List<DayTariffConfigurationV1> BuildSampleTariffConfigurations()
            {
                var confs = new List<TariffConfigurationV1>();
                confs.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
                confs.Add(new TariffConfigurationV1 { Code = "2", EndTime = new TimeSpan(23, 59, 59) });

                var defTariffConfigurations = new List<DayTariffConfigurationV1>();
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = confs });
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = confs });
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = confs });
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = confs });
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = confs });
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = confs });
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Sunday, Configurations = confs });
                defTariffConfigurations.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Holiday, Configurations = confs });

                return defTariffConfigurations;
            }
        }
    }
}