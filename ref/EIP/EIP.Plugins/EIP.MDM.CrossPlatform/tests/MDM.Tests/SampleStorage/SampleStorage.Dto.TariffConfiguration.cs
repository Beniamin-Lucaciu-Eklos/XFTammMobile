using System;
using System.Collections.Generic;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static List<TariffConfigurationV1> BuildSampleTariffConfigurations(bool isValid)
        {
            var items = new List<TariffConfigurationV1>();

            if (isValid)
            {
                items.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
                items.Add(new TariffConfigurationV1 { Code = "2", EndTime = new TimeSpan(23, 59, 59) });
            }
            else
            {
                items.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
            }

            return items;
        }

        public static List<DayTariffConfigurationV1> BuildSampleDayTariffConfigurations(bool isValid)
        {
            var items = new List<DayTariffConfigurationV1>();

            if (isValid)
            {
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = BuildSampleTariffConfigurations(true) });
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = BuildSampleTariffConfigurations(true) });
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = BuildSampleTariffConfigurations(true) });
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = BuildSampleTariffConfigurations(true) });
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = BuildSampleTariffConfigurations(true) });
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = BuildSampleTariffConfigurations(true) });
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Sunday, Configurations = BuildSampleTariffConfigurations(true) });
            }
            else
            {
                items.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = BuildSampleTariffConfigurations(false) });
            }

            return items;
        }

        public static WeekTariffConfigurationV1 BuildSampleWeekTariffConfigurationV1(bool hasStandardConfiguration, bool hasCustomConfiguration, bool hasValidCustomConfiguration)
        {
            var conf = new WeekTariffConfigurationV1();

            if (hasStandardConfiguration)
                conf.TariffCode = "1";

            if (hasCustomConfiguration)
            {
                conf.TariffConfigurations = BuildSampleDayTariffConfigurations(hasValidCustomConfiguration);
            }

            return conf;
        }
    }
}