using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Settings;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class TammMobileSettingV1ServiceTest : MdmNonParallelTester
    {
        private ITammMobileSettingV1Service BuildTammMobileSettingService(IMdmUnitOfWork uow, SwSettingV1DbRepository repoSettings = null)
        {
            var repoTammMobileSetting = new TammMobileSettingV1DbRepository() { UnitOfWork = uow };
            var repoCompany = new CompanyV1DbRepository() { UnitOfWork = uow };
            var repoCompanyProfile = new CompanyProfileV1DbRepository() { UnitOfWork = uow };
            var repoSwSeSetting = repoSettings == null ? new SwSettingV1DbRepository() { UnitOfWork = uow } : repoSettings;

            var service = new TammMobileSettingV1Service(repoTammMobileSetting, repoCompany, repoCompanyProfile, repoSwSeSetting)
            { UnitOfWork = uow };
            return service;
        }

        [Fact]
        public void TammMobileSettingV1ServiceTest_LoadAndUpdate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFOH");

                    Action<TammMobileSettingsEditV1, TammMobileSettingsV1> validate = (expected, actual) =>
                     {
                         Validate(expected.AssignedLicensesTotalNumber, actual.AssignedLicensesTotalNumber);
                         AssertTrue(expected.LicenseAssignmentMode == actual.LicenseAssignmentMode);
                         Validate(expected.NumberOfExpiredLicenseTolleranceDays, actual.NumberOfExpiredLicenseTolleranceDays);
                         Validate(expected.NumberOfTokenLicenseValidityDays, actual.NumberOfTokenLicenseValidityDays);
                         var activedModules = actual.SwModuleActivationInfo.Where(x => x.IsActive == true).Select(x => x.SwModule.Id).ToList();
                         var expectedModules = expected.SwModuleActivationInfo.Where(x => x.IsActive == true).Select(x => x.SwModule.Id).ToList();
                         AssertTrue(activedModules.Count() == expectedModules.Count());
                         activedModules.ForEach(x => AssertTrue(expectedModules.Contains(x)));
                         Validate(expected.WebServerUrl, actual.WebServerUrl);
                         Validate(expected.MeterProgrammerId, actual.MeterProgrammerId);
                     };

                    CleanUpDbTables(uow, "CFGNEG");
                    ITammMobileSettingV1Service service = BuildTammMobileSettingService(uow);

                    var company = CreateAndEnableCompanyForContextUser(SampleORM.SampleIDN, uow);

                    TammMobile.InsertMobileModules(uow);

                    var modules = uow.Framework.SearchSwModuleActivationInfo(new SwModuleActivationInfoV1Filters() { CompanyId = new TrnStringArrayFilter(company.Id), SwModuleApplication = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile) }, new TrnSearchSettingsV1());
                    modules.Each(x => x.IsActive = true);

                    TammMobileSettingsEditV1 settings = TammMobile.BuildTammMobileSettingsEditV1(modules);

                    var updateOutcome = service.UpdateForWebApi(company.Id, settings);

                    validate(settings, updateOutcome.Data);

                    var loadOutcome = service.LoadForWebApi(company.Id, new TrnSearchSettingsV1());
                    var loadedSettings = loadOutcome.Data.ConvertTo<TammMobileSettingsV1>();

                    validate(settings, loadedSettings);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0u)]
        [InlineData(16u)]
        public void TammMobileSettingV1ServiceTest_LoadAndUpdateLogRolloverDays(uint? logRolloverDays)
        {
            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                inTransaction.Cancel = true;

                CleanUpDbTables(uow, "SINFOH", "CFGNEG");

                ITammMobileSettingV1Service service = BuildTammMobileSettingService(uow);

                var company = CreateAndEnableCompanyForContextUser(SampleORM.SampleIDN, uow);

                TammMobile.InsertMobileModules(uow);

                SwModuleActivationInfoV1Filters filters = new()
                {
                    CompanyId = new TrnStringArrayFilter(company.Id),
                    SwModuleApplication = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile)
                };
                TrnSearchSettingsV1 searchSettings = new();
                var modules = uow.Framework.SearchSwModuleActivationInfo(filters, searchSettings);
                modules.Each(x => x.IsActive = true);

                TammMobileSettingsEditV1 settings = TammMobile.BuildTammMobileSettingsEditV1(modules);
                settings.LogRolloverDays = logRolloverDays;

                var updateOutcome = service.UpdateForWebApi(company.Id, settings);

                Assert.Equal(settings.LogRolloverDays, updateOutcome.Data.LogRolloverDays);


                var loadOutcome = service.LoadForWebApi(company.Id, new TrnSearchSettingsV1());
                var loadedSettings = loadOutcome.Data.ConvertTo<TammMobileSettingsV1>();

                Assert.Equal(settings.LogRolloverDays, loadedSettings.LogRolloverDays);
            });
        }

        [Fact]
        public void TammMobileSettingV1ServiceTest_WorkOrderEdynaSettings()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFOH", "CFGNEG");

                    var repoSwSetting = new SwSettingV1DbRepository() { UnitOfWork = uow };

                    ITammMobileSettingV1Service service = BuildTammMobileSettingService(uow, repoSwSetting);

                    string idnEdyna = "00D4";

                    var company = CreateAndEnableCompanyForContextUser(idnEdyna, uow);

                    string idh = TrnModelKey.FromId<SINFOCKEY>(uow.Context.User.CompanyProfileId, uow.Encryptor).IDH;
                    string wfmId = (new WFMKEY() { IDN = "00D4", IDH = idh }).GetId();

                    ActivateModule(uow, idnEdyna, MdmSwSettingConstants.TammMobileModuleCodeForSmprIntegration);

                    var cmdSettings = repoSwSetting.SearchForCompanyDefaultWorkOrderCommandSettings(company.Id, true);

                    repoSwSetting.Create(company.Id, cmdSettings);

                    var swSettings = service.SearchForWfm(wfmId).Where(x => x.Company.Id == company.Id).ToList();

                    Func<string, string> getSettingValue = (key) =>
                    {
                        return swSettings.Where(x => x.Key == key).FirstOrDefault().Value;
                    };

                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupplyTariffCode) == "EDYB3FM");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderUnidirectionalSupplyTariffCode) == "EDYM3FM");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderCalendarCode) == "it_cal");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderPegiCode) == "ND");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower) == "10000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower) == "11000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupply) == "True");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderBillingStartDate) == new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).PackDateTimeyyyyMMddHHmmss());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCode) == "EDY2GB_1");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomerCode) == "No Customer");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage1) == "No Msg 1");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage2) == "No Msg 2");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage3) == "No Msg 3");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage4) == "No Msg 4");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage5) == "No Msg 5");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate).IsNullOrWhiteSpace());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderDescription) == "No Name");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber) == "No Phone");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfileSamplingFrequency) == "15");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDisconnectableSupply) == "True");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderPrimaryElementRatioTransformer) == "125");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSecondaryElementRatioTransformer) == "5");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReadingDay) == "31");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReadingMonth) == "1");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReadingRecurrence) == "1");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReductionFactor) == "100");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceAvailablePower) == "655000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceEngagedPower) == "500000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSupplyEndDate) == "20991231000000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSupplyStartDate) == "20010101000000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceAvailablePower) == "33000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceEngagedPower) == "30000");
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderTsen) == "1");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void TammMobileSettingV1ServiceTest_CompanyWorkOrderSettings()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFOH", "CFGNEG");

                    var repoSwSetting = new SwSettingV1DbRepository() { UnitOfWork = uow };

                    ITammMobileSettingV1Service service = BuildTammMobileSettingService(uow, repoSwSetting);

                    string idn = SampleORM.SampleIDN;

                    var company = CreateAndEnableCompanyForContextUser(idn, uow);

                    string idh = TrnModelKey.FromId<SINFOCKEY>(uow.Context.User.CompanyProfileId, uow.Encryptor).IDH;
                    string wfmId = (new WFMKEY() { IDN = idn, IDH = idh }).GetId();

                    ActivateModule(uow, idn, MdmSwSettingConstants.TammMobileModuleCodeForSmprIntegration);

                    var cmdSettings = new DefaultWorkOrderCommandSettingsV1()
                    {
                        CompanyCode = "VERONA",
                        GeographicalAreaCode = "VERONA",
                        UnidirectionalSupplyTariffCode = "PT_TRI",
                        BidirectionalSupplyTariffCode = "PT_TRI",
                        CalendarCode = "ita_vr",
                        PegiCode = "0",
                        MonoPhaseDeviceEngagedPower = 6000,
                        MonoPhaseDeviceAvailablePower = 6600,
                        BidirectionalSupply = false,
                        BillingStartDate = new DateTime(2022, 11, 11),
                        DeviceDisplayCode = "2G_MO_1",
                        DeviceDisplayCustomerCode = "No Customer",
                        DeviceDisplayCustomMessage1 = "No Msg 1",
                        DeviceDisplayCustomMessage2 = "No Msg 2",
                        DeviceDisplayCustomMessage3 = "No Msg 3",
                        DeviceDisplayCustomMessage4 = "No Msg 4",
                        DeviceDisplayCustomMessage5 = "No Msg 5",
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2001, 12, 31),
                        DeviceDisplayTraderDescription = "No Name",
                        DeviceDisplayTraderPhoneNumber = "No Phone",
                        DisconnectableSupply = true,
                        LoadProfileSamplingFrequency = 15,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        ReductionFactor = 100,
                        SemiDirectDeviceAvailablePower = 655000,
                        SemiDirectDeviceEngagedPower = 500000,
                        SupplyEndDate = new DateTime(2099, 12, 31),
                        SupplyStartDate = new DateTime(2001, 1, 1),
                        ThreePhaseDeviceAvailablePower = 33000,
                        ThreePhaseDeviceEngagedPower = 30000,
                        Tsen = 1,
                        BillingPeriodicity = 1,
                        EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>() { MdmCommandCategory.HesInventoryManagement, MdmCommandCategory.MeasurementReprogramming, MdmCommandCategory.CustomerManagementOrder, MdmCommandCategory.DataReading, MdmCommandCategory.NetworkInventoryManagement, MdmCommandCategory.QualityOfService },
                        AlternativeSupplyPointCode = "AlternativeSupplyPointCode",
                        CustomNumberOfTokenValidityDays1 = new CustomUintSettingV1 { Description = "CustomNumberOfTokenValidityDays1", Value = 4 },
                        CustomNumberOfTokenValidityDays2 = new CustomUintSettingV1 { Description = "CustomNumberOfTokenValidityDays2", Value = 5 },
                        CustomTariff1 = new CustomStringSettingV1 { Value = "T1", Description = "CustomTariff1" },
                        CustomTariff2 = new CustomStringSettingV1 { Value = "T2", Description = "CustomTariff2" },
                        CustomTariff3 = new CustomStringSettingV1 { Value = "T3", Description = "CustomTariff3" },
                        CustomTariff4 = new CustomStringSettingV1 { Value = "T4", Description = "CustomTariff4" },
                        DeviceDisplayCustomCode1 = new CustomStringSettingV1 { Value = "D1", Description = "DeviceDisplayCustomCode1" },
                        DeviceDisplayCustomCode2 = new CustomStringSettingV1 { Value = "D2", Description = "DeviceDisplayCustomCode2" },
                        DeviceDisplayCustomCode3 = new CustomStringSettingV1 { Value = "D3", Description = "DeviceDisplayCustomCode3" },
                        DeviceDisplayCustomCode4 = new CustomStringSettingV1 { Value = "D4", Description = "DeviceDisplayCustomCode4" },
                        NetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged,
                        TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1() { Day = MdmTariffDay.Holiday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "E1", EndTime = new TimeSpan(11, 30, 22) } }.ToList() } }.ToList(),   
                    };

                    repoSwSetting.Create(company.Id, cmdSettings);

                    var swSettings = service.SearchForWfm(wfmId).Where(x => x.Company.Id == company.Id).ToList();

                    foreach (var swSetting in swSettings)
                    {
                        Assert.NotNull(swSetting.Company);
                    }

                    Func<string, string> getSettingValue = (key) =>
                    {
                        return swSettings.Where(x => x.Key == key).FirstOrDefault().Value;
                    };

                    AssertTrue(!getSettingValue(MdmSwSettingConstants.TammMobileParamCodeForDeviceSecurityKeyToken).IsNullOrEmpty());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupplyTariffCode) == cmdSettings.BidirectionalSupplyTariffCode);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderUnidirectionalSupplyTariffCode) == cmdSettings.UnidirectionalSupplyTariffCode);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderCalendarCode) == cmdSettings.CalendarCode);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderPegiCode) == cmdSettings.PegiCode);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower) == cmdSettings.MonoPhaseDeviceEngagedPower.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower) == cmdSettings.MonoPhaseDeviceAvailablePower.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupply) == cmdSettings.BidirectionalSupply.ToString());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderBillingStartDate) == cmdSettings.BillingStartDate.Value.PackDateTimeyyyyMMddHHmmss());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCode) == cmdSettings.DeviceDisplayCode);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomerCode) == cmdSettings.DeviceDisplayCustomerCode);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage1) == cmdSettings.DeviceDisplayCustomMessage1);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage2) == cmdSettings.DeviceDisplayCustomMessage2);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage3) == cmdSettings.DeviceDisplayCustomMessage3);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage4) == cmdSettings.DeviceDisplayCustomMessage4);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage5) == cmdSettings.DeviceDisplayCustomMessage5);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate) == cmdSettings.DeviceDisplaySupplyContractStartDate.Value.PackDateTimeyyyyMMddHHmmss());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderDescription) == cmdSettings.DeviceDisplayTraderDescription);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber) == cmdSettings.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfileSamplingFrequency) == cmdSettings.LoadProfileSamplingFrequency.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderDisconnectableSupply) == cmdSettings.DisconnectableSupply.Value.ToString());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderPrimaryElementRatioTransformer) == cmdSettings.PrimaryElementRatioTransformer.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSecondaryElementRatioTransformer) == cmdSettings.SecondaryElementRatioTransformer.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReadingDay) == cmdSettings.ReadingDay.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReadingMonth) == cmdSettings.ReadingMonth.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReadingRecurrence) == cmdSettings.ReadingRecurrence.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderReductionFactor) == cmdSettings.ReductionFactor.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceAvailablePower) == cmdSettings.SemiDirectDeviceAvailablePower.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceEngagedPower) == cmdSettings.SemiDirectDeviceEngagedPower.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSupplyEndDate) == cmdSettings.SupplyEndDate.Value.PackDateTimeyyyyMMddHHmmss());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderSupplyStartDate) == cmdSettings.SupplyStartDate.Value.PackDateTimeyyyyMMddHHmmss());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceAvailablePower) == cmdSettings.ThreePhaseDeviceAvailablePower.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceEngagedPower) == cmdSettings.ThreePhaseDeviceEngagedPower.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderTsen) == cmdSettings.Tsen.Value.ToString(CultureInfo.InvariantCulture));
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderNetworkConnectionKind) == cmdSettings.NetworkConnectionKind.Value.GetDbValue());
                    AssertTrue(getSettingValue(MdmSwSettingConstants.ParamCodeForWorkOrderAlternativeSupplyPointCode) == cmdSettings.AlternativeSupplyPointCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
