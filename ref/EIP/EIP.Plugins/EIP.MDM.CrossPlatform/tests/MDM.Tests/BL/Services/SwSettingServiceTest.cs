using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SwSettingServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void SwSettingServiceV1_CreateLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "CFGNEG", "M_SCFG");

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    SwSettingV1DbRepository repo = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    SwSettingV1Service svcSwSettings = new SwSettingV1Service(repo) { UnitOfWork = uow };

                    SwSettingV1 savedM_SCFG = svcSwSettings.CreateOrUpdate(company.Id, MdmSwSettingConstants.MdmConfigurationParam1, "inserted M_SCFG");
                    var loadedM_SCFG = MDM.DAL.ORM.M_SCFG.M_SCFGDB.Load(new MDM.DAL.ORM.M_SCFG.M_SCFGKEY() { IDN = SampleORM.SampleIDN, PARAM = MdmSwSettingConstants.MdmConfigurationParam1 }, uow);
                    Assert.True(loadedM_SCFG.PARAM == MdmSwSettingConstants.MdmConfigurationParam1 && loadedM_SCFG.VALPARAM == "inserted M_SCFG", "Failed create M_SCFG");

                    savedM_SCFG = svcSwSettings.CreateOrUpdate(company.Id, MdmSwSettingConstants.MdmConfigurationParam1, "updated M_SCFG");
                    loadedM_SCFG = MDM.DAL.ORM.M_SCFG.M_SCFGDB.Load(new MDM.DAL.ORM.M_SCFG.M_SCFGKEY() { IDN = SampleORM.SampleIDN, PARAM = MdmSwSettingConstants.MdmConfigurationParam1 }, uow);
                    Assert.True(loadedM_SCFG.PARAM == MdmSwSettingConstants.MdmConfigurationParam1 && loadedM_SCFG.VALPARAM == "updated M_SCFG", "Failed update M_SCFG");

                    SwSettingV1 savedCFGNEG = svcSwSettings.CreateOrUpdate(company.Id, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "inserted CFGNEG");
                    var loadedCFGNEG = MDM.DAL.ORM.CFGNEG.CFGNEGDB.Load(new MDM.DAL.ORM.M_SCFG.M_SCFGKEY() { IDN = SampleORM.SampleIDN, PARAM = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl }, uow);
                    Assert.True(loadedCFGNEG.PARAM == MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl && loadedCFGNEG.VALPARAM == "inserted CFGNEG", "Failed create CFGNEG");

                    savedCFGNEG = svcSwSettings.CreateOrUpdate(company.Id, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "updated CFGNEG");
                    loadedCFGNEG = MDM.DAL.ORM.CFGNEG.CFGNEGDB.Load(new MDM.DAL.ORM.M_SCFG.M_SCFGKEY() { IDN = SampleORM.SampleIDN, PARAM = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl }, uow);
                    Assert.True(loadedCFGNEG.PARAM == MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl && loadedCFGNEG.VALPARAM == "updated CFGNEG", "Failed update CFGNEG");

                    {
                        try
                        {
                            var res = svcSwSettings.SearchByParam(null, MdmSwSettingConstants.MdmConfigurationParam1);
                            Assert.True(false, "Param must be mandatory");
                        }
                        catch (System.Exception)
                        {
                        }
                    }

                    {
                        try
                        {
                            var res = svcSwSettings.SearchByParam(company.Id, null);
                            Assert.True(false, "companyId must be mandatory");
                        }
                        catch (System.Exception)
                        {
                        }
                    }

                    {
                        var res = svcSwSettings.SearchByParam(company.Id, MdmSwSettingConstants.MdmConfigurationParam1);
                        Assert.True(res != null && res.Count == 1 && res[0].Key == MdmSwSettingConstants.MdmConfigurationParam1, "SearchByParam not return MdmConfigurationParam1");
                    }

                    {
                        var res = svcSwSettings.SearchByParam(company.Id, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl);
                        Assert.True(res != null && res.Count == 1 && res[0].Key == MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "SearchByParam not return ParamCodeForTerranovaWorkWorceApiUrl");
                    }

                    {
                        var res = svcSwSettings.Search(company.Id, new TrnStringArrayFilter(MdmSwSettingConstants.MdmConfigurationParam1));
                        Assert.True(res != null && res.Count == 1 && res[0].Key == MdmSwSettingConstants.MdmConfigurationParam1, "SearchForCompanyBaseInfo not return MdmConfigurationParam1");
                    }
                    {
                        var res = svcSwSettings.Search(company.Id, new TrnStringArrayFilter(MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl));
                        Assert.True(res != null && res.Count == 1 && res[0].Key == MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "SearchForCompanyBaseInfo not return ParamCodeForTerranovaWorkWorceApiUrl");
                    }

                    {
                        var res = svcSwSettings.Search(company.Id, new TrnStringArrayFilter(MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, MdmSwSettingConstants.MdmConfigurationParam1));
                        Assert.True(res != null && res.Count == 2, "SearchForCompanyBaseInfo not return multiple params");
                        repo.Delete(company.Id, MdmSwSettingConstants.MdmConfigurationParam1);
                        repo.Delete(company.Id, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl);
                        res = svcSwSettings.Search(company.Id, new TrnStringArrayFilter(MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, MdmSwSettingConstants.MdmConfigurationParam1));
                        Assert.True(res == null || res.Count == 0, "failed on delete settings");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void SwSettingServiceV1_MasterfileSettingsDevices_CreateAndLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "CFGNEG", "M_SCFG");

                    ITrnQueryBuilder qb = null;

                    qb = uow.CreateQueryBuilder();
                    qb.Append(@"INSERT INTO CFGNEG (IDN, PARAM, VALPARAM) values('ZZZZ', 'CN64', 'X')");
                   
                    qb.Execute();

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    EnableCompanyForContextUser(company.Id, uow);

                    var repo = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var service = new SwSettingV1Service(repo) { UnitOfWork = uow };

                    var dto = new DeviceMasterfilesManagementSettingsV1
                    {
                        IsEnabled = true,
                        IsElectricServiceEnabled = true,
                        IsGasServiceEnabled = true,
                        IsWaterServiceEnabled = true,
                        ElectricServiceEnabledTriggers = new List<string> { "ENLHMFDEVCRE", "ENLHMFDEVUPD", "ENLHMFDEVDEL" },
                        GasServiceEnabledTriggers = new List<string> { "TRNHDEVCRE" },
                        WaterServiceEnabledTriggers = new List<string> { "MDMDEVHESCFG" },
                    };

                    var createdItem = service.CreateMasterfileSettingsDevicesForApi(company.Id, dto).Data;

                    var laodedItem = service.LoadMasterfilesettingsDevices(company.Id);

                    AssertObjectsEqual(createdItem, laodedItem);

                    var settings = new TrnSearchSettingsV1();

                    settings.AddProperties(MdmProperty.IsEnabled, MdmProperty.IsElectricServiceEnabled);

                    DeviceMasterfilesManagementSettingsV1 expectedResult = new DeviceMasterfilesManagementSettingsV1()
                    {
                        IsEnabled = true,
                        IsElectricServiceEnabled = true
                    };

                    laodedItem = service.LoadMasterfileSettingsDevicesForApi(company.Id, settings).Data.ConvertTo<DeviceMasterfilesManagementSettingsV1>();

                    AssertObjectsEqual(expectedResult, laodedItem);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwSettingServiceV1_SupplyPointMasterfilesSettings_CreateAndLoad()
        {
            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                CleanUpDbTables(uow, "SINFO", "CFGNEG", "M_SCFG");

                ITrnQueryBuilder qb = null;

                qb = uow.CreateQueryBuilder();
                qb.Append(@"INSERT INTO CFGNEG (IDN, PARAM, VALPARAM) values('ZZZZ', 'CN64', 'X')");

                qb.Execute();

                string idn = SampleORM.SampleIDN;
                var company = SampleDto.CreateSampleCompany(idn, uow);

                EnableCompanyForContextUser(company.Id, uow);

                var repo = new SwSettingV1DbRepository() { UnitOfWork = uow };
                var service = new SwSettingV1Service(repo) { UnitOfWork = uow };

                var dto = new SupplyPointMasterfilesManagementSettingsV1
                {
                    IsEnabled = true,
                    IsElectricServiceEnabled = true,
                    IsGasServiceEnabled = false,
                    IsWaterServiceEnabled = false,
                    ElectricServiceEnabledTriggers = new List<string> { "EXTHMFSUPCRE", "EXTHMFSUPUPD", "EXTHMFSUPDEL" },
                    GasServiceEnabledTriggers = new List<string>(),
                    WaterServiceEnabledTriggers = new List<string>(),

                    SupplyPointDeviceSettings = new SupplyPointDeviceMasterfilesManagementSettingsV1
                    {
                        IsEnabled = true,
                        IsElectricServiceEnabled = true,
                        IsGasServiceEnabled = false,
                        IsWaterServiceEnabled = false,
                        ElectricServiceEnabledTriggers = new List<string> { "MDMDEVHESCFG" },
                        GasServiceEnabledTriggers = new List<string>(),
                        WaterServiceEnabledTriggers = new List<string>(),
                    }
                };

                var createdItem = service.CreateSupplyPointMasterfilesManagementSettingsForApi(company.Id, dto).Data;

                var laodedItem = service.LoadForSupplyPointMasterfilesManagementSettings(company.Id);

                AssertObjectsEqual(createdItem, laodedItem);

                var settings = new TrnSearchSettingsV1();

                settings.AddProperties(MdmProperty.IsEnabled, MdmProperty.IsWaterServiceEnabled);

                var expectedResult = new SupplyPointMasterfilesManagementSettingsV1()
                {
                    IsEnabled = true,
                    IsWaterServiceEnabled = false
                };

                laodedItem = service.LoadSupplyPointMasterfilesManagementSettingsForApi(company.Id, settings).Data.ConvertTo<SupplyPointMasterfilesManagementSettingsV1>();

                AssertObjectsEqual(expectedResult, laodedItem);

                inTransaction.Cancel = true;
            });
        }

        [Fact]
        public void SwSettingServiceV1_OperationalUnitMasterfilesSettings_CreateAndLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "CFGNEG", "M_SCFG");

                    ITrnQueryBuilder qb = null;

                    qb = uow.CreateQueryBuilder();
                    qb.Append(@"INSERT INTO CFGNEG (IDN, PARAM, VALPARAM) values('ZZZZ', 'CN64', 'X')");

                    qb.Execute();

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    EnableCompanyForContextUser(company.Id, uow);

                    var repo = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var service = new SwSettingV1Service(repo) { UnitOfWork = uow };

                    var dto = new OperationalUnitMasterfilesManagementSettingsV1
                    {
                        IsEnabled = true,
                        EnabledTriggers = new List<string> { "ENLHMFDEVCRE", "ENLHMFDEVUPD", "ENLHMFDEVDEL" }
                    };

                    var createdItem = service.CreateOperationalUnitMasterfilesManagementSettingsForApi(company.Id, dto).Data;

                    var laodedItem = service.LoadOperationalUnitMasterfilesManagementSettings(company.Id);

                    AssertObjectsEqual(createdItem, laodedItem);

                    var settings = new TrnSearchSettingsV1();

                    settings.AddProperties(MdmProperty.IsEnabled);

                    OperationalUnitMasterfilesManagementSettingsV1 expectedResult = new OperationalUnitMasterfilesManagementSettingsV1()
                    {
                        IsEnabled = true,
                    };

                    laodedItem = service.LoadOperationalUnitMasterfilesManagementSettingsForApi(company.Id, settings).Data.ConvertTo<OperationalUnitMasterfilesManagementSettingsV1>();

                    AssertObjectsEqual(expectedResult, laodedItem);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwSettingServiceV1_OperatorMasterfiles_CreateAndLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "CFGNEG", "M_SCFG");

                    ITrnQueryBuilder qb = null;

                    qb = uow.CreateQueryBuilder();
                    qb.Append(@"INSERT INTO CFGNEG (IDN, PARAM, VALPARAM) values('ZZZZ', 'CN64', 'X')");
                    
                    qb.Execute();

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    EnableCompanyForContextUser(company.Id, uow);

                    var repo = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var service = new SwSettingV1Service(repo) { UnitOfWork = uow };

                    var dto = new OperatorMasterfilesManagementSettingsV1
                    {
                        IsEnabled = true,
                        EnabledTriggers = new List<string> { "ENLHMFDEVCRE", "ENLHMFDEVUPD", "ENLHMFDEVDEL" }
                    };

                    var createdItem = service.CreateOperatorMasterfilesManagementSettingsForApi(company.Id, dto).Data;

                    var laodedItem = service.LoadOperatorMasterfilesManagementSettings(company.Id);

                    AssertObjectsEqual(createdItem, laodedItem);

                    var settings = new TrnSearchSettingsV1();

                    settings.AddProperties(MdmProperty.IsEnabled);

                    OperatorMasterfilesManagementSettingsV1 expectedResult = new OperatorMasterfilesManagementSettingsV1()
                    {
                        IsEnabled = true,
                    };

                    laodedItem = service.LoadOperatorMasterfilesManagementSettingsForApi(company.Id, settings).Data.ConvertTo<OperatorMasterfilesManagementSettingsV1>();

                    AssertObjectsEqual(expectedResult, laodedItem);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwSettingServiceV1_triggerManagementSettings_CreateAndLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "CFGNEG", "M_SCFG");

                    ITrnQueryBuilder qb = null;

                    qb = uow.CreateQueryBuilder();
                    qb.Append(@"INSERT INTO CFGNEG (IDN, PARAM, VALPARAM) values('ZZZZ', 'CN64', 'X')");

                    qb.Execute();

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    EnableCompanyForContextUser(company.Id, uow);

                    var repo = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var service = new SwSettingV1Service(repo) { UnitOfWork = uow };

                    var dto = new TriggerManagementSettingsV1
                    {
                        EnabledTriggers = new List<string> { "TRNHPRTCFG" }
                    };

                    var createdItem = service.CreateTriggerManagementSettingsForApi(company.Id, dto).Data;

                    var laodedItem = service.LoadTriggerManagementSettings(company.Id);

                    AssertObjectsEqual(createdItem, laodedItem);

                    var settings = new TrnSearchSettingsV1();

                    settings.AddProperties(MdmProperty.EnabledTriggers);

                    TriggerManagementSettingsV1 expectedResult = new TriggerManagementSettingsV1()
                    {
                        EnabledTriggers = new List<string> { "TRNHPRTCFG" }
                    };

                    laodedItem = service.LoadTriggerManagementSettingsForApi(company.Id, settings).Data.ConvertTo<TriggerManagementSettingsV1>();

                    AssertObjectsEqual(expectedResult, laodedItem);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}