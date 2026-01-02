using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_TRIGHDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_TRIGHSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                    CleanUpDbTables(uow, "M_TRIGH", "M_TRIG");

                    // setup
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    var sampleCodmse = TrnRandom.Next(10000000, 99999999).ToString();
                    sampleMse.CODMSE = sampleCodmse;
                    sampleMse.PRT = "11"; //ENEL_2G_GETIS
                    sampleMse.IDTLT = sampleCodmse;
                    var mse = MSEDB.Create(sampleMse, uow);

                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE), uow);

                    var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                    sampleMmu.DMON = new DateTime(2022, 1, 25);
                    sampleMmu = MMUDB.Create(sampleMmu, uow);

                    // no triggers expected
                    TrnStringArrayFilter triggerActions = null;
                    TrnStringArrayFilter triggerTypes = null;
                    TrnStringArrayFilter triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.SupplyPoint, MdmEventTriggerSource.Installation } };
                    TrnStringArrayFilter targetUserCodes = null;
                    TrnStringArrayFilter targetMeterSerials = null;

                    TrnDateTimeFilter creationTimestamp = null;
                    int maxItems = 0;

                    var items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Empty(items);

                    // create trigger for MSE creation
                    var deviceAdditionalInfo = new InternalDeviceInstallationTriggerInfo()
                    {
                        WarehouseDeviceId = sampleMse.GetId(uow.Encryptor),
                        ServiceKind = sampleMse.KS,
                        SupplyPointCode = null,
                        RemoteReadingId = sampleMse.IDTLT,
                        HesProtocolCode = sampleMse.PRT,
                        InstallationDate = new DateTime(2099, 12, 31),
                        SerialNumber = sampleMse.CODMSE,
                        DeviceStatus = MdmDeviceStatusKind.Installed,
                    };

                    M_TRIG trig = new M_TRIG();
                    trig.IDN = sampleMse.IDN;
                    trig.KSRC = sampleMse.KSE;
                    trig.TSRC = "MSE";
                    trig.TACT = MdmEventTriggerAction.HesConfiguration;
                    trig.TYPT = MdmEventTriggerType.DeviceInstallation;
                    trig.DTT = DateTime.Now.AddMinutes(-5);
                    trig.DAT = deviceAdditionalInfo.SerializeAsJson(uow.Context);
                    trig.FST = MdmEventTriggerStatus.New;
                    M_TRIGDB.BulkInsert(new List<M_TRIG>() { trig }, uow);

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Empty(items);

                    // set filter by source
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.Meter, MdmEventTriggerSource.Installation } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(1, items.Count);

                    // set filter by meterSerial and userCode (wrong and that not should be applied)
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.Meter, MdmEventTriggerSource.Installation } };
                    targetMeterSerials = new TrnStringArrayFilter() { Value = new List<string>() { sampleCodmse } };
                    targetUserCodes = new TrnStringArrayFilter() { Value = new List<string>() { sampleCodmse } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(1, items.Count);

                    // set filter by action (wrong)
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.Meter, MdmEventTriggerSource.Installation } };
                    targetMeterSerials = new TrnStringArrayFilter() { Value = new List<string>() { sampleCodmse } };
                    targetUserCodes = new TrnStringArrayFilter() { Value = new List<string>() { sampleCodmse } };
                    triggerActions = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerAction.TrnHesProtocolCodesUpdate } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Empty(items);

                    // set filter by action (Ok)
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.Meter, MdmEventTriggerSource.Installation } };
                    targetMeterSerials = new TrnStringArrayFilter() { Value = new List<string>() { sampleCodmse } };
                    triggerActions = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerAction.HesConfiguration } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(1, items.Count);

                    // create a M_TRIGH
                    M_TRIGH trigh = new M_TRIGH();
                    trigh.IDN = trig.IDN;
                    trigh.KSRC = trig.KSRC;
                    trigh.TSRC = trig.TSRC;
                    trigh.TACT = trig.TACT;
                    trigh.TYPT = trig.TYPT;
                    trigh.DTT = trig.DTT;
                    trigh.DTP = trig.DTT.AddMinutes(1);
                    trigh.DAT = trig.DAT;
                    trigh.FST = MdmEventTriggerStatus.Completed;
                    M_TRIGHDB.BulkInsert(new List<M_TRIGH>() { trigh }, uow);

                    // set filter by action (Ok)
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.Meter, MdmEventTriggerSource.Installation } };
                    targetMeterSerials = new TrnStringArrayFilter() { Value = new List<string>() { sampleCodmse } };
                    
                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(2, items.Count);

                    // create trigger for UTE creation

                    var supplyPointAdditonalInfo = new InternalSupplyPointConfigurationTriggerInfo()
                    {
                        Id = (new UTEKEY() { IDN = sampleUte.IDN, KUT = sampleUte.KUT }).GetId(uow.Encryptor),
                        Service = MdmServiceKind.Electric,
                        Code = sampleUte.CODUTE,
                        Municipality = $"Municipality-{sampleUte.KCOM}",
                        Street = $"Street-{sampleUte.KCOM}",
                        StreetNumber = TrnRandom.Next(20, 100),
                        PhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                        SupplyPointGroup = $"Group-{sampleUte.KS}",
                        LineExternalId = "LineID",
                    };

                    trig = new M_TRIG();
                    trig.IDN = sampleUte.IDN;
                    trig.KSRC = sampleUte.KUT;
                    trig.TSRC = "UTE";
                    trig.TACT = MdmEventTriggerAction.ExtMasterfileSupplyPointCreate;
                    trig.TYPT = MdmEventTriggerType.SupplyPointChange;
                    trig.DTT = DateTime.Now.AddMinutes(-5);
                    trig.DAT = supplyPointAdditonalInfo.SerializeAsJson(uow.Context);
                    trig.FST = MdmEventTriggerStatus.New;
                    M_TRIGDB.BulkInsert(new List<M_TRIG>() { trig }, uow);

                    // same previous search filters, nothing should change in result
                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(2, items.Count);

                    // set filter by source
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.SupplyPoint } };
                    triggerActions = targetMeterSerials = targetUserCodes = null;

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(1, items.Count);
                    Assert.Contains(sampleUte.CODUTE, items[0].DAT);

                    // set filter by source and userCode (Ok)
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.SupplyPoint } };
                    targetUserCodes = new TrnStringArrayFilter() { Value = new List<string>() { sampleUte.CODUTE } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(1, items.Count);
                    Assert.Contains(sampleUte.CODUTE, items[0].DAT);

                    // set filter by source and userCode (wrong)
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.SupplyPoint } };
                    targetUserCodes = new TrnStringArrayFilter() { Value = new List<string>() { "XXX" } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Empty(items);

                    // create trigger for MMU creation

                    deviceAdditionalInfo.InstallationDate = sampleMmu.DMON;

                    trig = new M_TRIG();
                    trig.IDN = sampleMmu.IDN;
                    trig.KSRC = sampleMmu.KMU;
                    trig.TSRC = "MMU";
                    trig.TACT = MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation;
                    trig.TYPT = MdmEventTriggerType.DeviceInstallation;
                    trig.DTT = DateTime.Now.AddMinutes(-5);
                    trig.DAT = deviceAdditionalInfo.SerializeAsJson(uow.Context);
                    trig.FST = MdmEventTriggerStatus.New;
                    M_TRIGDB.BulkInsert(new List<M_TRIG>() { trig }, uow);

                    // set filter by source and userCode (Ok)
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.SupplyPoint, MdmEventTriggerSource.Installation } };
                    targetUserCodes = new TrnStringArrayFilter() { Value = new List<string>() { sampleUte.CODUTE } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(2, items.Count);
                    Assert.Contains(sampleUte.CODUTE, items.Where(x => x.TSRC == MdmEventTriggerSource.SupplyPoint).First().DAT);
                    Assert.Contains(sampleMse.GetId(uow.Encryptor), items.Where(x => x.TSRC == MdmEventTriggerSource.Installation).First().DAT);

                    // set filter by source and userCode and meterSerial
                    triggerSources = new TrnStringArrayFilter() { Value = new List<string>() { MdmEventTriggerSource.SupplyPoint, MdmEventTriggerSource.Installation } };
                    targetUserCodes = new TrnStringArrayFilter() { Value = new List<string>() { sampleUte.CODUTE } };
                    targetMeterSerials = new TrnStringArrayFilter() { Value = new List<string>() { sampleMse.CODMSE } };

                    items = M_TRIGHDB.Search(new List<string>() { SampleORM.SampleIDN }, triggerActions, triggerTypes, triggerSources, targetUserCodes, targetMeterSerials, creationTimestamp, maxItems, uow);

                    Assert.Equal(2, items.Count);
                    Assert.Contains(sampleUte.CODUTE, items.Where(x => x.TSRC == MdmEventTriggerSource.SupplyPoint).First().DAT);
                    Assert.Contains(sampleMse.GetId(uow.Encryptor), items.Where(x => x.TSRC == MdmEventTriggerSource.Installation).First().DAT);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_TRIGH a, M_TRIGH b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.ID == b.ID);
        }
    }
}
