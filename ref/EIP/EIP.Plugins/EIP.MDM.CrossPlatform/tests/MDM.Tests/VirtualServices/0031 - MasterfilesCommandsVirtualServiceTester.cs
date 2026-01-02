using NSubstitute;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.IBM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Zecca;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.IBM;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Zecca;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.FORN;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class MasterfilesCommandsVirtualServiceTester : MdmNonParallelTester
    {
        public Func<DateTime?, DateTime, bool> CompareToSecond = new Func<DateTime?, DateTime, bool>((x, y) => y.Year == x?.Year && y.Month == x?.Month && y.Day == x?.Day && y.Hour == x?.Hour && y.Minute == x?.Minute && y.Second == x?.Second);
        public Func<DateTime?, DateTime, bool> CompareToDay = new Func<DateTime?, DateTime, bool>((x, y) => y.Year == x?.Year && y.Month == x?.Month && y.Day == x?.Day);

        public static IEnumerable<object[]> GetTriggerTestData_1_2_3()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, false, MdmEventTriggerAction.EnelMasterfileDeviceCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, true, MdmEventTriggerAction.EnelMasterfileDeviceCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, true, MdmEventTriggerAction.EnelMasterfileDeviceUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, true, MdmEventTriggerAction.EnelMasterfileDeviceDelete, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.Zecca, false, MdmEventTriggerAction.EnelMasterfileDeviceCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, true, MdmEventTriggerAction.EnelMasterfileDeviceCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, true, MdmEventTriggerAction.EnelMasterfileDeviceUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, true, MdmEventTriggerAction.EnelMasterfileDeviceDelete, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.IBM, false, MdmEventTriggerAction.EnelMasterfileDeviceCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, true, MdmEventTriggerAction.EnelMasterfileDeviceCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, true, MdmEventTriggerAction.EnelMasterfileDeviceUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, true, MdmEventTriggerAction.EnelMasterfileDeviceDelete, CancellationToken.None };
        }

        [Theory(DisplayName = "0031 - #1, #2, #3: Trigger actions to create, update and delete devices on Hes"), MemberData(nameof(GetTriggerTestData_1_2_3))]
        public async Task TestWarehouseDevicesSynchronization_1_2_3Async(MdmHesPluginKind pluginKind, bool createUte, string triggerAction, CancellationToken cancellationToken)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var context = TestContext;
                using (IMdmUnitOfWork uow = 
                    pluginKind == MdmHesPluginKind.Atlantica ? 
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) : 
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) : 
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD", "M_PLG", "M_PLGMSE");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem :
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        var nElements = 10;
                        var mses = new List<MSE>();
                        for (int nMse = 0; nMse < nElements; nMse++)
                        {
                            var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                            sampleMse.CODMSE = $"{nMse}";
                            sampleMse.PRT = "11";
                            sampleMse.IDTLT = null;
                            var mse = MSEDB.Create(sampleMse, uow);
                            mses.Add(mse);

                            if (nMse % 2 == 0)
                            {
                                SampleORM.CreateSampleM_PLGMSE(mplg, uow, sinfo.IDN, mse.KSE);
                            }
                        }

                        var utes = new List<UTE>();
                        if (createUte)
                        {
                            for (int nUte = 0; nUte < nElements; nUte++)
                            {
                                var uteToCreate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, codute: $"999{nUte}");
                                UTE ute = UTEDB.Create(uteToCreate, uow);
                                utes.Add(ute);
                                var sampleMmu = SampleORM.CreateSampleMMU(ute, mses[nUte], uow);
                            }
                        }

                        var now = DateTime.Now;
                        string codute;
                        var trigs = new List<M_TRIG>();
                        for (int nMse = 0; nMse < nElements; nMse++)
                        {
                            if (createUte)
                                codute = utes[nMse].CODUTE;
                            else
                                codute = null;

                            var dat = new InternalTriggerMainInfo()
                            {
                                WarehouseDeviceId = mses[nMse].GetId(uow.Encryptor),
                                ServiceKind = mses[nMse].KS,
                                SupplyPointCode = codute,
                                RemoteReadingId = $"{nMse}",
                                HesProtocolCode = "11",
                                InstallationDate = now.AddDays(-1 * nMse),
                                SerialNumber = $"{nMse}",
                                DeviceStatus = MdmDeviceStatusKind.Installed
                            };
                            var trig = new M_TRIG()
                            {
                                IDN = SampleORM.SampleIDN,
                                KSRC = mses[nMse].KSE,
                                TSRC = nameof(MSE),
                                DTT = now.AddMinutes(-10),
                                TACT = triggerAction,
                                TYPT = MdmEventTriggerType.DeviceInstallation,
                                DAT = dat.SerializeAsJson(uow.Context),
                                FST = MdmEventTriggerStatus.New,
                                FSTD = null
                            };
                            trigs.Add(trig);
                        }
                        M_TRIGDB.BulkInsert(trigs, uow);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        qb.AppendSelectQuery<M_TRIG>();
                        var finalTrigs = qb.Search<M_TRIG>();
                        Assert.Empty(finalTrigs);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var finalTrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(nElements, finalTrighs.Count);

                        qb.AppendSelectQuery<M_SCMD>();
                        var scmds = qb.Search<M_SCMD>();
                        Assert.Equal(nElements, scmds.Count);

                        string expectedDKey = null;
                        string expectedCmdCode = null;

                        switch (triggerAction)
                        {
                            case MdmEventTriggerAction.EnelMasterfileDeviceCreate:
                                expectedCmdCode = MdmCommandCode.AddDeviceToHes;
                                break;
                            case MdmEventTriggerAction.EnelMasterfileDeviceUpdate:
                                expectedCmdCode = MdmCommandCode.UpdateDeviceToHes;
                                break;
                            case MdmEventTriggerAction.EnelMasterfileDeviceDelete:
                                expectedCmdCode = MdmCommandCode.RemoveDeviceFromHes;
                                break;
                            default:
                                expectedDKey = null;
                                expectedCmdCode = null;
                                break;
                        }

                        if (expectedCmdCode != null)
                            expectedDKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode);

                        foreach (var trig in trigs)
                        {
                            Assert.True(finalTrighs.Exists(th => th.IDN == trig.IDN && th.KSRC == trig.KSRC && th.TSRC == trig.TSRC && th.TACT == triggerAction && th.DAT == trig.DAT));

                            var trigDat = trig.DAT.DeserializeJson<InternalTriggerMainInfo>(uow.Context);

                            var cmds = scmds.Where(c => c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && (!createUte || c.CODUTE == trigDat.SupplyPointCode));
                            if (!createUte)
                            {
                                cmds = cmds.Where(c =>
                                {
                                    var cReq = c.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                    return cReq.TargetExternalId == trigDat.SerialNumber;
                                });
                            }
                            Assert.Single(cmds);
                            var cmd = cmds.First();

                            Assert.True(cmd.DTS < cmd.DTE);

                            var cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                            Assert.Equal((new SINFOKEY() { IDN = trig.IDN }).GetId(uow.Encryptor), cmdReq.CompanyId);
                            Assert.Equal(trigDat.SerialNumber, cmdReq.TargetExternalId);
                            Assert.Equal(expectedCmdCode, cmdReq.Code);
                            Assert.Equal(MdmServiceKind.Electric, cmdReq.Service);
                            Assert.True(Math.Abs((cmdReq.StartDate - cmd.DTS).Value.TotalSeconds) < 5);
                            Assert.True(Math.Abs((cmdReq.DueDate - cmd.DTE).Value.TotalSeconds) < 5);
                            Assert.Equal(MdmConstants.MdmOperatorDescription, cmdReq.OperatorDescription);
                            Assert.Equal(MdmErpCode.Tamm, cmdReq.ErpCode);
                            Assert.Equal(MdmStandAloneCommandCreationStrategy.Default, cmdReq.CreationStrategy);

                            switch (triggerAction)
                            {
                                case MdmEventTriggerAction.EnelMasterfileDeviceCreate:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<AddDeviceToHesElectricCommandContentV1>(uow.Context);
                                        Assert.Equal(trigDat.DeviceStatus, cmdDat.DeviceStatusKind);
                                    }
                                    break;
                                case MdmEventTriggerAction.EnelMasterfileDeviceUpdate:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<UpdateDeviceToHesElectricCommandContentV1>(uow.Context);
                                        Assert.Equal(trigDat.DeviceStatus, cmdDat.DeviceStatusKind);
                                    }
                                    break;
                                case MdmEventTriggerAction.EnelMasterfileDeviceDelete:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<RemoveDeviceFromHesElectricCommandContentV1>(uow.Context);
                                        Assert.NotNull(cmdDat);
                                    }
                                    break;
                                default:
                                    expectedDKey = null;
                                    break;
                            }
                        }

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public static IEnumerable<object[]> GetTriggerTestData_4_5_6()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileSupplyPointCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileSupplyPointDelete, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileSupplyPointCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileSupplyPointDelete, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileSupplyPointCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileSupplyPointDelete, CancellationToken.None };
        }

        [Theory(DisplayName = "0031 - #4, #5, #6: Trigger actions to create, update and delete supply points on Hes"), MemberData(nameof(GetTriggerTestData_4_5_6))]
        public async Task TestWarehouseDevicesSynchronization_4_5_6Async(MdmHesPluginKind pluginKind, string triggerAction, CancellationToken cancellationToken)
        {
            Func<int, MdmPhysicalDeliveryPointsCategory> getCategory = (n) =>
            (n % 11) switch
                {
                    0 => MdmPhysicalDeliveryPointsCategory.ElectricVirtualOutput,
                    1 => MdmPhysicalDeliveryPointsCategory.ElectricExchange,
                    2 => MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                    3 => MdmPhysicalDeliveryPointsCategory.ElectricInputInterconnection,
                    4 => MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
                    5 => MdmPhysicalDeliveryPointsCategory.ElectricOutputInterconnection,
                    6 => MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasureInput,
                    7 => MdmPhysicalDeliveryPointsCategory.ElectricProduction,
                    8 => MdmPhysicalDeliveryPointsCategory.ElectricChargingStation,
                    9 => MdmPhysicalDeliveryPointsCategory.ElectricSDAAbsorption,
                    10 => MdmPhysicalDeliveryPointsCategory.ElectricSDARelease,
                    _ => MdmPhysicalDeliveryPointsCategory.ElectricVirtualOutput
                };

            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ?
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        var nElements = 10;

                        var utes = new List<UTE>();
                        for (int nUte = 0; nUte < nElements; nUte++)
                        {
                            var uteToCreate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, codute: $"999{nUte}");
                            UTE ute = UTEDB.Create(uteToCreate, uow);
                            utes.Add(ute);
                        }

                        var now = DateTime.Now;
                        string codute;
                        var trigs = new List<M_TRIG>();
                        for (int nUte = 0; nUte < nElements; nUte++)
                        {
                            var ute = utes[nUte];
                            codute = ute.CODUTE;
                            var dat = new InternalSupplyPointConfigurationTriggerInfo()
                            {
                                Id = (new UTEKEY() { IDN = ute.IDN, KUT = ute.KUT }).GetId(uow.Encryptor),
                                Service = MdmServiceKind.Electric,
                                OldCode = "oldCode",
                                Code = codute,
                                OldMunicipality = "OldMunicipality",
                                Municipality = $"Municipality-{nUte}",
                                OldStreet = "OldStreet",
                                Street = $"Street-{nUte}",
                                OldStreetNumber = 9191919,
                                StreetNumber = 1000 + nUte,
                                OldStreetNumberExtension = "OldStreetNumberExtension",
                                StreetNumberExtension = $"StreetNumberExtension-{nUte}",
                                OldPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.WaterProcess,
                                PhysicalDeliveryPointsCategory = getCategory(nUte),
                                OldSupplyPointGroup = "OldSupplyPointGroup",
                                SupplyPointGroup = $"Group-{nUte}",
                                LineExternalId = "LineID",
                            };

                            var trig = new M_TRIG()
                            {
                                IDN = SampleORM.SampleIDN,
                                KSRC = ute.KUT,
                                TSRC = nameof(UTE),
                                DTT = now.AddMinutes(-10),
                                TACT = triggerAction,
                                TYPT = MdmEventTriggerType.SupplyPointChange,
                                DAT = dat.SerializeAsJson(uow.Context),
                                FST = MdmEventTriggerStatus.New,
                                FSTD = null
                            };
                            trigs.Add(trig);
                        }
                        M_TRIGDB.BulkInsert(trigs, uow);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        qb.AppendSelectQuery<M_TRIG>();
                        var finalTrigs = qb.Search<M_TRIG>();
                        Assert.Empty(finalTrigs);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var finalTrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(nElements, finalTrighs.Count);

                        qb.AppendSelectQuery<M_SCMD>();
                        var scmds = qb.Search<M_SCMD>();
                        Assert.Equal(nElements, scmds.Count);

                        string expectedDKey = null;
                        string expectedCmdCode = null;

                        switch (triggerAction)
                        {
                            case MdmEventTriggerAction.ExtMasterfileSupplyPointCreate:
                                expectedCmdCode = MdmCommandCode.AddSupplyPointToHes;
                                break;
                            case MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate:
                                expectedCmdCode = MdmCommandCode.UpdateSupplyPointToHes;
                                break;
                            case MdmEventTriggerAction.ExtMasterfileSupplyPointDelete:
                                expectedCmdCode = MdmCommandCode.RemoveSupplyPointFromHes;
                                break;
                            default:
                                expectedCmdCode = null;
                                break;
                        }
                        if (expectedCmdCode != null)
                            expectedDKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode);

                        foreach (var trig in trigs)
                        {
                            Assert.True(finalTrighs.Exists(th => th.IDN == trig.IDN && th.KSRC == trig.KSRC && th.TSRC == trig.TSRC && th.TACT == triggerAction && th.DAT == trig.DAT));

                            var trigDat = trig.DAT.DeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);

                            var cmds = scmds.Where(c => c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE == trigDat.Code);
                            Assert.Single(cmds);
                            var cmd = cmds.First();

                            Assert.True(cmd.DTS < cmd.DTE);

                            var cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                            Assert.Equal((new SINFOKEY() { IDN = trig.IDN }).GetId(uow.Encryptor), cmdReq.CompanyId);
                            Assert.Equal(trigDat.Code, cmdReq.TargetExternalId);
                            Assert.Equal(expectedCmdCode, cmdReq.Code);
                            Assert.Equal(MdmServiceKind.Electric, cmdReq.Service);
                            Assert.True(Math.Abs((cmdReq.StartDate - cmd.DTS.Value).Value.TotalSeconds) < 5);
                            Assert.True(Math.Abs((cmdReq.DueDate - cmd.DTE).Value.TotalSeconds) < 5);
                            Assert.Equal(MdmConstants.MdmOperatorDescription, cmdReq.OperatorDescription);
                            Assert.Equal(MdmErpCode.Tamm, cmdReq.ErpCode);
                            Assert.Equal(MdmStandAloneCommandCreationStrategy.Default, cmdReq.CreationStrategy);

                            switch (triggerAction)
                            {
                                case MdmEventTriggerAction.ExtMasterfileSupplyPointCreate:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<AddSupplyPointToHesCommandContentV1>(uow.Context);
                                        Assert.Equal(trigDat.PhysicalDeliveryPointsCategory, cmdDat.PhysicalDeliveryPointsCategory);
                                        Assert.Equal(trigDat.SupplyPointGroup, cmdDat.SupplyPointGroup);
                                        Assert.Equal($"{trigDat.Street} {trigDat.StreetNumber} {trigDat.StreetNumberExtension}", cmdDat.PositionAddress);
                                        Assert.Equal(trigDat.Municipality, cmdDat.PositionMunicipality);
                                    }
                                    break;
                                case MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<UpdateSupplyPointToHesCommandContentV1>(uow.Context);
                                        Assert.Equal(trigDat.PhysicalDeliveryPointsCategory, cmdDat.PhysicalDeliveryPointsCategory);
                                        Assert.Equal(trigDat.SupplyPointGroup, cmdDat.SupplyPointGroup);
                                        Assert.Equal($"{trigDat.Street} {trigDat.StreetNumber} {trigDat.StreetNumberExtension}", cmdDat.PositionAddress);
                                        Assert.Equal(trigDat.Municipality, cmdDat.PositionMunicipality);
                                    }
                                    break;
                                case MdmEventTriggerAction.ExtMasterfileSupplyPointDelete:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<RemoveSupplyPointFromHesCommandContentV1>(uow.Context);
                                        Assert.NotNull(cmdDat);
                                    }
                                    break;
                                default:
                                    expectedDKey = null;
                                    break;
                            }
                        }

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public static IEnumerable<object[]> GetTriggerTestData_7_8_9_10()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute, true, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute, true, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute, true, CancellationToken.None };
        }

        [Theory(DisplayName = "0031 - #7, #8, #9, #10: Trigger actions to create, update, delete and substitute devices to supply points on Hes"), MemberData(nameof(GetTriggerTestData_7_8_9_10))]
        public async Task TestWarehouseDevicesSynchronization_7_8_9_10Async(MdmHesPluginKind pluginKind, string triggerAction, bool mixedPlugins, CancellationToken cancellationToken)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ?
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD", "M_PLG", "M_PLGMSE");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplgExt = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplgExt = SampleORM.CreateSampleM_PLG(uow, mplgExt);

                        var mplgTerranova = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, false);
                        mplgTerranova = SampleORM.CreateSampleM_PLG(uow, mplgTerranova);

                        string triggerType;

                        string expectedDKey, expectedDKey1, expectedDKey2, expectedCmdCode, expectedCmdCode1, expectedCmdCode2;
                        expectedDKey1 = expectedDKey2 = null;
                        expectedCmdCode1 = expectedCmdCode2 = null;
                        switch (triggerAction)
                        {
                            case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation:
                                expectedCmdCode = MdmCommandCode.AddDeviceToSupplyPointLinkToHes;
                                expectedDKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode);
                                triggerType = MdmEventTriggerType.DeviceInstallation;
                                break;
                            case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate:
                                expectedCmdCode = MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes;
                                expectedDKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode);
                                triggerType = MdmEventTriggerType.DeviceConfiguration;
                                break;
                            case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove:
                                expectedCmdCode = MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes;
                                expectedDKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode);
                                triggerType = MdmEventTriggerType.DeviceRemoval;
                                break;
                            case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute:
                                expectedDKey = null;
                                expectedCmdCode = null;
                                triggerType = MdmEventTriggerType.DeviceInstallation;
                                expectedCmdCode1 = MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes;
                                expectedCmdCode2 = MdmCommandCode.AddDeviceToSupplyPointLinkToHes;
                                expectedDKey1 = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode1);
                                expectedDKey2 = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode2);
                                break;
                            default:
                                expectedDKey = null;
                                expectedCmdCode = null;
                                triggerType = null;
                                break;
                        }

                        var nElements = 10;
                        var mses = new List<MSE>();
                        for (int nMse = 0; nMse < nElements; nMse++)
                        {
                            var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                            sampleMse.CODMSE = $"{nMse}";
                            sampleMse.PRT = "11";
                            sampleMse.IDTLT = null;
                            var mse = MSEDB.Create(sampleMse, uow);
                            mses.Add(mse);

                            if (triggerAction == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute)
                            {
                                if (mixedPlugins)
                                {
                                    if (nMse % 2 == 0)
                                        SampleORM.CreateSampleM_PLGMSE(mplgTerranova, uow, sinfo.IDN, mse.KSE);
                                    else
                                        SampleORM.CreateSampleM_PLGMSE(mplgExt, uow, sinfo.IDN, mse.KSE);
                                }
                                else
                                {
                                    SampleORM.CreateSampleM_PLGMSE(mplgExt, uow, sinfo.IDN, mse.KSE);
                                }
                            }
                        }

                        var utes = new List<UTE>();
                        for (int nUte = 0; nUte < nElements; nUte++)
                        {
                            var uteToCreate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, codute: $"999{nUte}");
                            UTE ute = UTEDB.Create(uteToCreate, uow);
                            utes.Add(ute);
                            var sampleMmu = SampleORM.CreateSampleMMU(ute, mses[nUte], uow);
                        }

                        var now = DateTime.Now;
                        string codute;
                        var trigs = new List<M_TRIG>();
                        for (int nMse = 0; nMse < nElements; nMse++)
                        {
                            codute = utes[nMse].CODUTE;

                            string jsonTrigDat;
                            if (triggerAction == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove)
                            {
                                var dat = new InternalDeviceRemovalTriggerInfo()
                                {
                                    WarehouseDeviceId = mses[nMse].GetId(uow.Encryptor),
                                    ServiceKind = mses[nMse].KS,
                                    SupplyPointCode = codute,
                                    RemoteReadingId = $"{nMse}",
                                    HesProtocolCode = "11",
                                    InstallationDate = now.AddDays(-1 * (nMse + 1)),
                                    RemovalDate = now.AddDays(-1 * nMse),
                                    SerialNumber = $"{nMse}",
                                    DeviceStatus = MdmDeviceStatusKind.Installed
                                };
                                jsonTrigDat = dat.SerializeAsJson(uow.Context);
                            }
                            else if (triggerAction == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute)
                            {
                                var nMseRemoved = nMse;
                                var nMseInstalled = nMse > 0 ? nMse - 1 : nMse;
                                var dat = new InternalDeviceSubstitutionTriggerInfo()
                                {
                                    RemovalInfo = new InternalDeviceRemovalTriggerInfo()
                                    {
                                        WarehouseDeviceId = mses[nMseRemoved].GetId(uow.Encryptor),
                                        ServiceKind = mses[nMseRemoved].KS,
                                        SupplyPointCode = codute,
                                        RemoteReadingId = $"{nMseRemoved}",
                                        HesProtocolCode = "11",
                                        InstallationDate = now.AddDays(-1 * (nMseRemoved + 1)),
                                        RemovalDate = now.AddDays(-1 * nMseRemoved),
                                        SerialNumber = $"{nMseRemoved}-a",
                                        DeviceStatus = MdmDeviceStatusKind.Removed
                                    },
                                    InstallationInfo = new InternalDeviceInstallationTriggerInfo()
                                    {
                                        WarehouseDeviceId = mses[nMseInstalled].GetId(uow.Encryptor),
                                        ServiceKind = mses[nMseInstalled].KS,
                                        SupplyPointCode = codute,
                                        RemoteReadingId = $"{nMseInstalled}",
                                        HesProtocolCode = "11",
                                        InstallationDate = now.AddDays(-1 * nMseInstalled).AddHours(3),
                                        SerialNumber = $"{nMseInstalled}-b",
                                        DeviceStatus = MdmDeviceStatusKind.Installed
                                    },
                                    RemovalSupplyPointDeviceId = mses[nMseRemoved].GetId(uow.Encryptor)
                                };
                                jsonTrigDat = dat.SerializeAsJson(uow.Context);
                            }
                            else
                            {
                                var dat = new InternalTriggerMainInfo()
                                {
                                    WarehouseDeviceId = mses[nMse].GetId(uow.Encryptor),
                                    ServiceKind = mses[nMse].KS,
                                    SupplyPointCode = codute,
                                    RemoteReadingId = $"{nMse}",
                                    HesProtocolCode = "11",
                                    InstallationDate = now.AddDays(-1 * nMse),
                                    SerialNumber = $"{nMse}",
                                    DeviceStatus = MdmDeviceStatusKind.Installed
                                };
                                jsonTrigDat = dat.SerializeAsJson(uow.Context);
                            }

                            var trig = new M_TRIG()
                            {
                                IDN = SampleORM.SampleIDN,
                                KSRC = mses[nMse].KSE,
                                TSRC = nameof(MSE),
                                DTT = now.AddMinutes(-10),
                                TACT = triggerAction,
                                TYPT = triggerType,
                                DAT = jsonTrigDat,
                                FST = MdmEventTriggerStatus.New,
                                FSTD = null
                            };
                            trigs.Add(trig);
                        }
                        M_TRIGDB.BulkInsert(trigs, uow);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        qb.AppendSelectQuery<M_TRIG>();
                        var finalTrigs = qb.Search<M_TRIG>();
                        if (mixedPlugins)
                            Assert.Single(finalTrigs); // skipped substitution from device 0 to device 0 (same device Terranova)
                        else
                            Assert.Empty(finalTrigs);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var finalTrighs = qb.Search<M_TRIGH>();
                        if (mixedPlugins)
                            Assert.Equal(nElements - 1, finalTrighs.Count);
                        else
                            Assert.Equal(nElements, finalTrighs.Count);

                        qb.AppendSelectQuery<M_SCMD>();
                        var scmds = qb.Search<M_SCMD>();
                        if (mixedPlugins)
                            Assert.Equal(nElements - 1, scmds.Count);
                        else
                            Assert.Equal(nElements * (triggerAction == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute ? 2 : 1), scmds.Count);

                        foreach (var trig in trigs)
                        {
                            if (triggerAction == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute && mixedPlugins && trig.KSRC == mses[0].KSE)
                                continue;
                                
                            Assert.True(finalTrighs.Exists(th => th.IDN == trig.IDN && th.KSRC == trig.KSRC && th.TSRC == trig.TSRC && th.TACT == triggerAction && th.DAT == trig.DAT));

                            InternalTriggerMainInfo trigDat = null;
                            InternalDeviceSubstitutionTriggerInfo trigSubstDat = null;

                            IEnumerable<M_SCMD> cmds;
                            M_SCMD cmd = null;
                            M_SCMD cmd1 = null;
                            M_SCMD cmd2 = null;
                            if (triggerAction == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute)
                            {
                                trigSubstDat = trig.DAT.DeserializeJson<InternalDeviceSubstitutionTriggerInfo>(uow.Context);

                                if (mixedPlugins)
                                {
                                    if (int.Parse(trig.KSRC, System.Globalization.NumberStyles.HexNumber) % 2 == 0)
                                    {
                                        cmds = scmds.Where(c => c.IDN == trig.IDN && c.DKEY == expectedDKey1 && c.SRC == MdmErpCode.Tamm && c.CODUTE == trigSubstDat.RemovalInfo.SupplyPointCode);
                                        Assert.Single(cmds);
                                        cmd1 = cmds.First();

                                        cmds = new List<M_SCMD>() { cmd1 };
                                    }
                                    else
                                    {
                                        cmds = scmds.Where(c => c.IDN == trig.IDN && c.DKEY == expectedDKey2 && c.SRC == MdmErpCode.Tamm && c.CODUTE == trigSubstDat.InstallationInfo.SupplyPointCode);
                                        Assert.Single(cmds);
                                        cmd2 = cmds.First();

                                        cmds = new List<M_SCMD>() { cmd2 };
                                    }
                                }
                                else
                                {
                                    cmds = scmds.Where(c => c.IDN == trig.IDN && c.DKEY == expectedDKey1 && c.SRC == MdmErpCode.Tamm && c.CODUTE == trigSubstDat.RemovalInfo.SupplyPointCode);
                                    Assert.Single(cmds);
                                    cmd1 = cmds.First();

                                    cmds = scmds.Where(c => c.IDN == trig.IDN && c.DKEY == expectedDKey2 && c.SRC == MdmErpCode.Tamm && c.CODUTE == trigSubstDat.InstallationInfo.SupplyPointCode);
                                    Assert.Single(cmds);
                                    cmd2 = cmds.First();

                                    cmds = new List<M_SCMD>() { cmd1, cmd2 };
                                }
                            }
                            else
                            {
                                trigDat = trig.DAT.DeserializeJson<InternalTriggerMainInfo>(uow.Context);

                                cmds = scmds.Where(c => c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE == trigDat.SupplyPointCode);
                                Assert.Single(cmds);
                                cmd = cmds.First();
                            }

                            foreach (var currCmd in cmds)
                            {
                                Assert.True(currCmd.DTS < currCmd.DTE);

                                var cmdReq = currCmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                Assert.Equal((new SINFOKEY() { IDN = trig.IDN }).GetId(uow.Encryptor), cmdReq.CompanyId);

                                if (currCmd.DKEY == expectedDKey)
                                {
                                    Assert.Equal(trigDat?.SerialNumber ?? trigDat.SerialNumber, cmdReq.TargetExternalId);
                                    Assert.Equal(expectedCmdCode, cmdReq.Code);
                                }
                                else if (currCmd.DKEY == expectedDKey1)
                                {
                                    Assert.Equal(trigDat?.SerialNumber ?? trigSubstDat.RemovalInfo.SerialNumber, cmdReq.TargetExternalId);
                                    Assert.Equal(expectedCmdCode1, cmdReq.Code);
                                }
                                else if (currCmd.DKEY == expectedDKey2)
                                {
                                    Assert.Equal(trigDat?.SerialNumber ?? trigSubstDat.InstallationInfo.SerialNumber, cmdReq.TargetExternalId);
                                    Assert.Equal(expectedCmdCode2, cmdReq.Code);
                                }

                                Assert.Equal(MdmServiceKind.Electric, cmdReq.Service);
                                Assert.True(Math.Abs((cmdReq.StartDate - currCmd.DTS).Value.TotalSeconds) < 5);
                                Assert.True(Math.Abs((cmdReq.DueDate - currCmd.DTE).Value.TotalSeconds) < 5);
                                Assert.Equal(MdmConstants.MdmOperatorDescription, cmdReq.OperatorDescription);
                                Assert.Equal(MdmErpCode.Tamm, cmdReq.ErpCode);
                                Assert.Equal(MdmStandAloneCommandCreationStrategy.Default, cmdReq.CreationStrategy);

                                switch (triggerAction)
                                {
                                    case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation:
                                        {
                                            var cmdDat = cmdReq.Content.Raw.DeserializeJson<AddDeviceToSupplyPointLinkToHesCommandContentV1>(uow.Context);
                                            Assert.Equal(trigDat.InstallationDate, cmdDat.InstallationDate);
                                        }
                                        break;
                                    case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate:
                                        {
                                            var cmdDat = cmdReq.Content.Raw.DeserializeJson<UpdateDeviceToSupplyPointLinkToHesCommandContentV1>(uow.Context);
                                            Assert.Equal(trigDat.InstallationDate, cmdDat.InstallationDate);
                                        }
                                        break;
                                    case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove:
                                        {
                                            var cmdDat = cmdReq.Content.Raw.DeserializeJson<RemoveDeviceToSupplyPointLinkFromHesCommandContentV1>(uow.Context);
                                            var trigDatRemoval = trig.DAT.DeserializeJson<InternalDeviceRemovalTriggerInfo>(uow.Context);
                                            Assert.Equal(trigDatRemoval.RemovalDate, cmdDat.RemovalDate);
                                        }
                                        break;
                                    case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute:
                                        {
                                            if (currCmd.DKEY == expectedDKey1)
                                            {
                                                var cmdDat = cmdReq.Content.Raw.DeserializeJson<RemoveDeviceToSupplyPointLinkFromHesCommandContentV1>(uow.Context);
                                                Assert.Equal(trigSubstDat.RemovalInfo.RemovalDate, cmdDat.RemovalDate);
                                            }
                                            else if (currCmd.DKEY == expectedDKey2)
                                            {
                                                var cmdDat = cmdReq.Content.Raw.DeserializeJson<AddDeviceToSupplyPointLinkToHesCommandContentV1>(uow.Context);
                                                Assert.Equal(trigSubstDat.InstallationInfo.InstallationDate, cmdDat.InstallationDate);
                                            }
                                        }
                                        break;
                                    default:
                                        expectedDKey = null;
                                        break;
                                }
                            }
                        }

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public static IEnumerable<object[]> GetTriggerTestData_11_12_13()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate, true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete, false, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate, true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete, false, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate, true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate, false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete, false, CancellationToken.None };
        }

        [Theory(DisplayName = "0031 - #11, #12, #13: Trigger actions to create, update and delete workforce operators on Hes"), MemberData(nameof(GetTriggerTestData_11_12_13))]
        public async Task TestWarehouseDevicesSynchronization_11_12_13Async(MdmHesPluginKind pluginKind, string triggerAction, bool deleteAlignmentMode, CancellationToken cancellationToken)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "FORN", "M_TRIG", "M_TRIGH", "M_SCMD");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplgExt = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true, triggerAlignment: deleteAlignmentMode ? MdmHesMasterfilesTriggerAlignmentMode.Delete : MdmHesMasterfilesTriggerAlignmentMode.Process);
                        mplgExt = SampleORM.CreateSampleM_PLG(uow, mplgExt);

                        var nElements = 10;

                        var forns = new List<FORN>();
                        for (int nOperator = 0; nOperator < nElements; nOperator++)
                        {
                            var fornToCreate = new FORN()
                            {
                                IDN = sinfo.IDN,
                                KFO = $"{nOperator}",
                                EMC = $"email-{nOperator}@trn.eu",
                                RAG = $"description-{nOperator}"
                            };
                            qb.BulkInsert<FORN>(new List<FORN>() { fornToCreate }, b => b.TargetTable("FORN"));
                            forns.Add(fornToCreate);
                        }

                        var now = DateTime.Now;
                        var trigs = new List<M_TRIG>();
                        string ouId1 = (new W8UOKEY() { IDN = sinfo.IDN, KUO = $"uo-1" }).GetId(uow.Encryptor);
                        string ouId2 = (new W8UOKEY() { IDN = sinfo.IDN, KUO = $"uo-2" }).GetId(uow.Encryptor);

                        for (int nOperator = 0; nOperator < nElements; nOperator++)
                        {
                            var forn = forns[nOperator];
                            string jsonDat;

                            if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate)
                            {
                                var dat = new InternalWorkforceOperatorCreateTriggerInfo()
                                {
                                    Id = forn.GetId(uow.Encryptor),
                                    ExternalId = forn.IDN + forn.KFO,
                                    Description = forn.RAG,
                                    Email = forn.EMC,
                                    OperationalUnits = new List<WorkForceOperationalUnitMainInfoV1>() { 
                                        new WorkForceOperationalUnitMainInfoV1() { 
                                            Id = $"uo-{nOperator}-1", ExternalId = $"uo-{nOperator}-1" 
                                        },
                                        new WorkForceOperationalUnitMainInfoV1() {
                                            Id = $"uo-{nOperator}-2", ExternalId = $"uo-{nOperator}-2"
                                        }
                                    }
                                };
                                jsonDat = dat.SerializeAsJson(uow.Context);
                            }
                            else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate)
                            {
                                var dat = new InternalWorkforceOperatorUpdateTriggerInfo()
                                {
                                    Id = forn.GetId(uow.Encryptor),
                                    ExternalId = forn.IDN + forn.KFO,
                                    Description = forn.RAG,
                                    Email = forn.EMC,
                                    OperationalUnits = new List<WorkForceOperationalUnitMainInfoV1>() { 
                                        new WorkForceOperationalUnitMainInfoV1() { Id = ouId1, ExternalId = ouId1 },
                                        new WorkForceOperationalUnitMainInfoV1() { Id = ouId2, ExternalId = ouId2 },
                                    }
                                };
                                jsonDat = dat.SerializeAsJson(uow.Context);
                            }
                            else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete)
                            {
                                var dat = new InternalWorkforceOperatorDeleteTriggerInfo()
                                {
                                    Id = forn.GetId(uow.Encryptor),
                                    ExternalId = forn.IDN + forn.KFO,
                                };
                                jsonDat = dat.SerializeAsJson(uow.Context);
                            }
                            else jsonDat = null;

                            var trig = new M_TRIG()
                            {
                                IDN = SampleORM.SampleIDN,
                                KSRC = forn.KFO,
                                TSRC = nameof(FORN),
                                DTT = now.AddMinutes(-10),
                                TACT = triggerAction,
                                TYPT = MdmEventTriggerType.WorkforceOperatorChange,
                                DAT = jsonDat,
                                FST = MdmEventTriggerStatus.New,
                                FSTD = null
                            };
                            trigs.Add(trig);
                        }
                        M_TRIGDB.BulkInsert(trigs, uow);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        if (deleteAlignmentMode)
                        {
                            qb.AppendSelectQuery<M_TRIG>();
                            var finalTrigs = qb.Search<M_TRIG>();
                            Assert.Empty(finalTrigs);

                            qb.AppendSelectQuery<M_TRIGH>();
                            var finalTrighs = qb.Search<M_TRIGH>();
                            Assert.Equal(nElements, finalTrighs.Where(x => x.FST == MdmEventTriggerStatus.Skipped).ToList().Count);

                            qb.AppendSelectQuery<M_SCMD>();
                            var scmds = qb.Search<M_SCMD>();
                            Assert.Empty(scmds);
                        }
                        else
                        {
                            qb.AppendSelectQuery<M_TRIG>();
                            var finalTrigs = qb.Search<M_TRIG>();
                            Assert.Empty(finalTrigs);

                            qb.AppendSelectQuery<M_TRIGH>();
                            var finalTrighs = qb.Search<M_TRIGH>();
                            Assert.Equal(nElements, finalTrighs.Count);

                            qb.AppendSelectQuery<M_SCMD>();
                            var scmds = qb.Search<M_SCMD>();
                            Assert.Equal(nElements, scmds.Count);

                            string expectedDKey = null;
                            string expectedCmdCode = null;

                            switch (triggerAction)
                            {
                                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate:
                                    expectedCmdCode = MdmCommandCode.AddWorkForceOperatorToHes;
                                    break;
                                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate:
                                    expectedCmdCode = MdmCommandCode.UpdateWorkForceOperatorToHes;
                                    break;
                                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete:
                                    expectedCmdCode = MdmCommandCode.RemoveWorkForceOperatorFromHes;
                                    break;
                                default:
                                    expectedDKey = null;
                                    expectedCmdCode = null;
                                    break;
                            }

                            if (expectedCmdCode != null)
                                expectedDKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode);

                            foreach (var trig in trigs)
                            {
                                Assert.True(finalTrighs.Exists(th => th.IDN == trig.IDN && th.KSRC == trig.KSRC && th.TSRC == trig.TSRC && th.TACT == triggerAction && th.DAT == trig.DAT));

                                InternalStandAloneCommandRequestV1 cmdReq = null;
                                M_SCMD cmd = null;
                                IEnumerable<M_SCMD> cmds = null;
                                if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate)
                                {
                                    var trigDat = trig.DAT.DeserializeJson<InternalWorkforceOperatorCreateTriggerInfo>(uow.Context);
                                    cmds = scmds.Where(c =>
                                    {
                                        var cmdDat = c.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                        var content = cmdDat.Content.Raw.DeserializeJson<AddWorkForceOperatorToHesCommandContentV1>(uow.Context);
                                        return c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE.IsNullOrEmpty() && content.Description == trigDat.Description && content.Email == trigDat.Email && trigDat.ExternalId == cmdDat.TargetExternalId;
                                    });
                                    Assert.Single(cmds);
                                    cmd = cmds.First();
                                    cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                    Assert.Equal(trigDat.ExternalId, cmdReq.TargetExternalId);
                                }
                                else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate)
                                {
                                    var trigDat = trig.DAT.DeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(uow.Context);
                                    cmds = scmds.Where(c =>
                                    {
                                        var cmdDat = c.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                        var content = cmdDat.Content.Raw.DeserializeJson<UpdateWorkForceOperatorToHesCommandContentV1>(uow.Context);
                                        return c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE.IsNullOrEmpty() && content.Description == trigDat.Description && content.Email == trigDat.Email && trigDat.ExternalId == cmdDat.TargetExternalId;
                                    });
                                    Assert.Single(cmds);
                                    cmd = cmds.First();
                                    cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                    Assert.Equal(trigDat.ExternalId, cmdReq.TargetExternalId);
                                }
                                else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete)
                                {
                                    var trigDat = trig.DAT.DeserializeJson<InternalWorkforceOperatorDeleteTriggerInfo>(uow.Context);
                                    cmds = scmds.Where(c =>
                                    {
                                        var cmdDat = c.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                        var content = cmdDat.Content.Raw.DeserializeJson<RemoveWorkForceOperatorFromHesCommandContentV1>(uow.Context);
                                        return c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE.IsNullOrEmpty() && cmdDat.TargetExternalId == trigDat.ExternalId;
                                    });
                                    Assert.Single(cmds);
                                    cmd = cmds.First();
                                    cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                    Assert.Equal(trigDat.ExternalId, cmdReq.TargetExternalId);
                                }

                                Assert.True(cmd.DTS < cmd.DTE);

                                Assert.Equal((new SINFOKEY() { IDN = trig.IDN }).GetId(uow.Encryptor), cmdReq.CompanyId);
                                Assert.Equal(expectedCmdCode, cmdReq.Code);
                                Assert.Equal(MdmServiceKind.All, cmdReq.Service);
                                Assert.True(Math.Abs((cmdReq.StartDate - cmd.DTS.Value).Value.TotalSeconds) < 5);
                                Assert.True(Math.Abs((cmdReq.DueDate - cmd.DTE).Value.TotalSeconds) < 5);
                                Assert.Equal(MdmConstants.MdmOperatorDescription, cmdReq.OperatorDescription);
                                Assert.Equal(MdmErpCode.Tamm, cmdReq.ErpCode);
                                Assert.Equal(MdmStandAloneCommandCreationStrategy.Default, cmdReq.CreationStrategy);

                                switch (triggerAction)
                                {
                                    case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate:
                                        {
                                            var cmdDat = cmdReq.Content.Raw.DeserializeJson<AddWorkForceOperatorToHesCommandContentV1>(uow.Context);
                                            var trigDatAdd = trig.DAT.DeserializeJson<InternalWorkforceOperatorCreateTriggerInfo>(uow.Context);
                                            Assert.Equal(trigDatAdd.Description, cmdDat.Description);
                                            Assert.Equal(trigDatAdd.Email, cmdDat.Email);
                                            Assert.Equal(trigDatAdd.OperationalUnits.Count, cmdDat.OperationalUnitExternalId.Count);
                                            Assert.True(trigDatAdd.OperationalUnits.TrueForAll(ouId => cmdDat.OperationalUnitExternalId.Contains(ouId.ExternalId)));
                                        }
                                        break;
                                    case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate:
                                        {
                                            var cmdDat = cmdReq.Content.Raw.DeserializeJson<UpdateWorkForceOperatorToHesCommandContentV1>(uow.Context);
                                            var trigDatAdd = trig.DAT.DeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(uow.Context);
                                            Assert.Equal(trigDatAdd.Description, cmdDat.Description);
                                            Assert.Equal(trigDatAdd.Email, cmdDat.Email);
                                            Assert.Equal(trigDatAdd.OperationalUnits.Count, cmdDat.OperationalUnitExternalId.Count);
                                            Assert.True(trigDatAdd.OperationalUnits.TrueForAll(ouId => cmdDat.OperationalUnitExternalId.Contains(ouId.ExternalId)));
                                        }
                                        break;
                                    case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete:
                                        {
                                            var cmdDat = cmdReq.Content.Raw.DeserializeJson<RemoveWorkForceOperatorFromHesCommandContentV1>(uow.Context);
                                            Assert.NotNull(cmdDat);
                                        }
                                        break;
                                    default:
                                        expectedDKey = null;
                                        break;
                                }
                            }
                        }

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public static IEnumerable<object[]> GetTriggerTestData_14_15_16()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete, CancellationToken.None };
        }

        [Theory(DisplayName = "0031 - #14, #15, #16: Trigger actions to create, update and delete workforce operational units on Hes"), MemberData(nameof(GetTriggerTestData_14_15_16))]
        public async Task TestWarehouseDevicesSynchronization_14_15_16Async(MdmHesPluginKind pluginKind, string triggerAction, CancellationToken cancellationToken)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "W8UO", "M_TRIG", "M_TRIGH", "M_SCMD", "M_PLG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem :
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        var nElements = 10;

                        var w8uos = new List<W8UO>();
                        for (int nUnit = 0; nUnit < nElements; nUnit++)
                        {
                            var kfo = nUnit % 2 == 0 ? null : $"e{nUnit}";
                            var descr = $"description-{nUnit}";
                            qb.Append($"insert into W8UO (IDN, KUO, KFO, RAG, FST) values ('{sinfo.IDN}', '{nUnit}', '{kfo}', '{descr}', 'A')");
                            qb.Execute();
                            var unitToCreate = new W8UO()
                            {
                                IDN = sinfo.IDN,
                                KUO = $"{nUnit}",
                                KFO = kfo,
                                RAG = descr,
                            };
                            w8uos.Add(unitToCreate);
                        }

                        var now = DateTime.Now;
                        var trigs = new List<M_TRIG>();

                        for (int nUnit = 0; nUnit < nElements; nUnit++)
                        {
                            var unit = w8uos[nUnit];
                            string jsonDat;

                            if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate)
                            {
                                var dat = new InternalWorkforceOperationalUnitCreateTriggerInfo
                                {
                                    Id = unit.GetId(uow.Encryptor),
                                    ExternalId = unit.IDN + unit.KUO,
                                    Description = unit.RAG,
                                    Kind = nUnit % 2 == 0 ? WorkForceOperationalUnitKind.Internal : WorkForceOperationalUnitKind.External
                                };
                                jsonDat = dat.SerializeAsJson(uow.Context);
                            }
                            else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate)
                            {
                                var dat = new InternalWorkforceOperationalUnitUpdateTriggerInfo()
                                {
                                    Id = unit.GetId(uow.Encryptor),
                                    ExternalId = unit.IDN + unit.KUO,
                                    Description = unit.RAG,
                                    Kind = nUnit % 2 == 0 ? WorkForceOperationalUnitKind.Internal : WorkForceOperationalUnitKind.External
                                };
                                jsonDat = dat.SerializeAsJson(uow.Context);
                            }
                            else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete)
                            {
                                var dat = new InternalWorkforceOperationalUnitDeleteTriggerInfo()
                                {
                                    Id = unit.GetId(uow.Encryptor),
                                    ExternalId = unit.IDN + unit.KUO,
                                };
                                jsonDat = dat.SerializeAsJson(uow.Context);
                            }
                            else jsonDat = null;

                            var trig = new M_TRIG()
                            {
                                IDN = SampleORM.SampleIDN,
                                KSRC = unit.KUO,
                                TSRC = nameof(W8UO),
                                DTT = now.AddMinutes(-10),
                                TACT = triggerAction,
                                TYPT = MdmEventTriggerType.WorkforceOperationalUnitChange,
                                DAT = jsonDat,
                                FST = MdmEventTriggerStatus.New,
                                FSTD = null
                            };
                            trigs.Add(trig);
                        }
                        M_TRIGDB.BulkInsert(trigs, uow);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var finalTrigs = qb.Search<M_TRIG>();
                        Assert.Empty(finalTrigs);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var finalTrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(nElements, finalTrighs.Count);

                        qb.AppendSelectQuery<M_SCMD>();
                        var scmds = qb.Search<M_SCMD>();
                        Assert.Equal(nElements, scmds.Count);

                        string expectedDKey = null;
                        string expectedCmdCode = null;
                        switch (triggerAction)
                        {
                            case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate:
                                expectedCmdCode = MdmCommandCode.AddOperationalUnitToHes;
                                break;
                            case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate:
                                expectedCmdCode = MdmCommandCode.UpdateOperationalUnitToHes;
                                break;
                            case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete:
                                expectedCmdCode = MdmCommandCode.RemoveOperationalUnitFromHes;
                                break;
                            default:
                                expectedDKey = null;
                                expectedCmdCode = null;
                                break;
                        }
                        if (expectedCmdCode != null)
                            expectedDKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(expectedCmdCode);

                        foreach (var trig in trigs)
                        {
                            Assert.True(finalTrighs.Exists(th => th.IDN == trig.IDN && th.KSRC == trig.KSRC && th.TSRC == trig.TSRC && th.TACT == triggerAction && th.DAT == trig.DAT));

                            InternalStandAloneCommandRequestV1 cmdReq = null;
                            M_SCMD cmd = null;
                            IEnumerable<M_SCMD> cmds = null;
                            if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate)
                            {
                                var trigDat = trig.DAT.DeserializeJson<InternalWorkforceOperationalUnitCreateTriggerInfo>(uow.Context);
                                cmds = scmds.Where(c =>
                                {
                                    var cmdDat = c.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                    var content = cmdDat.Content.Raw.DeserializeJson<AddOperationalUnitToHesCommandContentV1>(uow.Context);
                                    var sameKind = (content.Kind.Value == MdmOperationalUnitKind.Internal && trigDat.Kind == WorkForceOperationalUnitKind.Internal) || (content.Kind.Value == MdmOperationalUnitKind.External && trigDat.Kind == WorkForceOperationalUnitKind.External);
                                    return c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE.IsNullOrEmpty() && content.Description == trigDat.Description && sameKind && trigDat.ExternalId == cmdDat.TargetExternalId;
                                });
                                Assert.Single(cmds);
                                cmd = cmds.First();
                                cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                Assert.Equal(trigDat.ExternalId, cmdReq.TargetExternalId);
                            }
                            else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate)
                            {
                                var trigDat = trig.DAT.DeserializeJson<InternalWorkforceOperationalUnitUpdateTriggerInfo>(uow.Context);
                                cmds = scmds.Where(c =>
                                {
                                    var cmdDat = c.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                    var content = cmdDat.Content.Raw.DeserializeJson<UpdateOperationalUnitToHesCommandContentV1>(uow.Context);
                                    var sameKind = (content.Kind.Value == MdmOperationalUnitKind.Internal && trigDat.Kind == WorkForceOperationalUnitKind.Internal) || (content.Kind.Value == MdmOperationalUnitKind.External && trigDat.Kind == WorkForceOperationalUnitKind.External);
                                    return c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE.IsNullOrEmpty() && content.Description == trigDat.Description && sameKind && trigDat.ExternalId == cmdDat.TargetExternalId;
                                });
                                Assert.Single(cmds);
                                cmd = cmds.First();
                                cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                Assert.Equal(trigDat.ExternalId, cmdReq.TargetExternalId);
                            }
                            else if (triggerAction == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete)
                            {
                                var trigDat = trig.DAT.DeserializeJson<InternalWorkforceOperationalUnitDeleteTriggerInfo>(uow.Context);
                                cmds = scmds.Where(c =>
                                {
                                    var cmdDat = c.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                    var content = cmdDat.Content.Raw.DeserializeJson<RemoveOperationalUnitFromHesCommandContentV1>(uow.Context);
                                    return c.IDN == trig.IDN && c.DKEY == expectedDKey && c.SRC == MdmErpCode.Tamm && c.CODUTE.IsNullOrEmpty() && cmdDat.TargetExternalId == trigDat.ExternalId;
                                });
                                Assert.Single(cmds);
                                cmd = cmds.First();
                                cmdReq = cmd.DAT.DeserializeJson<InternalStandAloneCommandRequestV1>(uow.Context);
                                Assert.Equal(trigDat.ExternalId, cmdReq.TargetExternalId);
                            }

                            Assert.True(cmd.DTS < cmd.DTE);

                            Assert.Equal((new SINFOKEY() { IDN = trig.IDN }).GetId(uow.Encryptor), cmdReq.CompanyId);
                            Assert.Equal(expectedCmdCode, cmdReq.Code);
                            Assert.Equal(MdmServiceKind.All, cmdReq.Service);
                            Assert.True(Math.Abs((cmdReq.StartDate - cmd.DTS.Value).Value.TotalSeconds) < 5);
                            Assert.True(Math.Abs((cmdReq.DueDate - cmd.DTE).Value.TotalSeconds) < 5);
                            Assert.Equal(MdmConstants.MdmOperatorDescription, cmdReq.OperatorDescription);
                            Assert.Equal(MdmErpCode.Tamm, cmdReq.ErpCode);
                            Assert.Equal(MdmStandAloneCommandCreationStrategy.Default, cmdReq.CreationStrategy);

                            switch (triggerAction)
                            {
                                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<AddOperationalUnitToHesCommandContentV1>(uow.Context);
                                        var trigDatAdd = trig.DAT.DeserializeJson<InternalWorkforceOperationalUnitCreateTriggerInfo>(uow.Context);
                                        Assert.Equal(trigDatAdd.Description, cmdDat.Description);
                                        Assert.True((cmdDat.Kind.Value == MdmOperationalUnitKind.Internal && trigDatAdd.Kind == WorkForceOperationalUnitKind.Internal) || (cmdDat.Kind.Value == MdmOperationalUnitKind.External && trigDatAdd.Kind == WorkForceOperationalUnitKind.External));
                                    }
                                    break;
                                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<UpdateOperationalUnitToHesCommandContentV1>(uow.Context);
                                        var trigDatAdd = trig.DAT.DeserializeJson<InternalWorkforceOperationalUnitUpdateTriggerInfo>(uow.Context);
                                        Assert.Equal(trigDatAdd.Description, cmdDat.Description);
                                        Assert.True((cmdDat.Kind.Value == MdmOperationalUnitKind.Internal && trigDatAdd.Kind == WorkForceOperationalUnitKind.Internal) || (cmdDat.Kind.Value == MdmOperationalUnitKind.External && trigDatAdd.Kind == WorkForceOperationalUnitKind.External));
                                    }
                                    break;
                                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete:
                                    {
                                        var cmdDat = cmdReq.Content.Raw.DeserializeJson<RemoveOperationalUnitFromHesCommandContentV1>(uow.Context);
                                        Assert.NotNull(cmdDat);
                                    }
                                    break;
                                default:
                                    expectedDKey = null;
                                    break;
                            }
                        }

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }
        public static IEnumerable<object[]> GetTriggerTestData_17()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, CancellationToken.None };
        }

        [Theory(DisplayName = "0031 - #17: Atlantica/Zecca/IBM Module not enabled"), MemberData(nameof(GetTriggerTestData_17))]
        public async Task TestWarehouseDevicesSynchronization_17Async(MdmHesPluginKind pluginKind, CancellationToken cancellationToken)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var context = TestContext;
                using (IMdmUnitOfWork uow = 
                    pluginKind == MdmHesPluginKind.Atlantica ? 
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) : 
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "W8UO", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var qb = uow.CreateQueryBuilder();

                        var actions = new List<string>()
                        {
                            MdmEventTriggerAction.EnelMasterfileDeviceCreate,
                            MdmEventTriggerAction.EnelMasterfileDeviceUpdate,
                            MdmEventTriggerAction.EnelMasterfileDeviceDelete,
                            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation,
                            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate,
                            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove,
                            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute,

                            MdmEventTriggerAction.ExtMasterfileSupplyPointCreate,
                            MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate,
                            MdmEventTriggerAction.ExtMasterfileSupplyPointDelete,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete
                        };

                        var trigs = new List<M_TRIG>();
                        var nTrig = 0;
                        var now = DateTime.Now;
                        foreach (var action in actions)
                        {
                            var trig = new M_TRIG()
                            {
                                IDN = SampleORM.SampleIDN,
                                KSRC = $"{nTrig}",
                                TSRC = "fakeSrc",
                                DTT = now.AddMinutes(-10),
                                TACT = action,
                                TYPT = MdmEventTriggerType.WorkforceOperationalUnitChange,
                                DAT = "{}",
                                FST = MdmEventTriggerStatus.New,
                                FSTD = null
                            };
                            trigs.Add(trig);

                            nTrig++;
                        }
                        M_TRIGDB.BulkInsert(trigs, uow);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var finalTrigs = qb.Search<M_TRIG>();
                        Assert.Equal(actions.Count, finalTrigs.Count);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var finalTrighs = qb.Search<M_TRIGH>();
                        Assert.Empty(finalTrighs);

                        qb.AppendSelectQuery<M_SCMD>();
                        var scmds = qb.Search<M_SCMD>();
                        Assert.Empty(scmds);

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory (DisplayName = "0031 - #18: From Device data change to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForDeviceAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var deviceToUpdate = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        deviceToUpdate.CODMSE = "11122200";
                        deviceToUpdate.PRT = "11"; //ENEL_2G_GETIS
                        deviceToUpdate.IDTLT = "11122200";
                        deviceToUpdate.FMS = MdmDeviceStatusKind.Available;
                        var mseToUpdate = MSEDB.Create(deviceToUpdate, uow);

                        var deviceToDelete = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        deviceToDelete.CODMSE = "22233300";
                        deviceToDelete.PRT = "11"; //ENEL_2G_GETIS
                        deviceToDelete.IDTLT = "22233300";
                        var mseToDelete = MSEDB.Create(deviceToDelete, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uowDevice);
                        ForceMSEEXLastUpdate(deviceToUpdate, uowDevice);
                        ForceMSEEXLastUpdate(deviceToDelete, uowDevice);

                        deviceToUpdate.FMS = MdmDeviceStatusKind.Verify;
                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"update MSE set FMS = @FMS where IDN = @IDN and KSE = @KSE");
                        qb.AddParams(deviceToUpdate);
                        Assert.Equal(1, qb.Execute());

                        MSEDB.Delete(deviceToDelete, uow);

                        var deviceToCreate = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        deviceToCreate.CODMSE = "33344400";
                        deviceToCreate.PRT = "11"; //ENEL_2G_GETIS
                        deviceToCreate.IDTLT = "33344400";
                        deviceToCreate.FMS = MdmDeviceStatusKind.Available;
                        var mseToCreate = MSEDB.Create(deviceToCreate, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Single(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.HesConfiguration));
                        Assert.Empty(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileDeviceCreate || item.TACT == MdmEventTriggerAction.EnelMasterfileDeviceUpdate || item.TACT == MdmEventTriggerAction.EnelMasterfileDeviceDelete));

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(3, mtrighs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileDeviceCreate || item.TACT == MdmEventTriggerAction.EnelMasterfileDeviceUpdate || item.TACT == MdmEventTriggerAction.EnelMasterfileDeviceDelete).Count());

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddDeviceToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckDeviceCommandContent(mscdmd, deviceToCreate.CODMSE, MdmCommandCode.AddDeviceToHes, uow, deviceToCreate.FMS);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.UpdateDeviceToHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckDeviceCommandContent(mscdmd, deviceToUpdate.CODMSE, MdmCommandCode.UpdateDeviceToHes, uow, MdmDeviceStatusKind.Verify);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.RemoveDeviceFromHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckDeviceCommandContent(mscdmd, deviceToDelete.CODMSE, MdmCommandCode.RemoveDeviceFromHes, uow);

                        Assert.True(mscdmd.KPREP.IsNullOrEmpty());

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #19: From Supply Point data change to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForSupplyPointAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse.CODMSE = "11100011";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "11100011";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var fcat = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, fcat, uow);

                        var kcom = "999111";
                        var dcom = "Grosseto";
                        var kst = "010101";
                        var street = "Via Siria";
                        StoreAddress(sinfo.IDN, kcom, dcom, kst, street, uow);

                        var supplyPointGroup = "vastest";

                        var coduteToUpdate = "111000";
                        var sampleUteToUpdate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, coduteToUpdate, kpp);
                        sampleUteToUpdate.NCN = 1;
                        sampleUteToUpdate.NCA = "a";
                        sampleUteToUpdate.KCOM = kcom;
                        sampleUteToUpdate.KST = kst;
                        var lineExternalId1 = "lineExt1";
                        var uteToUpdate = UTEDB.Create(sampleUteToUpdate, uow);
                        CreateLineExternalIdAndPodGroup("kob1", sinfo.IDN, uteToUpdate.KUT, lineExternalId1, supplyPointGroup, uow);

                        var coduteToDelete = "333000";
                        var uteToDelete = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, coduteToDelete, kpp), uow);
                        CreateLineExternalIdAndPodGroup("kob3", sinfo.IDN, uteToDelete.KUT, "lineExt3", supplyPointGroup, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uowDevice);
                        ForceUTEEXLastUpdate(uteToUpdate, uowDevice);
                        ForceUTEEXLastUpdate(uteToDelete, uowDevice);

                        uteToUpdate.NCN = 111;
                        string positionAddress1 = $"{street} {uteToUpdate.NCN} {uteToUpdate.NCA}";
                        qb.Append(@"update UTE set NCN = @NCN where IDN = @IDN and KUT = @KUT");
                        qb.AddParams(uteToUpdate);
                        Assert.Equal(1, qb.Execute());

                        UTEDB.Delete(uteToDelete, uow);

                        var coduteToCreate = "222000";
                        var lineExternalId2 = "lineExt2";
                        var sampleUteToCreate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, coduteToCreate, kpp);
                        sampleUteToCreate.KCOM = kcom;
                        sampleUteToCreate.NCN = 2;
                        sampleUteToCreate.NCA = "b";
                        sampleUteToCreate.KST = kst;
                        var uteToCreate = UTEDB.Create(sampleUteToCreate, uow);
                        CreateLineExternalIdAndPodGroup("kob2", sinfo.IDN, uteToCreate.KUT, lineExternalId2, supplyPointGroup, uow);
                        string positionAddress2 = $"{street} {sampleUteToCreate.NCN} {sampleUteToCreate.NCA}";

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(3, mtrighs.Where(item => item.TACT == MdmEventTriggerAction.ExtMasterfileSupplyPointCreate || item.TACT == MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate || item.TACT == MdmEventTriggerAction.ExtMasterfileSupplyPointDelete).Count());

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddSupplyPointToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        var category = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(fcat, null, null);
                        CheckSupplyPointCommandContent(mscdmd, uteToCreate.CODUTE, MdmCommandCode.AddSupplyPointToHes, uow, category, lineExternalId2, supplyPointGroup, positionAddress2, dcom);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.UpdateSupplyPointToHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointCommandContent(mscdmd, uteToUpdate.CODUTE, MdmCommandCode.UpdateSupplyPointToHes, uow, category, lineExternalId1, supplyPointGroup, positionAddress1, dcom);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.RemoveSupplyPointFromHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointCommandContent(mscdmd, uteToDelete.CODUTE, MdmCommandCode.RemoveSupplyPointFromHes, uow);

                        Assert.True(mscdmd.KPREP.IsNullOrEmpty());

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #19b: From Supply Point group change to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromPodGroupChangeToCommandCreationForSupplyPointAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse.CODMSE = "11100011";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "11100011";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var fcat = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, fcat, uow);

                        var kcom = "999111";
                        var dcom = "Grosseto";
                        var kst = "010101";
                        var street = "Via Siria";
                        StoreAddress(sinfo.IDN, kcom, dcom, kst, street, uow);

                        // No initial POD Group on the UTE to be updated
                        var coduteToUpdate = "111000";
                        var sampleUteToUpdate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, coduteToUpdate, kpp);
                        sampleUteToUpdate.NCN = 1;
                        sampleUteToUpdate.NCA = "a";
                        sampleUteToUpdate.KCOM = kcom;
                        sampleUteToUpdate.KST = kst;
                        var uteToUpdate = UTEDB.Create(sampleUteToUpdate, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uowDevice);
                        ForceUTEEXLastUpdate(uteToUpdate, uowDevice);

                        // POD Group to be updated from a null value on the POD to be updated
                        var supplyPointGroup = "vastest";
                        CreatePodGroup("kob1", sinfo.IDN, uteToUpdate.KUT, supplyPointGroup, uow);

                        string positionAddress1 = $"{street} {uteToUpdate.NCN} {uteToUpdate.NCA}";

                        // No POD Group on the UTE to be created
                        var coduteToCreate = "222000";
                        var sampleUteToCreate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, coduteToCreate, kpp);
                        sampleUteToCreate.KCOM = kcom;
                        sampleUteToCreate.NCN = 2;
                        sampleUteToCreate.NCA = "b";
                        sampleUteToCreate.KST = kst;
                        var uteToCreate = UTEDB.Create(sampleUteToCreate, uow);

                        string positionAddress2 = $"{street} {sampleUteToCreate.NCN} {sampleUteToCreate.NCA}";

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(2, mtrighs.Where(item => item.TACT == MdmEventTriggerAction.ExtMasterfileSupplyPointCreate || item.TACT == MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate).Count());

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddSupplyPointToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        var category = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(fcat, null, null);
                        CheckSupplyPointCommandContent(mscdmd, uteToCreate.CODUTE, MdmCommandCode.AddSupplyPointToHes, uow, category, null, null, positionAddress2, dcom);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.UpdateSupplyPointToHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointCommandContent(mscdmd, uteToUpdate.CODUTE, MdmCommandCode.UpdateSupplyPointToHes, uow, category, null, supplyPointGroup, positionAddress1, dcom);

                        Assert.True(mscdmd.KPREP.IsNullOrEmpty());

                        var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
                        var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                        var serviceCmd = BuildCommandService(uow, repoCommands, null, null, null, repoStandardHesIntegrationXml);

                        await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).ConfigureAwait(false);

                        var hesCommands = uow.Telemanagement.MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(pluginKind, 100);

                        Assert.Equal(2, hesCommands.Count());

                        var queueCommand = hesCommands.ElementAt(0);
                        AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                        var xmlContent = queueCommand.EnqueuingResponse.RequestContent.Raw;
                        StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(xmlContent);

                        queueCommand = hesCommands.ElementAt(1);
                        AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                        xmlContent = queueCommand.EnqueuingResponse.RequestContent.Raw;
                        StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(xmlContent);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #19c: From Supply Line External Id change to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromLineExternalIdChangeToCommandCreationForSupplyPointAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;

                var sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowAtlantica = new AtlanticaQueuesV1UnitOfWork(uow, sendQueue))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse.CODMSE = "11100011";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "11100011";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var fcat = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, fcat, uow);

                        var kcom = "999111";
                        var dcom = "Grosseto";
                        var kst = "010101";
                        var street = "Via Siria";
                        StoreAddress(sinfo.IDN, kcom, dcom, kst, street, uow);

                        // No initial LineExternalId on the UTE to be updated
                        var coduteToUpdate = "111000";
                        var sampleUteToUpdate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, coduteToUpdate, kpp);
                        sampleUteToUpdate.NCN = 1;
                        sampleUteToUpdate.NCA = "a";
                        sampleUteToUpdate.KCOM = kcom;
                        sampleUteToUpdate.KST = kst;
                        var uteToUpdate = UTEDB.Create(sampleUteToUpdate, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uowDevice);
                        ForceUTEEXLastUpdate(uteToUpdate, uowDevice);

                        // LineExternalId to be updated from a null value
                        var lineExternalId1 = "lineExt1";
                        CreateLineExternalId("kob1", sinfo.IDN, uteToUpdate.KUT, lineExternalId1, uow);

                        string positionAddress1 = $"{street} {uteToUpdate.NCN} {uteToUpdate.NCA}";

                        // No LineExternalId on the UTE to create
                        var coduteToCreate = "222000";
                        var sampleUteToCreate = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, coduteToCreate, kpp);
                        sampleUteToCreate.KCOM = kcom;
                        sampleUteToCreate.NCN = 2;
                        sampleUteToCreate.NCA = "b";
                        sampleUteToCreate.KST = kst;
                        var uteToCreate = UTEDB.Create(sampleUteToCreate, uow);

                        string positionAddress2 = $"{street} {sampleUteToCreate.NCN} {sampleUteToCreate.NCA}";

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs);

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(2, mtrighs.Where(item => item.TACT == MdmEventTriggerAction.ExtMasterfileSupplyPointCreate || item.TACT == MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate).Count());

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddSupplyPointToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        var category = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(fcat, null, null);
                        CheckSupplyPointCommandContent(mscdmd, uteToCreate.CODUTE, MdmCommandCode.AddSupplyPointToHes, uow, category, null, null, positionAddress2, dcom);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.UpdateSupplyPointToHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointCommandContent(mscdmd, uteToUpdate.CODUTE, MdmCommandCode.UpdateSupplyPointToHes, uow, category, lineExternalId1, null, positionAddress1, dcom);

                        Assert.True(mscdmd.KPREP.IsNullOrEmpty());

                        var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
                        var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                        var serviceCmd = BuildCommandService(uow, repoCommands, null, null, null, repoStandardHesIntegrationXml);

                        await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).ConfigureAwait(false);

                        var hesCommands = uow.Telemanagement.MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(pluginKind, 100);

                        Assert.Equal(2, hesCommands.Count());

                        var queueCommand = hesCommands.ElementAt(0);
                        AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                        var xmlContent = queueCommand.EnqueuingResponse.RequestContent.Raw;
                        StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(xmlContent);

                        queueCommand = hesCommands.ElementAt(1);
                        AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                        xmlContent = queueCommand.EnqueuingResponse.RequestContent.Raw;
                        StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(xmlContent);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #20: From Supply Point/Device removal to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForSupplyPointDeviceRemovalAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse.CODMSE = "11100011";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "11100011";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var fcat = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, fcat, uow);

                        var kcom = "999111";
                        var dcom = "Grosseto";
                        var kst = "010101";
                        var street = "Via Siria";
                        StoreAddress(sinfo.IDN, kcom, dcom, kst, street, uow);

                        var supplyPointGroup = "vastest";
                        var codute = "111000";
                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, codute, kpp);
                        sampleUte.NCN = 1;
                        sampleUte.NCA = "a";
                        sampleUte.KCOM = kcom;
                        sampleUte.KST = kst;
                        var lineExternalId1 = "lineExt1";
                        var ute = UTEDB.Create(sampleUte, uow);
                        CreateLineExternalIdAndPodGroup("kob1", sinfo.IDN, ute.KUT, lineExternalId1, supplyPointGroup, uow);
                        string positionAddress = $"{street} {sampleUte.NCN} {sampleUte.NCA}";

                        var sampleMmuToUpdate = SampleORM.CreateSampleMMU(ute, sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uowDevice);
                        ForceUTEEXLastUpdate(ute, uowDevice);
                        ForceMMUEXLastUpdate(sampleMmuToUpdate, uow);

                        var removalDate = DateTime.Now.AddDays(1);
                        sampleMmuToUpdate.DMOF = removalDate;
                        MMUDB.Update(sampleMmuToUpdate, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove));

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Single(mtrighs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove));

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointDeviceCommandContent(mscdmd, sampleMse.CODMSE, MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, codute, uow, null, removalDate);

                        Assert.True(mscdmd.KPREP.IsNullOrEmpty());

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #21: From Supply Point/Device creation to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForSupplyPointDeviceInstallationAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse.CODMSE = "11100011";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "11100011";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var fcat = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, fcat, uow);

                        var kcom = "999111";
                        var dcom = "Grosseto";
                        var kst = "010101";
                        var street = "Via Siria";
                        StoreAddress(sinfo.IDN, kcom, dcom, kst, street, uow);

                        var supplyPointGroup = "vastest";
                        var codute = "111000";
                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, codute, kpp);
                        sampleUte.NCN = 1;
                        sampleUte.NCA = "a";
                        sampleUte.KCOM = kcom;
                        sampleUte.KST = kst;
                        var lineExternalId1 = "lineExt1";
                        var ute = UTEDB.Create(sampleUte, uow);
                        CreateLineExternalIdAndPodGroup("kob1", sinfo.IDN, ute.KUT, lineExternalId1, supplyPointGroup, uow);
                        string positionAddress = $"{street} {sampleUte.NCN} {sampleUte.NCA}";

                        MMU sampleMMU = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                        var installationDate = DateTime.Now.AddDays(-10);
                        sampleMMU.DMON = installationDate;
                        var sampleMmuToCreate = SampleORM.CreateSampleMMU(uow, sampleMMU);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation));

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Single(mtrighs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation));

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddDeviceToSupplyPointLinkToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointDeviceCommandContent(mscdmd, sampleMse.CODMSE, MdmCommandCode.AddDeviceToSupplyPointLinkToHes, codute, uow, installationDate, null);

                        Assert.True(mscdmd.KPREP.IsNullOrEmpty());

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #22: From Supply Point/Device update to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForSupplyPointDeviceUpdateAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (IMdmUnitOfWork uow =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse.CODMSE = "11100011";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "11100011";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var fcat = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, fcat, uow);

                        var kcom = "999111";
                        var dcom = "Grosseto";
                        var kst = "010101";
                        var street = "Via Siria";
                        StoreAddress(sinfo.IDN, kcom, dcom, kst, street, uow);

                        var supplyPointGroup = "vastest";
                        var codute = "111000";
                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, codute, kpp);
                        sampleUte.NCN = 1;
                        sampleUte.NCA = "a";
                        sampleUte.KCOM = kcom;
                        sampleUte.KST = kst;
                        var lineExternalId1 = "lineExt1";
                        var ute = UTEDB.Create(sampleUte, uow);
                        CreateLineExternalIdAndPodGroup("kob1", sinfo.IDN, ute.KUT, lineExternalId1, supplyPointGroup, uow);
                        string positionAddress = $"{street} {sampleUte.NCN} {sampleUte.NCA}";

                        var sampleMmuToUpdate = SampleORM.CreateSampleMMU(ute, sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uowDevice);
                        ForceUTEEXLastUpdate(ute, uowDevice);
                        ForceMMUEXLastUpdate(sampleMmuToUpdate, uow);

                        var installationDate = DateTime.Now.AddDays(-10);
                        sampleMmuToUpdate.DMON = installationDate;
                        MMUDB.Update(sampleMmuToUpdate, uow);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate));

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Single(mtrighs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate));

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointDeviceCommandContent(mscdmd, sampleMse.CODMSE, MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, codute, uow, installationDate, DateTime.MaxValue);

                        Assert.True(mscdmd.KPREP.IsNullOrEmpty());

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #23: From Supply Point/Device substitution to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForSupplyPointDeviceSubstituteAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (IMdmUnitOfWork uow = 
                    pluginKind == MdmHesPluginKind.Atlantica ? 
                    DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(context) : 
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    DependencyResolverV1.GetZecMasterfileCommandsV1UnitOfWork(context) :
                    DependencyResolverV1.GetIBMMasterfileCommandsV1UnitOfWork(context)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "CFGNEG", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG", "M_TRIGH", "M_SCMD");

                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uow, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uow.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);

                        var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse1.CODMSE = "11100011";
                        sampleMse1.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse1.IDTLT = "11100011";
                        var mse1 = MSEDB.Create(sampleMse1, uow);
                        var fcat1 = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp1 = CreateSamplePPR(mse1.IDN, MdmServiceKind.Electric, fcat1, uow);

                        var kcom = "999111";
                        var dcom = "Grosseto";
                        var kst = "010101";
                        var street = "Via Siria";
                        StoreAddress(sinfo.IDN, kcom, dcom, kst, street, uow);

                        var supplyPointGroup = "vastest";
                        var codute = "111000";
                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, codute, kpp1);
                        sampleUte.NCN = 1;
                        sampleUte.NCA = "a";
                        sampleUte.KCOM = kcom;
                        sampleUte.KST = kst;
                        var lineExternalId1 = "lineExt1";
                        var ute = UTEDB.Create(sampleUte, uow);
                        CreateLineExternalIdAndPodGroup("kob1", sinfo.IDN, ute.KUT, lineExternalId1, supplyPointGroup, uow);
                        string positionAddress = $"{street} {sampleUte.NCN} {sampleUte.NCA}";

                        var sampleMmuToSubstitute = SampleORM.BuildSampleMMU(ute, sampleMse1, uow.Context);
                        var removedInstallationDate = DateTime.Now.AddDays(-10);
                        sampleMmuToSubstitute.DMON = removedInstallationDate;
                        sampleMmuToSubstitute = SampleORM.CreateSampleMMU(uow, sampleMmuToSubstitute);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uowDevice);
                        ForceUTEEXLastUpdate(ute, uowDevice);

                        var removedRemovalDate = DateTime.Now.AddDays(-5);
                        sampleMmuToSubstitute.DMOF = removedRemovalDate;
                        MMUDB.Update(sampleMmuToSubstitute, uow);

                        var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: sinfo.IDN);
                        sampleMse2.CODMSE = "11100022";
                        sampleMse2.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse2.IDTLT = "11100022";
                        var mse2 = MSEDB.Create(sampleMse2, uow);
                        var fcat2 = MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                        var kpp2 = CreateSamplePPR(mse2.IDN, MdmServiceKind.Electric, fcat2, uow);

                        var sampleMmuToCreate = SampleORM.BuildSampleMMU(ute, sampleMse2, uow.Context);
                        var addedInstallationDate = DateTime.Now.AddDays(-4);
                        sampleMmuToCreate.DMON = addedInstallationDate;
                        sampleMmuToCreate = SampleORM.CreateSampleMMU(uow, sampleMmuToCreate);

                        RunMasterfilesSynchronizationTask(uowDevice, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (uow is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uow is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uow is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute));

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Single(mtrighs.Where(item => item.TACT == MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute));

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes);
                        var mscdmd1 = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointDeviceCommandContent(mscdmd1, sampleMse1.CODMSE, MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, codute, uow, removedInstallationDate, removedRemovalDate);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddDeviceToSupplyPointLinkToHes);
                        var mscdmd2 = mscmds.Single(item => item.DKEY == dKey);
                        CheckSupplyPointDeviceCommandContent(mscdmd2, sampleMse2.CODMSE, MdmCommandCode.AddDeviceToSupplyPointLinkToHes, codute, uow, addedInstallationDate, DateTime.MaxValue);

                        Assert.Equal(mscdmd1.KSCMD, mscdmd2.KPREP);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #24: From Workforce operator creation, update and delete to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForWorkforceOperatorAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (var uowWorkforce = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(context))
                using (MdmV1UnitOfWork uowCmd =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    new AtlanticaMasterfileCommandsV1UnitOfWork(uowWorkforce) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    new ZeccaMasterfileCommandsV1UnitOfWork(uowWorkforce) :
                    new IBMMasterfileCommandsV1UnitOfWork(uowWorkforce)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uowWorkforce))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uowWorkforce))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uowWorkforce))
                {
                    await uowCmd.TransactionalAsync(inTransaction =>
                    {
                        var qb = uowCmd.CreateQueryBuilder();

                        CleanUpDbTables(uowCmd, "M_MDMCFG", "SINFO", "FORN", "M_FORNEX", "W8UO", "W8UP", "M_TRIG", "M_TRIGH", "M_SCMD");
                        var sinfo = SampleORM.CreateSampleSINFO(uowCmd, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uowCmd, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uowCmd.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uowCmd, mplg);

                        var enabledTriggers = new List<string>() {
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                        };
                        MasterfilesManagementTestHelper.ConfigureOperatorTriggers(uowCmd, sinfo.IDN, enabledTriggers, true);

                        var kuo1 = "u1";
                        qb.Append($"insert into W8UO (IDN, KUO, RAG, FST) values ('{sinfo.IDN}', '{kuo1}', 'unit 1', 'A')");
                        qb.Execute();
                        var kuo2 = "u2";
                        qb.Append($"insert into W8UO (IDN, KUO, RAG, FST) values ('{sinfo.IDN}', '{kuo2}', 'unit 2', 'A')");
                        qb.Execute();

                        var nOperatorToUpdate = 1;
                        var fornToUpdate = new FORN()
                        {
                            IDN = sinfo.IDN,
                            KFO = $"{nOperatorToUpdate}",
                            EMC = $"email-{nOperatorToUpdate}@trn.eu",
                            RAG = $"description-{nOperatorToUpdate}"
                        };
                        qb.BulkInsert<FORN>(new List<FORN>() { fornToUpdate }, b => b.TargetTable("FORN"));

                        var nOperatorToRemove = 2;
                        var fornToRemove = new FORN()
                        {
                            IDN = sinfo.IDN,
                            KFO = $"{nOperatorToRemove}",
                            EMC = $"email-{nOperatorToRemove}@trn.eu",
                            RAG = $"description-{nOperatorToRemove}"
                        };
                        qb.BulkInsert<FORN>(new List<FORN>() { fornToRemove }, b => b.TargetTable("FORN"));

                        qb.Append($"insert into W8UP (IDN, KUO, KOP) values ('{sinfo.IDN}', '{kuo1}', '{fornToUpdate.KFO}')");
                        qb.Execute();
                        qb.Append($"insert into W8UP (IDN, KUO, KOP) values ('{sinfo.IDN}', '{kuo1}', '{fornToRemove.KFO}')");
                        qb.Execute();

                        qb.Append("update FORN set FFO = 'O'");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uowWorkforce, cancellationToken);

                        CleanupTriggers(uowCmd);
                        qb.Append($" update M_FORNEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{sinfo.IDN}' ");
                        qb.Execute();

                        var newEmail = $"newemail-{nOperatorToUpdate}@trn.eu";
                        qb.Append($"update FORN set EMC = '{newEmail}' where KFO = '{nOperatorToUpdate}'");
                        qb.Execute();

                        qb.Append($"UPDATE W8UP SET KUO = '{kuo2}' WHERE IDN = '{sinfo.IDN}' AND KUO = '{kuo1}' AND KOP = '{fornToUpdate.KFO}'");
                        qb.Execute();

                        var nOperatorToCreate = 3;
                        var fornToCreate = new FORN()
                        {
                            IDN = sinfo.IDN,
                            KFO = $"{nOperatorToCreate}",
                            EMC = $"email-{nOperatorToCreate}@trn.eu",
                            RAG = $"description-{nOperatorToCreate}"
                        };
                        qb.BulkInsert<FORN>(new List<FORN>() { fornToCreate }, b => b.TargetTable("FORN"));

                        qb.Append($"insert into W8UP (IDN, KUO, KOP) values ('{sinfo.IDN}', '{kuo1}', '{fornToCreate.KFO}')");
                        qb.Execute();

                        qb.Append("update FORN set FFO = 'O'");
                        qb.Execute();

                        qb.Append("delete FORN where 1=1");
                        qb.AddFilterClause(fornToRemove);
                        Assert.Equal(1, qb.Execute());

                        RunWorkforceSynchronizationTask(uowWorkforce, cancellationToken);

                        if (uowCmd is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uowCmd is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uowCmd is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete));

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(3, mtrighs.Where(item => item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete).Count());

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddWorkForceOperatorToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        var opExtId = $"{sinfo.IDN}{nOperatorToCreate}";
                        CheckWorkforceOperatorCommandContent(mscdmd, MdmCommandCode.AddWorkForceOperatorToHes, $"description-{nOperatorToCreate}", $"email-{nOperatorToCreate}@trn.eu", $"{sinfo.IDN}{kuo1}", opExtId, uowWorkforce);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.UpdateWorkForceOperatorToHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        opExtId = $"{sinfo.IDN}{nOperatorToUpdate}";
                        CheckWorkforceOperatorCommandContent(mscdmd, MdmCommandCode.UpdateWorkForceOperatorToHes, $"description-{nOperatorToUpdate}", newEmail, $"{sinfo.IDN}{kuo2}", opExtId, uowWorkforce);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.RemoveWorkForceOperatorFromHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        opExtId = $"{sinfo.IDN}{nOperatorToRemove}";
                        CheckWorkforceOperatorCommandContent(mscdmd, MdmCommandCode.RemoveWorkForceOperatorFromHes, $"description-{nOperatorToRemove}", $"email-{nOperatorToRemove}@trn.eu", $"{sinfo.IDN}{kuo1}", opExtId, uowWorkforce);

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0031 - #25: From Workforce operational unit creation, update and delete to Command creation from triggers")]
        [InlineData(MdmHesPluginKind.Atlantica)]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestFromDataChangeToCommandCreationForWorkforceOperationalUnitAsync(MdmHesPluginKind pluginKind)
        {
            try
            {
                if (pluginKind != MdmHesPluginKind.Atlantica && pluginKind != MdmHesPluginKind.Zecca && pluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (var uowWorkforce = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(context))
                using (MdmV1UnitOfWork uowCmd =
                    pluginKind == MdmHesPluginKind.Atlantica ?
                    new AtlanticaMasterfileCommandsV1UnitOfWork(uowWorkforce) :
                    (pluginKind == MdmHesPluginKind.Zecca ? 
                    new ZeccaMasterfileCommandsV1UnitOfWork(uowWorkforce) :
                    new IBMMasterfileCommandsV1UnitOfWork(uowWorkforce)))
                using (var uowDevice = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uowWorkforce))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uowWorkforce))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uowWorkforce))
                {
                    await uowCmd.TransactionalAsync(inTransaction =>
                    {
                        var qb = uowCmd.CreateQueryBuilder();

                        CleanUpDbTables(uowCmd, "M_MDMCFG", "SINFO", "FORN", "M_FORNEX", "W8UO", "W8UP", "M_TRIG", "M_TRIGH", "M_SCMD");
                        var sinfo = SampleORM.CreateSampleSINFO(uowCmd, SampleORM.BuildSampleSINFO());
                        ConfigureModule(uowCmd, sinfo.IDN, true, 
                            pluginKind == MdmHesPluginKind.Atlantica ? 
                            MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem : 
                            (pluginKind == MdmHesPluginKind.Zecca ? 
                            MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem :
                            MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem));

                        var mplg = SampleORM.BuildSampleM_PLG(pluginKind, "http://fakehost:1234/SACService/", "http://fakehost:3456/TexnoparkWSFake/", uowCmd.Context, sinfo.IDN, true);
                        mplg = SampleORM.CreateSampleM_PLG(uowCmd, mplg);

                        var enabledTriggers = new List<string>() {
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate,
                        };
                        MasterfilesManagementTestHelper.ConfigureOperatorTriggers(uowCmd, sinfo.IDN, enabledTriggers, true);

                        var status = "A";
                        var kuoToUpdate = "u1";
                        var descrToUpdate = $"unit {kuoToUpdate}";
                        qb.Append($"insert into W8UO (IDN, KUO, RAG, FST) values ('{sinfo.IDN}', '{kuoToUpdate}', '{descrToUpdate}', '{status}')");
                        qb.Execute();

                        var kuoToRemove = "u2";
                        var descrToRemove = $"unit {kuoToUpdate}";
                        qb.Append($"insert into W8UO (IDN, KUO, RAG, FST) values ('{sinfo.IDN}', '{kuoToRemove}', '{descrToRemove}', '{status}')");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uowWorkforce, cancellationToken);

                        CleanupTriggers(uowCmd);
                        qb.Append($" update M_W8UOEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{sinfo.IDN}' ");
                        qb.Execute();

                        var newDescr = $"updated unit {kuoToUpdate}";
                        var newKFO = "999";
                        qb.Append($"update W8UO set RAG = '{newDescr}', KFO = '{newKFO}' where IDN = '{sinfo.IDN}' AND KUO = '{kuoToUpdate}'");
                        qb.Execute();

                        var kuoToCreate = "u3";
                        var descrToCreate = $"unit {kuoToCreate}";
                        qb.Append($"insert into W8UO (IDN, KUO, RAG, FST) values ('{sinfo.IDN}', '{kuoToCreate}', '{descrToCreate}', '{status}')");
                        qb.Execute();

                        qb.Append($"delete W8UO where IDN = '{sinfo.IDN}' AND KUO = '{kuoToRemove}'");
                        Assert.Equal(1, qb.Execute());

                        RunWorkforceSynchronizationTask(uowWorkforce, cancellationToken);

                        if (uowCmd is IAtlanticaMasterfileCommandsV1UnitOfWork atlUow)
                            RunMasterfilesCommandCreationTask(atlUow, cancellationToken);
                        else if (uowCmd is IZeccaMasterfileCommandsV1UnitOfWork zecUow)
                            RunMasterfilesCommandCreationTask(zecUow, cancellationToken);
                        else if (uowCmd is IIBMMasterfileCommandsV1UnitOfWork ibmUow)
                            RunMasterfilesCommandCreationTask(ibmUow, cancellationToken);
                        else
                            Assert.True(false, "Unexpected UOW type");

                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Empty(mtrigs.Where(item => item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete));

                        qb.AppendSelectQuery<M_TRIGH>();
                        var mtrighs = qb.Search<M_TRIGH>();
                        Assert.Equal(3, mtrighs.Where(item => item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate || item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete).Count());

                        qb.AppendSelectQuery<M_SCMD>();
                        var mscmds = qb.Search<M_SCMD>();

                        var dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddOperationalUnitToHes);
                        var mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        var ouExtId = $"{sinfo.IDN}{kuoToCreate}";
                        CheckOperationalUnitCommandContent(mscdmd, MdmCommandCode.AddOperationalUnitToHes, ouExtId, descrToCreate, MdmOperationalUnitKind.Internal, uowWorkforce);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.UpdateOperationalUnitToHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        ouExtId = $"{sinfo.IDN}{kuoToUpdate}";
                        CheckOperationalUnitCommandContent(mscdmd, MdmCommandCode.UpdateOperationalUnitToHes, ouExtId, newDescr, MdmOperationalUnitKind.External, uowWorkforce);

                        dKey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.RemoveOperationalUnitFromHes);
                        mscdmd = mscmds.Single(item => item.DKEY == dKey);
                        ouExtId = $"{sinfo.IDN}{kuoToRemove}";
                        CheckOperationalUnitCommandContent(mscdmd, MdmCommandCode.RemoveOperationalUnitFromHes, ouExtId, null, null, uowWorkforce);

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void CheckOperationalUnitCommandContent(M_SCMD mscdmd, string commandCode, string ouExtId, string description, MdmOperationalUnitKind? kind, IWorkForceSynchronizationV1UnitOfWork uow)
        {
            var cmdContent = CheckCommandContent(mscdmd, ouExtId, commandCode, uow);

            Assert.Equal(MdmServiceKind.All, mscdmd.KS);
            Assert.Equal(MdmStandAloneCommandStatus.Validated, mscdmd.FST);
            Assert.Equal(MdmServiceKind.All, cmdContent.Service);

            switch (commandCode)
            {
                case MdmCommandCode.AddOperationalUnitToHes:
                    var addRawContent = cmdContent.Content.Raw.DeserializeJson<AddOperationalUnitToHesCommandContentV1>(uow.Context);
                    Assert.Equal(addRawContent.Description, description);
                    Assert.Equal(addRawContent.Kind, kind);
                    break;
                case MdmCommandCode.UpdateOperationalUnitToHes:
                    var updateRawContent = cmdContent.Content.Raw.DeserializeJson<UpdateOperationalUnitToHesCommandContentV1>(uow.Context);
                    Assert.Equal(updateRawContent.Description, description);
                    Assert.Equal(updateRawContent.Kind, kind);
                    break;
                case MdmCommandCode.RemoveOperationalUnitFromHes:
                    break;
                default:
                    Assert.True(false, "Unexpected command code");
                    break;
            }
        }

        private void CheckWorkforceOperatorCommandContent(M_SCMD mscdmd, string commandCode, string description, string email, string opUnit, string opExtId, IWorkForceSynchronizationV1UnitOfWork uow)
        {
            var cmdContent = CheckCommandContent(mscdmd, opExtId, commandCode, uow);

            Assert.Equal(MdmServiceKind.All, mscdmd.KS);
            Assert.Equal(MdmStandAloneCommandStatus.Validated, mscdmd.FST);
            Assert.Equal(MdmServiceKind.All, cmdContent.Service);

            switch (commandCode)
            {
                case MdmCommandCode.AddWorkForceOperatorToHes:
                    var addRawContent = cmdContent.Content.Raw.DeserializeJson<AddWorkForceOperatorToHesCommandContentV1>(uow.Context);
                    Assert.Equal(addRawContent.OperationalUnitExternalId.Single(), opUnit);
                    Assert.Equal(addRawContent.Description, description);
                    Assert.Equal(addRawContent.Email, email);
                    break;
                case MdmCommandCode.UpdateWorkForceOperatorToHes:
                    var updateRawContent = cmdContent.Content.Raw.DeserializeJson<UpdateWorkForceOperatorToHesCommandContentV1>(uow.Context);
                    Assert.Equal(updateRawContent.OperationalUnitExternalId.Single(), opUnit);
                    Assert.Equal(updateRawContent.Description, description);
                    Assert.Equal(updateRawContent.Email, email);
                    break;
                case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                    break;
                default:
                    Assert.True(false, "Unexpected command code");
                    break;
            }
        }

        private void CheckSupplyPointDeviceCommandContent(M_SCMD mscdmd, string serial, string commandCode, string codute, IMdmUnitOfWork uow, DateTime? installationDate = null, DateTime? removalDate = null)
        {
            var cmdContent = CheckCommandContent(mscdmd, serial, commandCode, uow, codute);

            Assert.Equal(MdmServiceKind.Electric, mscdmd.KS);
            Assert.Equal(MdmStandAloneCommandStatus.New, mscdmd.FST);
            Assert.Equal(MdmServiceKind.Electric, cmdContent.Service);

            switch (commandCode)
            {
                case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                    var removeRawContent = cmdContent.Content.Raw.DeserializeJson<RemoveDeviceToSupplyPointLinkFromHesCommandContentV1>(uow.Context);
                    Assert.True(CompareToDay(removalDate, removeRawContent.RemovalDate.Value));
                    break;
                case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                    var addRawContent = cmdContent.Content.Raw.DeserializeJson<AddDeviceToSupplyPointLinkToHesCommandContentV1>(uow.Context);
                    Assert.True(CompareToDay(installationDate, addRawContent.InstallationDate.Value));
                    Assert.Null(addRawContent.RemovalDate);
                    break;
                case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                    var updateRawContent = cmdContent.Content.Raw.DeserializeJson<UpdateDeviceToSupplyPointLinkToHesCommandContentV1>(uow.Context);
                    Assert.True(CompareToDay(installationDate, updateRawContent.InstallationDate.Value));
                    Assert.True(CompareToDay(removalDate, updateRawContent.RemovalDate.Value));
                    break;
                case MdmCommandCode.AddWorkForceOperatorToHes:
                    break;
                default:
                    Assert.True(false, "Unexpected command code");
                    break;
            }
        }

        private void CheckDeviceCommandContent(M_SCMD mscdmd, string serial, string commandCode, IMdmUnitOfWork uow, MdmDeviceStatusKind? deviceStatusKind = null)
        {
            var cmdContent = CheckCommandContent(mscdmd, serial, commandCode, uow);

            Assert.Equal(MdmServiceKind.Electric, mscdmd.KS);
            Assert.Equal(MdmStandAloneCommandStatus.New, mscdmd.FST);
            Assert.Equal(MdmServiceKind.Electric, cmdContent.Service);

            switch (commandCode)
            {
                case MdmCommandCode.AddDeviceToHes:
                    var addRawContent = cmdContent.Content.Raw.DeserializeJson<AddDeviceToHesCommandContentV1>(uow.Context);
                    Assert.Equal(deviceStatusKind, addRawContent.DeviceStatusKind);
                    break;
                case MdmCommandCode.UpdateDeviceToHes:
                    var updateRawContent = cmdContent.Content.Raw.DeserializeJson<UpdateDeviceToHesCommandContentV1>(uow.Context);
                    Assert.Equal(deviceStatusKind, updateRawContent.DeviceStatusKind);
                    break;
                case MdmCommandCode.RemoveDeviceFromHes:
                    var removeRawContent = cmdContent.Content.Raw.DeserializeJson<RemoveDeviceFromHesCommandContentV1>(uow.Context);
                    break;
            }
        }

        private void CheckSupplyPointCommandContent(M_SCMD mscdmd, string codute, string commandCode, IMdmUnitOfWork uow, MdmPhysicalDeliveryPointsCategory? category = null, string lineExternalId = null, string supplyPointGroup = null, string positionAddress = null, string positionMunicipality = null)
        {
            var cmdContent = CheckCommandContent(mscdmd, codute, commandCode, uow, codute);

            Assert.Equal(MdmServiceKind.Electric, mscdmd.KS);
            Assert.Equal(MdmStandAloneCommandStatus.New, mscdmd.FST);
            Assert.Equal(MdmServiceKind.Electric, cmdContent.Service);

            switch (commandCode)
            {
                case MdmCommandCode.AddSupplyPointToHes:
                    var addRawContent = cmdContent.Content.Raw.DeserializeJson<AddSupplyPointToHesCommandContentV1>(uow.Context);
                    Assert.Equal(category, addRawContent.PhysicalDeliveryPointsCategory);
                    if (lineExternalId != null)
                        Assert.Equal(lineExternalId, addRawContent.LineExternalId);
                    else
                        Assert.True(addRawContent.LineExternalId.IsNullOrEmpty());
                    if (supplyPointGroup != null)
                        Assert.Equal(supplyPointGroup, addRawContent.SupplyPointGroup);
                    else
                        Assert.True(addRawContent.SupplyPointGroup.IsNullOrEmpty());
                    Assert.Equal(positionAddress, addRawContent.PositionAddress);
                    Assert.Equal(positionMunicipality, addRawContent.PositionMunicipality);
                    break;
                case MdmCommandCode.UpdateSupplyPointToHes:
                    var updateRawContent = cmdContent.Content.Raw.DeserializeJson<UpdateSupplyPointToHesCommandContentV1>(uow.Context);
                    Assert.Equal(category, updateRawContent.PhysicalDeliveryPointsCategory);
                    if (lineExternalId != null)
                        Assert.Equal(lineExternalId, updateRawContent.LineExternalId);
                    else
                        Assert.True(updateRawContent.LineExternalId.IsNullOrEmpty());
                    if (supplyPointGroup != null)
                        Assert.Equal(supplyPointGroup, updateRawContent.SupplyPointGroup);
                    else
                        Assert.True(updateRawContent.SupplyPointGroup.IsNullOrEmpty());
                    Assert.Equal(positionAddress, updateRawContent.PositionAddress);
                    Assert.Equal(positionMunicipality, updateRawContent.PositionMunicipality);
                    break;
                case MdmCommandCode.RemoveSupplyPointFromHes:
                    var removeRawContent = cmdContent.Content.Raw.DeserializeJson<RemoveSupplyPointFromHesCommandContentV1>(uow.Context);
                    break;
            }
        }

        private StandAloneCommandRequestV1 CheckCommandContent(M_SCMD mscdmd, string tid, string commandCode, IMdmUnitOfWork uow, string codute = null)
        {
            Assert.True(!mscdmd.REQID.IsNullOrEmpty());
            Assert.Equal(MdmErpCode.Tamm, mscdmd.SRC);
            Assert.Equal(tid, mscdmd.TID);
            Assert.True(mscdmd.TKEY.IsNullOrEmpty());
            if (codute == null)
                Assert.True(mscdmd.CODUTE.IsNullOrEmpty());
            else
                Assert.Equal(codute, mscdmd.CODUTE);
            Assert.True(mscdmd.KUT.IsNullOrEmpty());
            Assert.True(CompareToDay(mscdmd.DTS, DateTime.Now));
            Assert.True(mscdmd.DTS < mscdmd.DTE);
            Assert.True(!mscdmd.DTF.HasValue);
            Assert.True(mscdmd.FSTD.IsNullOrEmpty());
            Assert.Equal(MdmConstants.MdmOperatorDescription, mscdmd.UCS);
            var cmdContent = mscdmd.DAT.DeserializeJson<StandAloneCommandRequestV1>(uow.Context);
            Assert.Equal(mscdmd.REQID, cmdContent.RequestId);
            if (codute == null)
                Assert.True(cmdContent.SupplyPointCode.IsNullOrEmpty());
            else
                Assert.Equal(codute, cmdContent.SupplyPointCode);
            Assert.Equal(tid, cmdContent.TargetExternalId);
            Assert.Equal(commandCode, cmdContent.Code);
            Assert.True(CompareToDay(cmdContent.StartDate, mscdmd.DTS.Value));
            Assert.Equal(MdmConstants.MdmOperatorDescription, cmdContent.OperatorDescription);
            Assert.Equal(MdmErpCode.Tamm, cmdContent.ErpCode);
            Assert.Equal(MdmStandAloneCommandCreationStrategy.Default, cmdContent.CreationStrategy);
            Assert.True(CompareToDay(mscdmd.UCD, DateTime.Now));

            return cmdContent;
        }

        private void StoreAddress(string idn, string kcom, string dcom, string kst, string street, IMdmUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();

            var cse = new CSE()
            {
                IDN = idn,
                KCOM = kcom,
                DCOM = dcom,
                KPRO = "GR1",
                DPRO = "X",
                SPRO = "Y",
                KREG = "Z",
                DREG = "W"
            };
            qb.BulkInsert<CSE>(new List<CSE>() { cse }, b => b.TargetTable("CSE"));

            var ste = new STE()
            {
                IDN = idn,
                KST = kst,
                KCOM = kcom,
                ZON = "zone1",
                DST = street
            };
            qb.BulkInsert<STE>(new List<STE>() { ste }, b => b.TargetTable("STE"));
        }

        private void CreateLineExternalIdAndPodGroup(string kob, string idn, string kut, string lineExternalId, string supplyPointGroup, IMdmUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($"insert into NTUTE (IDN, KUT, KOB, DTIN, DTEN) VALUES ('{idn}', '{kut}', '{kob}', '20101010', '20501010')");
            qb.Execute();

            qb.Append($"insert into NTOBJ (IDN, KOB, KS, TOB, CODOBJ) VALUES ('{idn}', '{kob}', '{MdmServiceKind.Electric.GetDbValue()}', 'CB', '{lineExternalId}')");
            qb.Execute();

            qb.Append($"insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS) VALUES ('{idn}','GRP','{kut}','00000000','99999999','{supplyPointGroup}')");
            qb.Execute();
        }

        private void CreateLineExternalId(string kob, string idn, string kut, string lineExternalId, IMdmUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($"insert into NTUTE (IDN, KUT, KOB, DTIN, DTEN) VALUES ('{idn}', '{kut}', '{kob}', '20101010', '20501010')");
            qb.Execute();

            qb.Append($"insert into NTOBJ (IDN, KOB, KS, TOB, CODOBJ) VALUES ('{idn}', '{kob}', '{MdmServiceKind.Electric.GetDbValue()}', 'CB', '{lineExternalId}')");
            qb.Execute();
        }

        private void CreatePodGroup(string kob, string idn, string kut, string supplyPointGroup, IMdmUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($"insert into NTUTE (IDN, KUT, KOB, DTIN, DTEN) VALUES ('{idn}', '{kut}', '{kob}', '20101010', '20501010')");
            qb.Execute();

            qb.Append($"insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS) VALUES ('{idn}','GRP','{kut}','00000000','99999999','{supplyPointGroup}')");
            qb.Execute();
        }

        private static void ConfigureModule(IMdmUnitOfWork uow, string idn, bool enabled, string moduleCode)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append($"insert into CFGNEG (IDN, PARAM, VALPARAM) values (@IDN, @PARAM, @VALPARAM)");
            qb.AddParam("IDN", idn);
            qb.AddParam("PARAM", moduleCode);
            qb.AddParam("VALPARAM", enabled ? "X" : string.Empty);
            int affectedRows = qb.Execute();
            Assert.Equal(1, affectedRows);
        }

        private void RunMasterfilesCommandCreationTask(IAtlanticaMasterfileCommandsV1UnitOfWork uowCommands,
            CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultAtlMasterfilesCommandsVirtualServiceConfiguration();
            configuration.AtlMasterfileCommands.Enabled = true;

            var atlCommandsUow = new AtlanticaMasterfileCommandsV1UnitOfWork(uowCommands);

            var mockVirtualService = MockUtils.CreateVirtualServiceMock<AtlanticaMasterfilesCommandsVirtualService, AtlMasterfilesCommandsVirtualServiceConfiguration>(atlCommandsUow, configuration, cancellationToken);

            mockVirtualService.Setup(x => x.BuildAtlMasterfileCommandsV1UnitOfWork()).Returns(atlCommandsUow);

            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunMasterfilesCommandCreationTask(IZeccaMasterfileCommandsV1UnitOfWork uowCommands,
            CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultZecMasterfilesCommandsVirtualServiceConfiguration();
            configuration.ZecMasterfileCommands.Enabled = true;

            var zeccaCommandsUow = new ZeccaMasterfileCommandsV1UnitOfWork(uowCommands);

            var mockVirtualService = MockUtils.CreateVirtualServiceMock<ZeccaMasterfilesCommandsVirtualService, ZecMasterfilesCommandsVirtualServiceConfiguration>(zeccaCommandsUow, configuration, cancellationToken);

            mockVirtualService.Setup(x => x.BuildZecMasterfileCommandsV1UnitOfWork()).Returns(zeccaCommandsUow);

            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunMasterfilesCommandCreationTask(IIBMMasterfileCommandsV1UnitOfWork uowCommands,
            CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultIBMMasterfilesCommandsVirtualServiceConfiguration();
            configuration.IBMMasterfileCommands.Enabled = true;

            var ibmCommandsUow = new IBMMasterfileCommandsV1UnitOfWork(uowCommands);

            var mockVirtualService = MockUtils.CreateVirtualServiceMock<IBMMasterfilesCommandsVirtualService, IBMMasterfilesCommandsVirtualServiceConfiguration>(ibmCommandsUow, configuration, cancellationToken);

            mockVirtualService.Setup(x => x.BuildIBMMasterfileCommandsV1UnitOfWork()).Returns(ibmCommandsUow);

            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunMasterfilesSynchronizationTask(IWarehouseDeviceV1UnitOfWork uowWD, ISupplyPointMeterV1UnitOfWork uowSPM, ISupplyPointV1UnitOfWork uowSP, 
            CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMasterfilesManagementVirtualServiceConfiguration();
            configuration.MasterfileSynchronization.Enabled = true;

            var deviceUow = new WarehouseDeviceV1UnitOfWork(uowWD);
            var supplyPointMeterUow = new SupplyPointMeterV1UnitOfWork(uowSPM);
            var supplyPointUow = new SupplyPointV1UnitOfWork(uowSP);

            var mockVirtualService = MockUtils.CreateVirtualServiceMock<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>(deviceUow, configuration, cancellationToken);

            mockVirtualService.Setup(x => x.BuildWarehouseDeviceV1UnitOfWork()).Returns(deviceUow);
            mockVirtualService.Setup(x => x.BuildSupplyPointMeterV1UnitOfWork()).Returns(supplyPointMeterUow);
            mockVirtualService.Setup(x => x.BuildSupplyPointV1UnitOfWork()).Returns(supplyPointUow);

            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunWorkforceSynchronizationTask(IWorkForceSynchronizationV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMasterfilesManagementVirtualServiceConfiguration();
            configuration.WorkforceSynchronization.Enabled = true;

            var workforceUow = new WorkForceSynchronizationV1UnitOfWork(uow);

            var mockVirtualService = MockUtils.CreateVirtualServiceMock<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>(workforceUow, configuration, cancellationToken);

            mockVirtualService.Setup(x => x.BuildWorkForceSynchronizationV1UnitOfWork()).Returns(workforceUow);
            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void CleanupTriggers(IMdmUnitOfWork uow, string idn = SampleORM.SampleIDN)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" delete from M_TRIG where IDN = '{idn}' ");
            qb.Execute();
        }
    }
}
