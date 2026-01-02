using Castle.Core.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.CompanySettings;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebCompanySettingV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void SearchCreateCommandSettings()
        {
            using (var uow = DependencyResolverV1.GetSwSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "CFGNEG", "SINFOH");

                    var company = CreateAndEnableCompanyForContextUser(SampleORM.SampleIDN, uow);

                    var controller = new WebCompanySettingsV1Controller(uow).SetupForTest();
                    var settings = new TrnSearchSettingsV1();


                    Func<string, DefaultWorkOrderCommandSettingsV1> load = (cmpId) =>
                    {
                        var result = controller.LoadForDefaultCommandSettings(company.Id, settings) as TrnWebApiResult<TrnDto>;
                        HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                        return result.Content.Data.ConvertTo<DefaultWorkOrderCommandSettingsV1>();
                    };

                    var cmdSettings = load(company.Id);

                    AssertTrue(!cmdSettings.BidirectionalSupply.HasValue);
                    AssertTrue(cmdSettings.BidirectionalSupplyTariffCode.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.BillingPeriodicity.HasValue);
                    AssertTrue(!cmdSettings.BillingStartDate.HasValue);
                    AssertTrue(cmdSettings.CalendarCode.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CompanyCode.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomNumberOfTokenValidityDays1.Description.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.CustomNumberOfTokenValidityDays1.Value.HasValue);
                    AssertTrue(cmdSettings.CustomNumberOfTokenValidityDays2.Description.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.CustomNumberOfTokenValidityDays2.Value.HasValue);
                    AssertTrue(cmdSettings.CustomTariff1.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomTariff1.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomTariff2.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomTariff2.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomTariff3.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomTariff3.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomTariff4.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.CustomTariff4.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCode.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode1.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode1.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode2.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode2.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode3.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode3.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode4.Description.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomCode4.Value.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomerCode.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomMessage1.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomMessage2.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomMessage3.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomMessage4.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayCustomMessage5.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.DeviceDisplayMessageMode.HasValue);
                    AssertTrue(!cmdSettings.DeviceDisplaySupplyContractStartDate.HasValue);
                    AssertTrue(cmdSettings.DeviceDisplayTraderDescription.IsNullOrEmpty());
                    AssertTrue(cmdSettings.DeviceDisplayTraderPhoneNumber.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.DisconnectableSupply.HasValue);
                    AssertTrue(cmdSettings.GeographicalAreaCode.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(!cmdSettings.MonoPhaseDeviceAvailablePower.HasValue);
                    AssertTrue(!cmdSettings.MonoPhaseDeviceEngagedPower.HasValue);
                    AssertTrue(cmdSettings.PegiCode.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.PrimaryElementRatioTransformer.HasValue);
                    AssertTrue(!cmdSettings.ReadingDay.HasValue);
                    AssertTrue(!cmdSettings.ReadingMonth.HasValue);
                    AssertTrue(!cmdSettings.ReadingRecurrence.HasValue);
                    AssertTrue(!cmdSettings.ReductionFactor.HasValue);
                    AssertTrue(!cmdSettings.SecondaryElementRatioTransformer.HasValue);
                    AssertTrue(!cmdSettings.SemiDirectDeviceAvailablePower.HasValue);
                    AssertTrue(!cmdSettings.SemiDirectDeviceEngagedPower.HasValue);
                    AssertTrue(!cmdSettings.SupplyEndDate.HasValue);
                    AssertTrue(!cmdSettings.SupplyStartDate.HasValue);
                    AssertTrue(!cmdSettings.ThreePhaseDeviceAvailablePower.HasValue);
                    AssertTrue(!cmdSettings.ThreePhaseDeviceEngagedPower.HasValue);
                    AssertTrue(!cmdSettings.Tsen.HasValue);
                    AssertTrue(cmdSettings.UnidirectionalSupplyTariffCode.IsNullOrEmpty());
                    AssertTrue(cmdSettings.EnabledCategoriesForCompanyCode.IsNullOrEmpty());
                    AssertTrue(cmdSettings.TechnologyCode.IsNullOrEmpty());
                    AssertTrue(!cmdSettings.LoadProfilesDepthDays.HasValue);

                    Action<DefaultWorkOrderCommandSettingsV1, DefaultWorkOrderCommandSettingsV1> validate = (req, res) =>
                    {
                        Validate(req.BidirectionalSupply, res.BidirectionalSupply);
                        Validate(req.BidirectionalSupplyTariffCode, res.BidirectionalSupplyTariffCode);
                        Validate(req.BillingPeriodicity, res.BillingPeriodicity);
                        Validate(req.BillingStartDate, res.BillingStartDate);
                        Validate(req.CalendarCode, res.CalendarCode);
                        Validate(req.CompanyCode, res.CompanyCode);
                        Validate(req.CustomNumberOfTokenValidityDays1.Description, res.CustomNumberOfTokenValidityDays1.Description);
                        Validate(req.CustomNumberOfTokenValidityDays1.Value, res.CustomNumberOfTokenValidityDays1.Value);
                        Validate(req.CustomNumberOfTokenValidityDays2.Description, res.CustomNumberOfTokenValidityDays2.Description);
                        Validate(req.CustomNumberOfTokenValidityDays2.Value, res.CustomNumberOfTokenValidityDays2.Value);
                        Validate(req.CustomTariff1.Description, res.CustomTariff1.Description);
                        Validate(req.CustomTariff1.Value, res.CustomTariff1.Value);
                        Validate(req.CustomTariff2.Description, res.CustomTariff2.Description);
                        Validate(req.CustomTariff2.Value, res.CustomTariff2.Value);
                        Validate(req.CustomTariff3.Description, res.CustomTariff3.Description);
                        Validate(req.CustomTariff3.Value, res.CustomTariff3.Value);
                        Validate(req.CustomTariff4.Description, res.CustomTariff4.Description);
                        Validate(req.CustomTariff4.Value, res.CustomTariff4.Value);
                        Validate(req.DeviceDisplayCode, res.DeviceDisplayCode);
                        Validate(req.DeviceDisplayCustomCode1.Description, res.DeviceDisplayCustomCode1.Description);
                        Validate(req.DeviceDisplayCustomCode1.Value, res.DeviceDisplayCustomCode1.Value);
                        Validate(req.DeviceDisplayCustomCode2.Description, res.DeviceDisplayCustomCode2.Description);
                        Validate(req.DeviceDisplayCustomCode2.Value, res.DeviceDisplayCustomCode2.Value);
                        Validate(req.DeviceDisplayCustomCode3.Description, res.DeviceDisplayCustomCode3.Description);
                        Validate(req.DeviceDisplayCustomCode3.Value, res.DeviceDisplayCustomCode3.Value);
                        Validate(req.DeviceDisplayCustomCode4.Description, res.DeviceDisplayCustomCode4.Description);
                        Validate(req.DeviceDisplayCustomCode4.Value, res.DeviceDisplayCustomCode4.Value);
                        Validate(req.DeviceDisplayCustomerCode, res.DeviceDisplayCustomerCode);
                        Validate(req.DeviceDisplayCustomMessage1, res.DeviceDisplayCustomMessage1);
                        Validate(req.DeviceDisplayCustomMessage2, res.DeviceDisplayCustomMessage2);
                        Validate(req.DeviceDisplayCustomMessage3, res.DeviceDisplayCustomMessage3);
                        Validate(req.DeviceDisplayCustomMessage4, res.DeviceDisplayCustomMessage4);
                        Validate(req.DeviceDisplayCustomMessage5, res.DeviceDisplayCustomMessage5);
                        AssertTrue(req.DeviceDisplayMessageMode == res.DeviceDisplayMessageMode);
                        Validate(req.DeviceDisplaySupplyContractStartDate, res.DeviceDisplaySupplyContractStartDate);
                        Validate(req.DeviceDisplayTraderDescription, res.DeviceDisplayTraderDescription);
                        Validate(req.DeviceDisplayTraderPhoneNumber, res.DeviceDisplayTraderPhoneNumber);
                        Validate(req.DisconnectableSupply, res.DisconnectableSupply);
                        Validate(req.GeographicalAreaCode, res.GeographicalAreaCode);
                        Validate(req.LoadProfileSamplingFrequency, res.LoadProfileSamplingFrequency);
                        Validate(req.MonoPhaseDeviceAvailablePower, res.MonoPhaseDeviceAvailablePower);
                        Validate(req.MonoPhaseDeviceEngagedPower, res.MonoPhaseDeviceEngagedPower);
                        Validate(req.PegiCode, res.PegiCode);
                        Validate(req.PrimaryElementRatioTransformer, res.PrimaryElementRatioTransformer);
                        Validate(req.ReadingDay, res.ReadingDay);
                        Validate(req.ReadingMonth, res.ReadingMonth);
                        Validate(req.ReadingRecurrence, res.ReadingRecurrence);
                        Validate(req.ReductionFactor, res.ReductionFactor);
                        Validate(req.SecondaryElementRatioTransformer, res.SecondaryElementRatioTransformer);
                        Validate(req.SemiDirectDeviceAvailablePower, res.SemiDirectDeviceAvailablePower);
                        Validate(req.SemiDirectDeviceEngagedPower, res.SemiDirectDeviceEngagedPower);
                        Validate(req.SupplyEndDate, res.SupplyEndDate);
                        Validate(req.SupplyStartDate, res.SupplyStartDate);
                        Validate(req.ThreePhaseDeviceAvailablePower, res.ThreePhaseDeviceAvailablePower);
                        Validate(req.ThreePhaseDeviceEngagedPower, res.ThreePhaseDeviceEngagedPower);
                        Validate(req.Tsen, res.Tsen);
                        Validate(req.UnidirectionalSupplyTariffCode, res.UnidirectionalSupplyTariffCode);
                        if (!req.EnabledCategoriesForCompanyCode.IsNullOrEmpty())
                        {
                            AssertTrue(req.EnabledCategoriesForCompanyCode.Count == res.EnabledCategoriesForCompanyCode.Count);

                            req.EnabledCategoriesForCompanyCode.Each(x =>
                            {
                                AssertTrue(res.EnabledCategoriesForCompanyCode.Contains(x));
                            });
                        }
                        AssertTrue(req.TariffConfigurations.Equivalent(res.TariffConfigurations));
                        Validate(req.TechnologyCode, res.TechnologyCode);
                        Validate(req.RetryIntervalMinutes, res.RetryIntervalMinutes);
                        Validate(req.LoadProfilesDepthDays, res.LoadProfilesDepthDays);
                    };

                    var tariffConfigurations = new List<DayTariffConfigurationV1>();
                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Monday,
                        Configurations = new TariffConfigurationV1[]
                        {
                            new TariffConfigurationV1 { Code = "1" , EndTime = new TimeSpan(1,0,0) },
                            new TariffConfigurationV1 { Code = "2" , EndTime = new TimeSpan(2,30,0)},
                            new TariffConfigurationV1 { Code = "3" , EndTime = new TimeSpan(3,45,0)},
                            new TariffConfigurationV1 { Code = "4" , EndTime = new TimeSpan(4,0,0)},
                            new TariffConfigurationV1 { Code = "5" , EndTime = new TimeSpan(5,0,30)},
                            new TariffConfigurationV1 { Code = "6" , EndTime = new TimeSpan(6,20,50)}
                        }.ToList()
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Tuesday,
                        Configurations = new TariffConfigurationV1[]
                        {
                             new TariffConfigurationV1 { Code = "1" , EndTime = new TimeSpan(13,0,0) }
                        }.ToList()
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Wednesday,
                        Configurations = new List<TariffConfigurationV1>()
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Thursday,
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Friday,
                        Configurations = new TariffConfigurationV1[]
                        {
                            new TariffConfigurationV1 { Code = "2" , EndTime = new TimeSpan(11,0,0) },
                            new TariffConfigurationV1 { Code = "1" , EndTime = new TimeSpan(12,30,0)},
                            new TariffConfigurationV1 { Code = "4" , EndTime = new TimeSpan(13,45,0)},
                            new TariffConfigurationV1 { Code = "3" , EndTime = new TimeSpan(14,0,0)},
                            new TariffConfigurationV1 { Code = "5" , EndTime = new TimeSpan(15,0,30)},
                            new TariffConfigurationV1 { Code = "6" , EndTime = new TimeSpan(16,20,50)}
                        }.ToList()
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Saturday,
                        Configurations = new TariffConfigurationV1[]
                        {
                             new TariffConfigurationV1 { Code = "1" , EndTime = new TimeSpan(21,0,0) }
                        }.ToList()
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Sunday,
                        Configurations = new TariffConfigurationV1[]
                        {
                              new TariffConfigurationV1 { Code = "3" , EndTime = new TimeSpan(22,0,0) }
                        }.ToList()
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.BeforeHoliday,
                        Configurations = new TariffConfigurationV1[]
                        {
                               new TariffConfigurationV1 { Code = "5" , EndTime = new TimeSpan(23,0,0) }
                        }.ToList()
                    });

                    tariffConfigurations.Add(new DayTariffConfigurationV1()
                    {
                        Day = MdmTariffDay.Holiday,
                        Configurations = new TariffConfigurationV1[]
                        {
                               new TariffConfigurationV1 { Code = "1" , EndTime = new TimeSpan(23,59,0) }
                        }.ToList()
                    });

                    var request = new DefaultWorkOrderCommandSettingsV1()
                    {
                        BidirectionalSupply = true,
                        BidirectionalSupplyTariffCode = "BidirectionalSupplyTariffCode",
                        UnidirectionalSupplyTariffCode = "UnidirectionalSupplyTariffCode",
                        Tsen = 1,
                        ThreePhaseDeviceEngagedPower = 2,
                        ThreePhaseDeviceAvailablePower = 3,
                        SupplyStartDate = new DateTime(2021, 3, 21, 0, 0, 0),
                        BillingPeriodicity = 4,
                        BillingStartDate = new DateTime(2021, 3, 20, 0, 0, 0),
                        CalendarCode = "CalendarCode",
                        CompanyCode = "CompanyCode",
                        CustomNumberOfTokenValidityDays1 = new CustomUintSettingV1 { Description = "CustomNumberOfTokenValidityDays1", Value = 5 },
                        CustomNumberOfTokenValidityDays2 = new CustomUintSettingV1 { Description = "CustomNumberOfTokenValidityDays1", Value = 6 },
                        CustomTariff1 = new CustomStringSettingV1 { Description = "CustomTariff1", Value = "CustomTariff1V" },
                        CustomTariff2 = new CustomStringSettingV1 { Description = "CustomTariff2", Value = "CustomTariff2V" },
                        CustomTariff3 = new CustomStringSettingV1 { Description = "CustomTariff3", Value = "CustomTariff3V" },
                        CustomTariff4 = new CustomStringSettingV1 { Description = "CustomTariff4", Value = "CustomTariff4V" },
                        DeviceDisplayCode = "DeviceDisplayCode",
                        DeviceDisplayCustomCode1 = new CustomStringSettingV1 { Description = "DeviceDisplayCustomCode1", Value = "DeviceDisplayCustomCode1V" },
                        DeviceDisplayCustomCode2 = new CustomStringSettingV1 { Description = "DeviceDisplayCustomCode2", Value = "DeviceDisplayCustomCode2V" },
                        DeviceDisplayCustomCode3 = new CustomStringSettingV1 { Description = "DeviceDisplayCustomCode3", Value = "DeviceDisplayCustomCode3V" },
                        DeviceDisplayCustomCode4 = new CustomStringSettingV1 { Description = "DeviceDisplayCustomCode4", Value = "DeviceDisplayCustomCode4V" },
                        DeviceDisplayCustomerCode = "DeviceDisplayCustomerCode",
                        DeviceDisplayCustomMessage1 = "DeviceDisplayCustomMessage1",
                        DeviceDisplayCustomMessage2 = "DeviceDisplayCustomMessage2",
                        DeviceDisplayCustomMessage3 = "DeviceDisplayCustomMessage3",
                        DeviceDisplayCustomMessage4 = "DeviceDisplayCustomMessage4",
                        DeviceDisplayCustomMessage5 = "DeviceDisplayCustomMessage5",
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Configuration,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2021, 3, 19, 0, 0, 0),
                        DeviceDisplayTraderDescription = "DeviceDisplayTraderDescription",
                        DeviceDisplayTraderPhoneNumber = "DeviceDisplayTraderPhoneNumber",
                        DisconnectableSupply = false,
                        GeographicalAreaCode = "GeographicalAreaCode",
                        LoadProfileSamplingFrequency = 7,
                        MonoPhaseDeviceAvailablePower = 8000,
                        MonoPhaseDeviceEngagedPower = 9000,
                        PegiCode = "PegiCode",
                        PrimaryElementRatioTransformer = 125,
                        ReadingDay = 8,
                        ReadingMonth = 9,
                        ReadingRecurrence = 10,
                        ReductionFactor = 100,
                        SecondaryElementRatioTransformer = 5,
                        SemiDirectDeviceAvailablePower = 10000,
                        SemiDirectDeviceEngagedPower = 11000,
                        SupplyEndDate = new DateTime(2021, 3, 18, 0, 0, 0),
                        EnabledCategoriesForCompanyCode = Enum.GetValues(typeof(MdmCommandCategory)).Cast<MdmCommandCategory>().ToList(),
                        TariffConfigurations = tariffConfigurations,
                        TechnologyCode = "MM",
                        RetryIntervalMinutes = 20,
                        LoadProfilesDepthDays = 30,
                    };

                    var resultCreate = controller.CreateForDefaultCommandSettings(company.Id, request) as TrnWebApiResult<DefaultWorkOrderCommandSettingsV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    validate(request, resultCreate.Content.Data);

                    cmdSettings = load(company.Id);

                    validate(request, cmdSettings);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SearchCreateSwSettings()
        {
            using (var uow = DependencyResolverV1.GetSwSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFOH", "CFGNEG", "M_SCFG");

                    var company = CreateAndEnableCompanyForContextUser(SampleORM.SampleIDN, uow);

                    var controller = new WebCompanySettingsV1Controller(uow).SetupForTest();
                    var settings = new TrnSearchSettingsV1();


                    Func<string, List<SwSettingBaseInfoV1>> search = (cmpId) =>
                    {
                        var result = controller.SearchForSwSettings(company.Id, null) as TrnWebApiResult<TrnDtoCollection>;
                        HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                        return result.Content.Data.ConvertTo<List<SwSettingBaseInfoV1>>();
                    };

                    Action<SwSettingBaseInfoV1, List<SwSettingBaseInfoV1>> validate = (item, res) =>
                    {
                        Validate(res.Where(x => x.Key == item.Key).First().Value, item.Value);
                    };

                    var swSettings = search(company.Id);

                    AssertTrue(swSettings.Count == 0);

                    var swSetting1 = new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.GeneralPurposeCodes[0], Value = "ValueSwSetting1" };
                    var swSetting2 = new SwSettingBaseInfoV1 { Key = MdmSwSettingConstants.GeneralPurposeCodes[1], Value = "ValueSwSetting2" };

                    var request = new List<SwSettingBaseInfoV1>();
                    request.Add(swSetting1);
                    request.Add(swSetting2);

                    var resultCreate = controller.CreateForSwSettingsDataSet(company.Id, request) as TrnWebApiResult<List<SwSettingBaseInfoV1>>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var createdItems = resultCreate.Content.Data;

                    AssertTrue(createdItems.Count == request.Count);

                    validate(swSetting1, createdItems);
                    validate(swSetting2, createdItems);

                    swSettings = search(company.Id);

                    AssertTrue(swSettings.Count == request.Count);

                    validate(swSetting1, swSettings);
                    validate(swSetting2, swSettings);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}