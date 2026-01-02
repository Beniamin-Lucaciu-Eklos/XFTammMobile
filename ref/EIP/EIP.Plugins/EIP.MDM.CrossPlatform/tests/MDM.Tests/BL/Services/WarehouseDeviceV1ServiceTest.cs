using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.Tests.TriggerSettings;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class WarehouseDeviceV1ServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void SearchForApiExtendedTest()
        {
            using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {

                    var constraint = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Constraints();
                    var filters = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Filters();
                    filters.DeviceHesProtocol= new  TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string> { "CEWE" } };
                    var searchE = uow.WarehouseDeviceV1Service.SearchExtended(constraint, filters, new TrnSearchSettingsV1() { MaxItems = 10 }, true);
                    var search = uow.WarehouseDeviceV1Service.Search(constraint, filters, new TrnSearchSettingsV1() { MaxItems = 10 },true);
                    Assert.Equal(filters.DeviceHesProtocol.Value[0], searchE[0].Brand);
                    Assert.Equal(filters.DeviceHesProtocol.Value[0], search[0].Brand);

                    constraint = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Constraints();
                    filters = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Filters();
                    filters.MeterSizeClass = new TrnEnumArrayFilter<MdmExternalSizeClassKind>() { Mode = TrnFilterMode.Equal, Value = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.Gme } };
                    searchE = uow.WarehouseDeviceV1Service.SearchExtended(constraint, filters, new TrnSearchSettingsV1() { MaxItems = 10 }, true);
                    search = uow.WarehouseDeviceV1Service.Search(constraint, filters, new TrnSearchSettingsV1() { MaxItems = 10 }, true);
                    Assert.Equal(filters.MeterSizeClass.Value[0], searchE[0].SizeClass.Value);
                    Assert.Equal(filters.MeterSizeClass.Value[0], search[0].SizeClass.Value);

                    constraint = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Constraints();
                    filters = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Filters();
                    filters.SerialNumber= new TrnStringArrayFilter() { Value = new List<string> { "QIT19861029" } };
                    searchE = uow.WarehouseDeviceV1Service.SearchExtended(constraint, filters, new TrnSearchSettingsV1() { MaxItems = 10 }, true);
                    Assert.Equal(filters.SerialNumber.Value[0], searchE[0].SerialNumber);

                    constraint = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Constraints();
                    filters = new Abstractions.V1.WarehouseDevices.WarehouseDeviceV1Filters();
                    
                    filters.Description= new TrnStringFilter() { Value =  "CEWE Prometer W" };
                    searchE = uow.WarehouseDeviceV1Service.SearchExtended(constraint, filters, new TrnSearchSettingsV1() { MaxItems = 10 }, true);
                    Assert.Equal(filters.Description.Value, searchE[0].Description);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SearchForEnabledServicesForMasterfileMgmtTest()
        {
            using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var idn1 = "9901";
                        var idn2 = "9902";
                        var idn3 = "9903";

                        CleanUpDbTables(uow, "SINFO");

                        var sinfo1 = new SINFO() { IDN = idn1 };
                        SINFODB.Create(sinfo1, uow);
                        var companyId1 = sinfo1.GetId(uow.Encryptor);
                        var sinfo2 = new SINFO() { IDN = idn2 };
                        SINFODB.Create(sinfo2, uow);
                        var companyId2 = sinfo2.GetId(uow.Encryptor);
                        var sinfo3 = new SINFO() { IDN = idn3 };
                        SINFODB.Create(sinfo3, uow);
                        var companyId3 = sinfo3.GetId(uow.Encryptor);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn1, new List<MdmServiceKind>() { MdmServiceKind.Electric });
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn1, new List<MdmServiceKind>() { MdmServiceKind.Electric });

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn2, null, false, false, false);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn2, null, false, false, false);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn3, new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas, MdmServiceKind.Water }, false, true, true);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn3, new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas, MdmServiceKind.Water }, false, true, true);

                        var companies = uow.Framework.SearchCompanies(false, null, null);
                        var masterfilesEnabledMgmt = uow.Masterfiles.GetManagedMasterfileDeviceOfAllCompanies(uow.Context, companies, (companyId, searchParams) => uow.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));

                        Assert.True(masterfilesEnabledMgmt.ContainsKey(companyId1));
                        Assert.False(masterfilesEnabledMgmt.ContainsKey(companyId2));
                        Assert.True(masterfilesEnabledMgmt.ContainsKey(companyId3));

                        Assert.Single(masterfilesEnabledMgmt[companyId1]);
                        Assert.Contains(MdmServiceKind.Electric, masterfilesEnabledMgmt[companyId1]);

                        Assert.Equal(2, masterfilesEnabledMgmt[companyId3].Count);
                        Assert.Contains(MdmServiceKind.Gas, masterfilesEnabledMgmt[companyId3]);
                        Assert.Contains(MdmServiceKind.Water, masterfilesEnabledMgmt[companyId3]);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public void SynchronizeAndGenerateTriggerOnEnabledServicesTest(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
            {
                uow.Transactional(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_MSEEX", "M_MMUEX", "MMU", "MSE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE", "M_SCFG");

                        var idn1 = "ZP01";
                        var idn2 = "ZP02";
                        var sinfo1 = SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn1), uow);
                        var sinfo2 = SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn2), uow);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(
                           new string[] { sinfo1.GetId(uow.Encryptor), sinfo2.GetId(uow.Encryptor) });
                        // Create the device 1 on IDN1
                        var codmseAndIdtlt1 = TrnRandom.Next(100000, 999999).ToString();
                        var mseI1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo1.IDN, codmseAndIdtlt1);
                        mseI1.IDTLT = codmseAndIdtlt1;
                        mseI1.PRT = "01";
                        var mse1 = MSEDB.Create(mseI1, uow);
                        // Create the device 2 on IDN2
                        var codmseAndIdtlt2 = TrnRandom.Next(100000, 999999).ToString();
                        var mseI2 = SampleORM.BuildSampleMSE(MdmServiceKind.Water, uow.Context, sinfo2.IDN, codmseAndIdtlt2);
                        mseI2.IDTLT = codmseAndIdtlt2;
                        mseI2.PRT = "02";
                        var mse2 = MSEDB.Create(mseI2, uow);
                        // Create the device 3 on IDN2
                        var codmseAndIdtlt3 = TrnRandom.Next(100000, 999999).ToString();
                        var mseI3 = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context, sinfo2.IDN, codmseAndIdtlt3);
                        mseI3.IDTLT = codmseAndIdtlt3;
                        mseI3.PRT = "03";
                        var mse3 = MSEDB.Create(mseI3, uow);
                        // Create the device 4 on IDN2
                        var codmseAndIdtlt4 = TrnRandom.Next(100000, 999999).ToString();
                        var mseI4 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo2.IDN, codmseAndIdtlt4);
                        mseI4.IDTLT = codmseAndIdtlt4;
                        mseI4.PRT = "03";
                        var mse4 = MSEDB.Create(mseI4, uow);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn1, new List<MdmServiceKind>() { MdmServiceKind.Electric });
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn1, new List<MdmServiceKind>() { MdmServiceKind.Electric });

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn2, new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Water });
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn2, new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Water });

                        await uow.WarehouseDeviceV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"select IDN, KSE from m_mseex where IDN=@IDN and KSE=@KSE");
                        qb.AddParam("IDN", mseI1.IDN);
                        qb.AddParam("KSE", mseI1.KSE);
                        var dbMseex1 = qb.Load<MSEEx>();
                        Assert.NotNull(dbMseex1);

                        qb.Append(@"select IDN, KSE  from m_mseex where IDN=@IDN and KSE=@KSE");
                        qb.AddParam("IDN", mseI2.IDN);
                        qb.AddParam("KSE", mseI2.KSE);
                        var dbMseex2 = qb.Load<MSEEx>();
                        Assert.NotNull(dbMseex2);

                        qb.Append(@"select IDN, KSE from m_mseex where IDN=@IDN and KSE=@KSE");
                        qb.AddParam("IDN", mseI3.IDN);
                        qb.AddParam("KSE", mseI3.KSE);
                        var dbMseex3 = qb.Load<MSEEx>();
                        Assert.Null(dbMseex3);

                        qb.Append(@"select IDN, KSE  from m_mseex where IDN=@IDN and KSE=@KSE");
                        qb.AddParam("IDN", mseI4.IDN);
                        qb.AddParam("KSE", mseI4.KSE);
                        var dbMseex4 = qb.Load<MSEEx>();
                        Assert.NotNull(dbMseex4);

                        CleanUpDbTables(uow, "M_SCFG");

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo1.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric });
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo1.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric });

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo2.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric });
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo2.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric });

                        await uow.WarehouseDeviceV1Service.CheckDataChangeForTriggerCreationAsync(10, 1, 240, cancellationToken).ConfigureAwait(false);

                        // check that only triggers for enabled services are created
                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>();
                        Assert.Equal(4, mtrigs.Count());

                        Assert.Equal(2, mtrigs.Where(x => x.IDN == idn1).Count());
                        Assert.Equal(2, mtrigs.Where(x => x.IDN == idn1 && x.DAT.Contains(mseI1.IDTLT)).Count());
                        Assert.Single(mtrigs.Where(x => x.IDN == idn1 && x.TACT == MdmEventTriggerAction.HesConfiguration));
                        Assert.Single(mtrigs.Where(x => x.IDN == idn1 && x.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceCreate));

                        Assert.Equal(2, mtrigs.Where(x => x.IDN == idn2).Count());
                        Assert.Equal(2, mtrigs.Where(x => x.IDN == idn2 && x.DAT.Contains(mseI4.IDTLT)).Count());
                        Assert.Single(mtrigs.Where(x => x.IDN == idn2 && x.TACT == MdmEventTriggerAction.HesConfiguration));
                        Assert.Single(mtrigs.Where(x => x.IDN == idn2 && x.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceCreate));
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public void SearchDeviceByExternalIdentifierTest(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_MSEEX", "M_MMUEX", "MMU", "MSE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE", "M_SCFG");

                        var idn1 = "ZP01";
                        var idn2 = "ZP02";
                        var sinfo1 = SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn1), uow);
                        var sinfo2 = SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn2), uow);
                        var companyId1 = sinfo1.GetId(uow.Encryptor);
                        var companyId2 = sinfo2.GetId(uow.Encryptor);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(
                           new string[] { sinfo1.GetId(uow.Encryptor), sinfo2.GetId(uow.Encryptor) });
                        // Create the device 1 on IDN1
                        var codmse1 = "000001";
                        var idtlt1 = "A00001";
                        var mseI1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo1.IDN, codmse1, idtlt1);
                        mseI1.PRT = "01";
                        var mse1 = MSEDB.Create(mseI1, uow);
                        // Create the device 2 on IDN1
                        var codmse2 = "000002";
                        var idtlt2 = "A00002";
                        var codmseAndIdtlt2 = TrnRandom.Next(100000, 999999).ToString();
                        var mseI2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo1.IDN, codmse2, idtlt2);
                        mseI2.PRT = "02";
                        var mse2 = MSEDB.Create(mseI2, uow);
                        // Create the device 3 on IDN2
                        var codmse3 = "000003";
                        var idtlt3 = "A00003";
                        var mseI3 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo2.IDN, codmse3, idtlt3);
                        mseI3.PRT = "03";
                        var mse3 = MSEDB.Create(mseI3, uow);
                        // Create the device 4 on IDN2
                        var codmse4 = "000004";
                        var idtlt4 = "A00004";
                        var mseI4 = SampleORM.BuildSampleMSE(MdmServiceKind.Water, uow.Context, sinfo2.IDN, codmse4, idtlt4);
                        mseI4.PRT = "03";
                        var mse4 = MSEDB.Create(mseI4, uow);
                        // duplicated serial on IDN2
                        var codmse5 = "000005";
                        var idtlt5 = "A00005";
                        var mseI5 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo2.IDN, codmse5, idtlt5);
                        mseI5.PRT = "03";
                        var mse5 = MSEDB.Create(mseI5, uow);
                        // duplicated serial
                        var mseI5b = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo2.IDN, codmse5, idtlt5);
                        mseI5b.PRT = "03";
                        var mse5b = MSEDB.Create(mseI5b, uow);

                        List<WarehouseDeviceV1> devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Water, companyId1, new TrnStringFilter(codmse1), null, new TrnSearchSettingsV1() { MaxItems = 10 });
                        Assert.Empty(devices);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Water, companyId1, null, new TrnStringFilter(idtlt1), new TrnSearchSettingsV1() { MaxItems = 10 });
                        Assert.Empty(devices);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId1, new TrnStringFilter(codmse1), null, new TrnSearchSettingsV1() { MaxItems = 10 });
                        var device = devices.Single();
                        Assert.Equal(codmse1, device.SerialNumber);
                        Assert.Equal(idtlt1, device.RemoteReadingId);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId1, null, new TrnStringFilter(idtlt2), new TrnSearchSettingsV1() { MaxItems = 10 });
                        device = devices.Single();
                        Assert.Equal(codmse2, device.SerialNumber);
                        Assert.Equal(idtlt2, device.RemoteReadingId);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId2, new TrnStringFilter(codmse3), null, new TrnSearchSettingsV1() { MaxItems = 10 });
                        device = devices.Single();
                        Assert.Equal(codmse3, device.SerialNumber);
                        Assert.Equal(idtlt3, device.RemoteReadingId);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId2, null, new TrnStringFilter(idtlt3), new TrnSearchSettingsV1() { MaxItems = 10 });
                        device = devices.Single();
                        Assert.Equal(codmse3, device.SerialNumber);
                        Assert.Equal(idtlt3, device.RemoteReadingId);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId2, new TrnStringFilter(codmse4), null, new TrnSearchSettingsV1() { MaxItems = 10 });
                        Assert.Empty(devices);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId2, null, new TrnStringFilter(idtlt4), new TrnSearchSettingsV1() { MaxItems = 10 });
                        Assert.Empty(devices);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId2, new TrnStringFilter(codmse5), null, new TrnSearchSettingsV1() { MaxItems = 1 });
                        device = devices.Single();
                        Assert.Equal(companyId2, device.Company.Id);

                        devices = uow.Masterfiles.SearchByExternalIdentifier(MdmServiceKind.Electric, companyId2, new TrnStringFilter(codmse5), null, new TrnSearchSettingsV1() { MaxItems = 2 });
                        Assert.Equal(2, devices.Count);
                        Assert.Equal(codmse5, devices.ElementAt(0).SerialNumber);
                        Assert.Equal(codmse5, devices.ElementAt(1).SerialNumber);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }
    }
}