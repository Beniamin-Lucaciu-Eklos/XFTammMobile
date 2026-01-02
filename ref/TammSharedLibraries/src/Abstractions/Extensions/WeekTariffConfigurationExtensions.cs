using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.Tamm.Abstractions
{
    public static class WeekTariffConfigurationExtensions
    {
        public static bool IsValid(this TariffConfigurationV1 configuration)
        {
            return configuration is not null && !configuration.Code.IsNullOrEmpty() && configuration.EndTime.HasValue;
        }

        public static bool IsValid(this DayTariffConfigurationV1 configuration)
        {
            return configuration is not null && configuration.Day.HasValue && configuration.Configurations.IsValid();
        }

        public static bool IsValid(this IEnumerable<DayTariffConfigurationV1> configurations)
        {
            Func<IEnumerable<DayTariffConfigurationV1>, MdmTariffDay, DayTariffConfigurationV1> select = (conf, day) =>
            {
                return conf.Where(x => x.Day == day).FirstOrDefault();
            };

            Func<IEnumerable<DayTariffConfigurationV1>, MdmTariffDay, int> count = (conf, day) =>
            {
                return conf.Where(x => x.Day == day).Count();
            };

            if (configurations.IsNullOrEmpty() || !configurations.All(x => x.IsValid()))
                return false;

            if (configurations.Count() > Enum.GetNames(typeof(MdmTariffDay)).Length)
                return false;

            if (count(configurations, MdmTariffDay.Monday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.Tuesday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.Wednesday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.Thursday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.Friday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.Saturday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.Sunday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.BeforeHoliday) > 1)
                return false;

            if (count(configurations, MdmTariffDay.Holiday) > 1)
                return false;

            var monday = select(configurations, MdmTariffDay.Monday);
            var tuesday = select(configurations, MdmTariffDay.Tuesday);
            var wednesday = select(configurations, MdmTariffDay.Wednesday);
            var thursday = select(configurations, MdmTariffDay.Thursday);
            var friday = select(configurations, MdmTariffDay.Friday);
            var saturday = select(configurations, MdmTariffDay.Saturday);
            var sunday = select(configurations, MdmTariffDay.Sunday);

            return monday is not null && tuesday is not null && wednesday is not null && thursday is not null && friday is not null && saturday is not null && sunday is not null;
        }

        public static bool IsValid(this IEnumerable<TariffConfigurationV1> configurations)
        {
            Func<TimeSpan, TimeSpan, bool> isEqual = (ts1, ts2) =>
            {
                return ts1.Hours == ts2.Hours && ts1.Minutes == ts2.Minutes && ts1.Seconds == ts2.Seconds;
            };

            if (configurations.IsNullOrEmpty() || !configurations.All(x => x.IsValid()))
                return false;

            var orderedConfigurations = configurations.OrderBy(x => x.EndTime).ToList();

            if (!isEqual(orderedConfigurations.Last().EndTime.Value, TariffConfigurationV1.DefaultMdmTariffMidnight))
                return false;

            for (int i = 1; i < orderedConfigurations.Count; i++)
            {
                if (isEqual(orderedConfigurations[i - 1].EndTime.Value, orderedConfigurations[i].EndTime.Value))
                    return false;
            }

            return true;
        }

        public static bool HasStandardConfiguration(this IWeekTariffConfigurationV1 configuration)
        {
            return configuration is not null && !configuration.TariffCode.IsNullOrEmpty();
        }

        public static bool HasApplicableStandardConfiguration(this IWeekTariffConfigurationV1 configuration)
        {
            bool hasStandardConfiguration = configuration.HasStandardConfiguration();
            return hasStandardConfiguration && !configuration.HasApplicableCustomConfiguration();
        }

        public static bool HasCustomConfiguration(this IWeekTariffConfigurationV1 configuration)
        {
            return configuration is not null && !configuration.TariffConfigurations.IsNullOrEmpty();
        }

        public static bool HasApplicableCustomConfiguration(this IWeekTariffConfigurationV1 configuration)
        {
            bool hasCustomConfiguration = configuration.HasCustomConfiguration();
            return hasCustomConfiguration && configuration.TariffConfigurations.IsValid();
        }

        public static bool IsEquivalent(this TariffConfigurationV1 configuration1, TariffConfigurationV1 configuration2)
        {
            return (configuration1.IsNullOrEmpty() && configuration2.IsNullOrEmpty()) || configuration1.Equivalent(configuration2);
        }

        public static bool IsNullOrEmpty(this TariffConfigurationV1 configuration)
        {
            return configuration is null || (configuration.Code.IsNullOrEmpty() && !configuration.EndTime.HasValue);
        }

        public static bool IsNullOrEmpty(this IWeekTariffConfigurationV1 configuration)
        {
            return configuration is null || (configuration.TariffCode.IsNullOrEmpty() && configuration.TariffConfigurations.IsNullOrEmpty());
        }

        public static bool IsEquivalent(this DayTariffConfigurationV1 configuration1, DayTariffConfigurationV1 configuration2)
        {
            var orderedConfigurations1 = configuration1?.Configurations?.OrderBy(x => x.EndTime).ToList() ?? new List<TariffConfigurationV1>();
            var orderedConfigurations2 = configuration2?.Configurations?.OrderBy(x => x.EndTime).ToList() ?? new List<TariffConfigurationV1>();

            if (orderedConfigurations1.Count > 0)
                orderedConfigurations1 = orderedConfigurations1.Where(x => !x.IsNullOrEmpty()).ToList();

            if (orderedConfigurations2.Count > 0)
                orderedConfigurations2 = orderedConfigurations2.Where(x => !x.IsNullOrEmpty()).ToList();

            return configuration1?.Day == configuration2?.Day && orderedConfigurations1.Equivalent(orderedConfigurations2);
        }

        public static bool IsEquivalent(this IWeekTariffConfigurationV1 configuration1, IWeekTariffConfigurationV1 configuration2)
        {
            if (configuration1.IsNullOrEmpty() && configuration2.IsNullOrEmpty())
                return true;

            bool isCustom1 = configuration1.HasApplicableCustomConfiguration();
            bool isCustom2 = configuration2.HasApplicableCustomConfiguration();

            if (isCustom1 != isCustom2)
                return false;

            if (isCustom1 && isCustom2)
            {
                DayTariffConfigurationV1 select(IEnumerable<DayTariffConfigurationV1> conf, MdmTariffDay day)
                {
                    return conf.FirstOrDefault(x => x.Day == day);
                }

                var monday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Monday);
                var tuesday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Tuesday);
                var wednesday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Wednesday);
                var thursday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Thursday);
                var friday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Friday);
                var saturday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Saturday);
                var sunday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Sunday);
                var beforeHoliday1 = select(configuration1.TariffConfigurations, MdmTariffDay.BeforeHoliday);
                var holiday1 = select(configuration1.TariffConfigurations, MdmTariffDay.Holiday);

                var monday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Monday);
                var tuesday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Tuesday);
                var wednesday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Wednesday);
                var thursday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Thursday);
                var friday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Friday);
                var saturday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Saturday);
                var sunday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Sunday);
                var beforeHoliday2 = select(configuration2.TariffConfigurations, MdmTariffDay.BeforeHoliday);
                var holiday2 = select(configuration2.TariffConfigurations, MdmTariffDay.Holiday);

                return monday1.IsEquivalent(monday2) &&
                    tuesday1.IsEquivalent(tuesday2) &&
                    wednesday1.IsEquivalent(wednesday2) &&
                    thursday1.IsEquivalent(thursday2) &&
                    friday1.IsEquivalent(friday2) &&
                    saturday1.IsEquivalent(saturday2) &&
                    sunday1.IsEquivalent(sunday2) &&
                    beforeHoliday1.IsEquivalent(beforeHoliday2) &&
                    holiday1.IsEquivalent(holiday2);
            }
            else
            {
                return ((configuration1 is null || configuration1.TariffCode.IsNullOrEmpty()) && (configuration2 is null || configuration2.TariffCode.IsNullOrEmpty()))
                    || configuration1?.TariffCode == configuration2?.TariffCode;
            }
        }

        public static DateTime BuildStartDate(DateTime commandExecutionDate)
        {
            return commandExecutionDate;
        }

        public static List<TariffConfigurationV1> GetOrderedConfigurations(this IEnumerable<TariffConfigurationV1> source, TimeSpan midnight)
        {
            List<TariffConfigurationV1> orderedItems = source.OrderBy(x => x.EndTime).ToList();

            var midnightHHmm = midnight.HHmmOnly();

            var midnightItem = orderedItems.FirstOrDefault(x => x.EndTime.HHmmOnly() == midnightHHmm);

            if (midnightItem is not null)
            {
                orderedItems.Remove(midnightItem);
                orderedItems.Add(midnightItem);
            }

            return orderedItems;
        }

        public static bool HasAtLeastOneConfiguration(this IWeekTariffConfigurationV1 configuration)
        {
            return configuration.HasStandardConfiguration() || configuration.HasCustomConfiguration();
        }

        public static void Acquire(this IWeekTariffConfigurationV1 target, IWeekTariffConfigurationV1 source)
        {
            if (source is not null && target is not null && target != source)
            {
                target.TariffCode = source.TariffCode;

                if(source.TariffConfigurations is not null)
                {
                    target.TariffConfigurations = new List<DayTariffConfigurationV1>();
                    foreach (var tc in source.TariffConfigurations)
                    {
                        target.TariffConfigurations.Add(tc.Clone());
                    }
                }
            }
        }
    }
}
