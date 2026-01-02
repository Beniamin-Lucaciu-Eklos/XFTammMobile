using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class WarehouseMeterV1ServiceTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_1G_GISM", MdmExternalSizeClassKind.SinglePhase, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_1G_GISS", MdmExternalSizeClassKind.ThreePhaseSemiDirect, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_1G_GIST", MdmExternalSizeClassKind.ThreePhase, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_2G_GEMIS", MdmExternalSizeClassKind.SinglePhase, MdmMeterCategoryForElectricServiceKind.Enel2G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_2G_GESIS", MdmExternalSizeClassKind.ThreePhaseSemiDirect, MdmMeterCategoryForElectricServiceKind.Enel2G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_2G_GETIS", MdmExternalSizeClassKind.ThreePhase, MdmMeterCategoryForElectricServiceKind.Enel2G)]
        [InlineData(MdmErpCode.Tamm, true, "ACTARIS", MdmExternalSizeClassKind.Gme, MdmMeterCategoryForElectricServiceKind.GME)]
        [InlineData(MdmErpCode.ErpTerranovaReti, false, "ENEL_1G_GIST", MdmExternalSizeClassKind.ThreePhase, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        public void CreateWarehouseMeterTest(string mdmErpCode, bool editEnabled, string hesProtolCode, MdmExternalSizeClassKind sizeClass, MdmMeterCategoryForElectricServiceKind meterCategory)
        {
            using (var uowPlugin = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            using (var uow = DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(uowPlugin))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "M_SCFG");
                    string idn = SampleORM.TestIDN;
                    var companyId = new SINFOKEY { IDN = idn }.GetId(uow.Context.Encryptor);
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    var repository = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var serviceSettings = new SwSettingV1Service(repository) { UnitOfWork = uow };
                    serviceSettings.CreateOrUpdate(company.Id, MdmSwSettingConstants.ParamCodeForErpMode, mdmErpCode);

                    Abstractions.V1.WarehouseMeters.WarehouseMeterV1 dto = new();

                    dto.Brand = "Brand1";
                    dto.CommunicationMode = MdmCommunicationModeForElectricService.GPRS.Wrap();
                    dto.CommunicationParameters = new Abstractions.V1.Devices.DeviceCommunicationParametersV1() { FirmwareVersion = "2.0" };

                    dto.Company = company;
                    dto.Digits = 5;
                    dto.ElectricMeterCategory = meterCategory.Wrap();

                    TammResourceV1EnumRepository reso = new TammResourceV1EnumRepository() { UnitOfWork = uow };
                    var HesProtocolResource = new TrnEnumArrayFilter<TammResourceSetKind>();
                    HesProtocolResource.Value.Add(TammResourceSetKind.HesProtocolCode);
                    var protocolList = reso.Search(MdmEnvironmentKind.SmartMetering, new Abstractions.V1.TammResources.TammResourceV1Filters() { Kind = HesProtocolResource }, new TrnSearchSettingsV1() { MaxItems = 1000 });
                    string hesProtocolSelected = protocolList.First(tt => tt.Value == hesProtolCode).Value;

                    dto.HesProtocol = new Tamm.Abstractions.V1.DeviceHesProtocols.DeviceHesProtocolV1() { Code = hesProtocolSelected };
                    dto.Kind = MdmMeterKind.SmartMeter.Wrap();
                    dto.MaximumSize = 10;
                    dto.MinimumSize = 50;
                    dto.Model = "Model Test";

                    var plugins = uowPlugin.HesPluginV1Service.LoadCompanyDefault(company.Id);
                    dto.Plugin = new HesPluginMainInfoV1() { Id = plugins.Id };
                    dto.RemoteReadingId = "RemoteId1";
                    dto.SerialNumber = "Serial Number";
                    dto.Service = MdmServiceKind.Electric.Wrap();
                    dto.DisableClockSynchronization = true;
                    dto.SizeClass = sizeClass.Wrap();
                    dto.Status = MdmDeviceStatusKind.Available.Wrap();

                    if (editEnabled)
                    {
                        Assert.Throws<TrnUnauthorizedResourceException>(() => uow.WarehouseMeterV1Service.Create(MdmServiceKind.Electric, dto));

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn, new List<MdmServiceKind>() { dto.Service.Value.Value });
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn, new List<MdmServiceKind>() { dto.Service.Value.Value });

                        var outcome = uow.WarehouseMeterV1Service.Create(MdmServiceKind.Electric, dto).Data;
                        Assert.Equal(editEnabled, outcome != null);

                        Assert.Equal(dto.DisableClockSynchronization, outcome.DisableClockSynchronization);
                        Assert.Equal(dto.HesProtocol.Code, outcome.HesProtocol.Code);
                        Assert.Equal(dto.SizeClass.Value, outcome.SizeClass.Value);
                        Assert.Equal(dto.ElectricMeterCategory.Value, outcome.ElectricMeterCategory.Value);
                    }
                    else
                    {
                        Assert.Throws<TrnDataOperationException>(() => uow.WarehouseMeterV1Service.Create(MdmServiceKind.Electric, dto));
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_1G_GISM", MdmExternalSizeClassKind.SinglePhase, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_1G_GISS", MdmExternalSizeClassKind.ThreePhaseSemiDirect, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_1G_GIST", MdmExternalSizeClassKind.ThreePhase, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_2G_GEMIS", MdmExternalSizeClassKind.SinglePhase, MdmMeterCategoryForElectricServiceKind.Enel2G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_2G_GESIS", MdmExternalSizeClassKind.ThreePhaseSemiDirect, MdmMeterCategoryForElectricServiceKind.Enel2G)]
        [InlineData(MdmErpCode.Tamm, true, "ENEL_2G_GETIS", MdmExternalSizeClassKind.ThreePhase, MdmMeterCategoryForElectricServiceKind.Enel2G)]
        [InlineData(MdmErpCode.Tamm, true, "ACTARIS", MdmExternalSizeClassKind.Gme, MdmMeterCategoryForElectricServiceKind.GME)]
        [InlineData(MdmErpCode.ErpTerranovaReti, false, "ENEL_1G_GIST", MdmExternalSizeClassKind.ThreePhase, MdmMeterCategoryForElectricServiceKind.Enel1G)]
        public void UpdateWarehouseMeterTest(string mdmErpCode, bool editEnabled, string hesProtolCode, MdmExternalSizeClassKind sizeClass, MdmMeterCategoryForElectricServiceKind meterCategory)
        {
            using (var uowPlugin = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            using (var uow = DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(uowPlugin))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "M_SCFG");
                    string idn = SampleORM.TestIDN;
                    var companyId = new SINFOKEY { IDN = idn }.GetId(uow.Context.Encryptor);
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    MdmServiceKind service = MdmServiceKind.Electric;
                    MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn, new List<MdmServiceKind>() { service });
                    MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn, new List<MdmServiceKind>() { service });

                    //Temporary I enable ErpMode Tamm
                    var repository = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var serviceSettings = new SwSettingV1Service(repository) { UnitOfWork = uow };
                    serviceSettings.CreateOrUpdate(company.Id, MdmSwSettingConstants.ParamCodeForErpMode, MdmErpCode.Tamm);

                    Abstractions.V1.WarehouseMeters.WarehouseMeterV1 dto = new();
                    string createdSerialNumber = "Serial Number";
                    string createdHesProtcol = "CEWE";
                    //Section Create
                    {
                        dto.Brand = "Brand1";
                        dto.CommunicationMode = MdmCommunicationModeForElectricService.GPRS.Wrap();
                        dto.CommunicationParameters = new Abstractions.V1.Devices.DeviceCommunicationParametersV1() { FirmwareVersion = "2.0" };
                        dto.Company = company;
                        dto.Digits = 5;
                        dto.ElectricMeterCategory = MdmMeterCategoryForElectricServiceKind.GME.Wrap();
                        TammResourceV1EnumRepository reso = new TammResourceV1EnumRepository() { UnitOfWork = uow };
                        var HesProtocolResource = new TrnEnumArrayFilter<TammResourceSetKind>();
                        HesProtocolResource.Value.Add(TammResourceSetKind.HesProtocolCode);
                        var protocolList = reso.Search(MdmEnvironmentKind.SmartMetering, new Abstractions.V1.TammResources.TammResourceV1Filters() { Kind = HesProtocolResource }, new TrnSearchSettingsV1() { MaxItems = 1000 });
                        string hesProtocolSelected = protocolList.First(tt => tt.Value == hesProtolCode).Value;

                        dto.HesProtocol = new Tamm.Abstractions.V1.DeviceHesProtocols.DeviceHesProtocolV1() { Code = createdHesProtcol };
                        dto.Kind = MdmMeterKind.SmartMeter.Wrap();
                        dto.MaximumSize = 10;
                        dto.MinimumSize = 50;
                        dto.Model = "Model Test";
                        var plugins = uowPlugin.HesPluginV1Service.LoadCompanyDefault(company.Id);
                        dto.Plugin = new HesPluginMainInfoV1() { Id = plugins.Id };
                        dto.RemoteReadingId = "RemoteId1";
                        dto.SerialNumber = createdSerialNumber;
                        dto.Service = service.Wrap();
                        dto.DisableClockSynchronization = true;
                        dto.SizeClass = MdmExternalSizeClassKind.Gme.Wrap();
                        dto.Status = MdmDeviceStatusKind.Available.Wrap();

                        dto = uow.WarehouseMeterV1Service.Create(service, dto).Data;
                    }

                    serviceSettings.CreateOrUpdate(company.Id, MdmSwSettingConstants.ParamCodeForErpMode, mdmErpCode);

                    //Section Update

                    dto.HesProtocol = new Tamm.Abstractions.V1.DeviceHesProtocols.DeviceHesProtocolV1() { Code = hesProtolCode };
                    dto.SizeClass = sizeClass.Wrap();
                    dto.ElectricMeterCategory = meterCategory.Wrap();
                    dto.SerialNumber = "Serial Number Edited";

                    var outcomeUpdate = uow.WarehouseMeterV1Service.Update(service, dto).Data;

                    if (editEnabled)
                    {
                        Assert.Equal(hesProtolCode, outcomeUpdate.HesProtocol.Code);
                        Assert.Equal(dto.SerialNumber, outcomeUpdate.SerialNumber);
                        Assert.Equal(sizeClass, outcomeUpdate.SizeClass.Value);
                        Assert.Equal(meterCategory, outcomeUpdate.ElectricMeterCategory.Value);
                        Assert.Equal(dto.DisableClockSynchronization, outcomeUpdate.DisableClockSynchronization);
                        Assert.Equal(dto.HesProtocol.Code, outcomeUpdate.HesProtocol.Code);
                        Assert.Equal(dto.SizeClass.Value, outcomeUpdate.SizeClass.Value);
                        Assert.Equal(dto.ElectricMeterCategory.Value, outcomeUpdate.ElectricMeterCategory.Value);
                    }
                    else
                    {
                        Assert.Equal(createdHesProtcol, outcomeUpdate.HesProtocol.Code);
                        Assert.Equal(createdSerialNumber, outcomeUpdate.SerialNumber);
                        Assert.Equal(MdmExternalSizeClassKind.Gme, outcomeUpdate.SizeClass.Value);
                        Assert.Equal(MdmMeterCategoryForElectricServiceKind.GME, outcomeUpdate.ElectricMeterCategory.Value);
                    }

                    try
                    {
                        Assert.True(uow.WarehouseMeterV1Service.Delete(MdmServiceKind.Electric, dto.Id).Data == 1);
                    }
                    catch (TrnDataOperationException ex)
                    {
                        _ = ex;
                        Assert.False(editEnabled);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void ReportingTriggerErrorDescription()
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_TRIG", "M_TRIGH", "MSE");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var errorDescription = "test error description";

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        qb.Append("insert into M_TRIG (IDN, KSRC, TSRC, TYPT, TACT, DTT, FST) values (@IDN, @KSRC, @TSRC, @TYPT, @TACT, @DTT, @FST)");
                        qb.AddParam("IDN", SampleORM.SampleIDN);
                        qb.AddParam("KSRC", mse.KSE);
                        qb.AddParam("TSRC", "MSE");
                        qb.AddParam("TYPT", MdmEventTriggerType.DeviceConfiguration);
                        qb.AddParam("TACT", MdmEventTriggerAction.TrnMasterfilesDeviceUpdate);
                        qb.AddParam("DTT", DateTime.Now.ToString("yyyyMMddHHmmss"));
                        qb.AddParam("FST", MdmEventTriggerStatus.New);
                        int rowsAffected = qb.Execute();
                        Assert.Equal(1, rowsAffected);

                        qb.Append("insert into M_TRIGH (ID, IDN, KSRC, TSRC, TYPT, TACT, DTT, FST, FSTD, DTP) values (@ID, @IDN, @KSRC, @TSRC, @TYPT, @TACT, @DTT, @FST, @FSTD, @DTP)");
                        qb.AddParam("ID", 12345);
                        qb.AddParam("IDN", SampleORM.SampleIDN);
                        qb.AddParam("KSRC", mse.KSE);
                        qb.AddParam("TSRC", "MSE");
                        qb.AddParam("TYPT", MdmEventTriggerType.DeviceConfiguration);
                        qb.AddParam("TACT", MdmEventTriggerAction.TrnMasterfilesDeviceCreate);
                        qb.AddParam("DTT", DateTime.Now.ToString("yyyyMMddHHmmss"));
                        qb.AddParam("FST", MdmEventTriggerStatus.Error);
                        qb.AddParam("FSTD", errorDescription);
                        qb.AddParam("DTP", DateTime.Now.ToString("yyyyMMddHHmmss"));
                        rowsAffected = qb.Execute();
                        Assert.Equal(1, rowsAffected);

                        var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        var service = new EventTriggerV1Service(repoTrigger)
                        { UnitOfWork = uow };

                        var companyId = (new SINFOKEY() { IDN = SampleORM.SampleIDN }).GetId(uow.Encryptor);
                        var filters = new TriggerV1Filters()
                        {
                            CompanyId = new TrnStringArrayFilter(companyId) { Mode = TrnFilterMode.Equal },
                            Source = new TrnStringArrayFilter("MSE") { Mode = TrnFilterMode.Equal },
                            DeviceSerialNumber = new TrnStringArrayFilter(sampleMse.CODMSE)
                        };

                        uow.Context.User.CompanyIdItems.Clear();
                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var outcome = service.SearchForApi(filters, new WebApi.Query.V1.TrnSearchSettingsV1());

                        Assert.NotNull(outcome);
                        Assert.Equal(2, outcome.Data.Count);

                        TrnDto trigDto, trighDto;
                        var actionCode = (string)outcome.Data[0]["actionCode"];
                        if (actionCode == MdmEventTriggerAction.TrnMasterfilesDeviceUpdate)
                        {
                            trigDto = outcome.Data[0];
                            trighDto = outcome.Data[1];
                        }
                        else
                        {
                            trigDto = outcome.Data[1];
                            trighDto = outcome.Data[0];
                        }

                        var trigActionCode = (string)trigDto["actionCode"];
                        Assert.Equal(MdmEventTriggerAction.TrnMasterfilesDeviceUpdate, trigActionCode);
                        var trigErrorMessage = (string)trigDto["errorMessage"];
                        Assert.True(trigErrorMessage.IsNullOrEmpty());

                        var trighActionCode = (string)trighDto["actionCode"];
                        Assert.Equal(MdmEventTriggerAction.TrnMasterfilesDeviceCreate, trighActionCode);
                        var trighErrorMessage = (string)trighDto["errorMessage"];
                        Assert.Equal(errorDescription, trighErrorMessage);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}