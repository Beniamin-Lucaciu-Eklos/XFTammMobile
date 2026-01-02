using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.Tamm.SharedLibraries.Test;
using Xunit;


namespace Terranova.Tamm.SharedLibraries.Test.Abstractions
{
    public class WeekTariffConfigurationExtensionsTest : TslTester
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

        public static IEnumerable<object[]> BuildIsTariffConfigurationV1NullOrEmptyTestData()
        {
            yield return new object[] { true, null };
            yield return new object[] { true, new TariffConfigurationV1() };
            yield return new object[] { true, new TariffConfigurationV1() { Code = string.Empty } };

            yield return new object[] { false, new TariffConfigurationV1() { Code = string.Empty, EndTime = new TimeSpan(12, 0, 0) } };
            yield return new object[] { false, new TariffConfigurationV1() { EndTime = new TimeSpan(12, 0, 0) } };
            yield return new object[] { false, new TariffConfigurationV1() { Code = "1" } };
            yield return new object[] { false, new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } };
        }

        [Theory, MemberData(nameof(BuildIsTariffConfigurationV1NullOrEmptyTestData))]
        public void IsTariffConfigurationV1NullOrEmpty(bool isNullOrEmpty, TariffConfigurationV1 conf)
        {
            Assert.True(isNullOrEmpty == conf.IsNullOrEmpty());
        }

        public static IEnumerable<object[]> BuildIsTariffConfigurationV1ValidTestData()
        {
            yield return new object[] { false, null };
            yield return new object[] { false, new TariffConfigurationV1() };
            yield return new object[] { false, new TariffConfigurationV1() { Code = string.Empty } };
            yield return new object[] { false, new TariffConfigurationV1() { Code = string.Empty, EndTime = new TimeSpan(12, 0, 0) } };
            yield return new object[] { false, new TariffConfigurationV1() { EndTime = new TimeSpan(12, 0, 0) } };
            yield return new object[] { false, new TariffConfigurationV1() { Code = "1" } };

            yield return new object[] { true, new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } };
        }

        [Theory, MemberData(nameof(BuildIsTariffConfigurationV1ValidTestData))]
        public void IsTariffConfigurationV1Valid(bool isValid, TariffConfigurationV1 conf)
        {
            Assert.True(isValid == conf.IsValid());
        }

        public static IEnumerable<object[]> BuildIsDayTariffConfigurationV1ValidTestData()
        {
            yield return new object[] { false, null };
            yield return new object[] { false, new DayTariffConfigurationV1() };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new List<TariffConfigurationV1>() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1" } }).ToList() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { EndTime = new TimeSpan(12, 0, 0) } }).ToList() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }).ToList() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = string.Empty, EndTime = new TimeSpan(23, 59, 59) } }).ToList() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(10, 0, 0) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(23, 59, 0) } }).ToList() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { EndTime = new TimeSpan(10, 0, 0) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(23, 59, 59) } }).ToList() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(10, 0, 0) }, new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(10, 0, 0) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(23, 59, 59) } }).ToList() } };
            yield return new object[] { false, new DayTariffConfigurationV1() { Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }).ToList() } };

            yield return new object[] { true, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }).ToList() } };
            yield return new object[] { true, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(10, 0, 0) } }).ToList() } };
            yield return new object[] { true, new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(10, 0, 0) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(23, 59, 59) } }).ToList() } };
            yield return new object[] { true, new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "F1", EndTime = new TimeSpan(10, 0, 0) }, new TariffConfigurationV1() { Code = "F2", EndTime = new TimeSpan(23, 59, 59) } }).ToList() } };
        }

        [Theory, MemberData(nameof(BuildIsDayTariffConfigurationV1ValidTestData))]
        public void IsDayTariffConfigurationV1Valid(bool isValid, DayTariffConfigurationV1 conf)
        {
            Assert.True(isValid == conf.IsValid());
        }

        [Fact]
        public void IsDaysConfigurationValid()
        {
            List<DayTariffConfigurationV1> configurations = null;

            Func<MdmTariffDay, DayTariffConfigurationV1> buildValidDayConfiguration = (day) => { return new DayTariffConfigurationV1() { Day = day, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }).ToList() }; };
            Func<MdmTariffDay, DayTariffConfigurationV1> buildNotValidDayConfiguration = (day) => { return new DayTariffConfigurationV1() { Day = day, Configurations = (new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 0) } }).ToList() }; };

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Monday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.BeforeHoliday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.BeforeHoliday));
            configurations.Add(buildNotValidDayConfiguration(MdmTariffDay.Holiday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.BeforeHoliday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.BeforeHoliday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.BeforeHoliday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Holiday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Holiday));

            Assert.False(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));

            Assert.True(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.BeforeHoliday));

            Assert.True(configurations.IsValid());

            configurations = new List<DayTariffConfigurationV1>();
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Monday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Tuesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Wednesday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Thursday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Friday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Saturday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Sunday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.BeforeHoliday));
            configurations.Add(buildValidDayConfiguration(MdmTariffDay.Holiday));

            Assert.True(configurations.IsValid());
        }

        [Fact]
        public void HasWeekTariffStandardConfiguration()
        {
            var conf = new WeekTariffConfigurationV1();

            Assert.False(conf.HasStandardConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = string.Empty };

            Assert.False(conf.HasStandardConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = "1" };

            Assert.True(conf.HasStandardConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = "F1" };

            Assert.True(conf.HasStandardConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, false);

            Assert.True(conf.HasStandardConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, true);

            Assert.True(conf.HasStandardConfiguration());
        }

        [Fact]
        public void HasApplicableWeekTariffStandardConfiguration()
        {
            var conf = new WeekTariffConfigurationV1();

            Assert.False(conf.HasApplicableStandardConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = string.Empty };

            Assert.False(conf.HasApplicableStandardConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = "1" };

            Assert.True(conf.HasApplicableStandardConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = "F1" };

            Assert.True(conf.HasApplicableStandardConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, false);

            Assert.True(conf.HasApplicableStandardConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, true);

            Assert.False(conf.HasApplicableStandardConfiguration());
        }

        [Fact]
        public void HasWeekTariffCustomConfiguration()
        {
            var conf = new WeekTariffConfigurationV1();

            Assert.False(conf.HasCustomConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = "1" };

            Assert.False(conf.HasCustomConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }.ToList() } }.ToList() };

            Assert.True(conf.HasCustomConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, false);

            Assert.True(conf.HasCustomConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, true);

            Assert.True(conf.HasCustomConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(false, true, true);

            Assert.True(conf.HasCustomConfiguration());
        }

        [Fact]
        public void HasApplicableWeekTariffCustomConfiguration()
        {
            var conf = new WeekTariffConfigurationV1();

            Assert.False(conf.HasApplicableCustomConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, false, false);

            Assert.False(conf.HasApplicableCustomConfiguration());

            conf = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }.ToList() } }.ToList() };

            Assert.False(conf.HasApplicableCustomConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, false);

            Assert.False(conf.HasApplicableCustomConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(true, true, true);

            Assert.True(conf.HasApplicableCustomConfiguration());

            conf = BuildSampleWeekTariffConfigurationV1(false, true, true);

            Assert.True(conf.HasApplicableCustomConfiguration());
        }

        public static IEnumerable<object[]> BuildIsWeekTariffConfigurationV1NullOrEmptyTestData()
        {
            yield return new object[] { true, null };
            yield return new object[] { true, new WeekTariffConfigurationV1() };
            yield return new object[] { true, new WeekTariffConfigurationV1() { TariffCode = string.Empty } };
            yield return new object[] { true, new WeekTariffConfigurationV1() { TariffConfigurations = new List<DayTariffConfigurationV1>() } };

            yield return new object[] { false, new WeekTariffConfigurationV1() { TariffCode = "1" } };
            yield return new object[] { false, new WeekTariffConfigurationV1() { TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { } }.ToList() } };
            yield return new object[] { false, new WeekTariffConfigurationV1() { TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday } }.ToList() } };
            yield return new object[] { false, new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday } }.ToList() } };
        }

        [Theory, MemberData(nameof(BuildIsWeekTariffConfigurationV1NullOrEmptyTestData))]
        public void IsWeekTariffConfigurationV1NullOrEmpty(bool isNullOrEmpty, IWeekTariffConfigurationV1 conf)
        {
            Assert.True(isNullOrEmpty == conf.IsNullOrEmpty());
        }

        [Fact]
        public void IsDayTariffConfigurationV1Equivalent()
        {
            DayTariffConfigurationV1 conf1 = null;
            DayTariffConfigurationV1 conf2 = null;

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = null;
            conf2 = new DayTariffConfigurationV1();

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1();
            conf2 = null;

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1();
            conf2 = new DayTariffConfigurationV1();

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new List<TariffConfigurationV1>() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };
            conf2 = new DayTariffConfigurationV1();

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1" } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { EndTime = new TimeSpan(12, 0, 0) } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { EndTime = new TimeSpan(12, 0, 0) } }.ToList() };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) }, new TariffConfigurationV1() }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) }, new TariffConfigurationV1() { Code = "1" } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(6, 0, 0) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) }, new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(23, 59, 59) } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(6, 0, 0) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) }, new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };
            conf2 = new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() };

            Assert.False(conf1.IsEquivalent(conf2));
        }

        [Fact]
        public void IsWeekTariffConfigurationV1Equivalent()
        {
            WeekTariffConfigurationV1 conf1 = null;
            WeekTariffConfigurationV1 conf2 = null;

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1();
            conf2 = null;

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = null;
            conf2 = new WeekTariffConfigurationV1();

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1();
            conf2 = new WeekTariffConfigurationV1();

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1" };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1" };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1" };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new List<DayTariffConfigurationV1>() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1" };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new List<TariffConfigurationV1>() } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new List<TariffConfigurationV1>() } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new List<TariffConfigurationV1>() } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() }.ToList() } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new List<TariffConfigurationV1>() } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1" } }.ToList() } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1" } }.ToList() } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }.ToList() } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }.ToList() } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() }.ToList() } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }.ToList() } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() } }.ToList() };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1", TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) }, new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) } }.ToList() } }.ToList() };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() }
                 }.ToList()
            };
            conf2 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() }
                 }.ToList()
            };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() }
                 }.ToList()
            };
            conf2 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() }
                 }.ToList()
            };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                 }.ToList()
            };

            conf2 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    }.ToList()
            };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                 }.ToList()
            };

            conf2 = new WeekTariffConfigurationV1()
            {
                TariffCode = "2",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                }.ToList()
            };

            Assert.True(conf1.IsEquivalent(conf2));

            conf1 = null;
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "1" };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1() { TariffCode = "1" };
            conf2 = new WeekTariffConfigurationV1() { TariffCode = "2" };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                     new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                 }.ToList()
            };

            conf2 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                }.ToList()
            };

            Assert.False(conf1.IsEquivalent(conf2));


            conf1 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    }.ToList()
            };

            conf2 = new WeekTariffConfigurationV1()
            {
                TariffCode = "2",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(23, 59, 59) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                }.ToList()
            };

            Assert.False(conf1.IsEquivalent(conf2));

            conf1 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Sunday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.BeforeHoliday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                        new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(12, 0, 0) } }.ToList() },
                    }.ToList()
            };

            conf2 = new WeekTariffConfigurationV1()
            {
                TariffCode = "1",
                TariffConfigurations = new DayTariffConfigurationV1[]
                {
                    new DayTariffConfigurationV1() { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(23, 59, 59) }, new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(23, 59, 59) } }.ToList() },
                }.ToList()
            };

            Assert.True(conf1.IsEquivalent(conf2));

        }



        public static IEnumerable<object[]> BuildStartDateTestData()
        {
            yield return new object[] { new DateTime(2021, 11, 27, 0, 0, 0, 0), new DateTime(2021, 11, 27, 0, 0, 0, 0) };
            yield return new object[] { new DateTime(2021, 11, 27, 0, 0, 0, 1), new DateTime(2021, 11, 27, 0, 0, 0, 1) };
            yield return new object[] { new DateTime(2021, 11, 27, 10, 0, 0, 0), new DateTime(2021, 11, 27, 10, 0, 0, 0) };
            yield return new object[] { new DateTime(2021, 11, 27, 0, 30, 0, 0), new DateTime(2021, 11, 27, 0, 30, 0, 0) };
            yield return new object[] { new DateTime(2021, 11, 27, 0, 0, 10, 0), new DateTime(2021, 11, 27, 0, 0, 10, 0) };
        }

        [Theory, MemberData(nameof(BuildStartDateTestData))]
        public void BuildStartDate(DateTime expected, DateTime cmdExec)
        {
            var tariffStartDate = WeekTariffConfigurationExtensions.BuildStartDate(cmdExec);
            Assert.True((expected - tariffStartDate).Milliseconds == 0);
        }

    }
}
