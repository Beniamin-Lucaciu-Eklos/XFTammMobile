using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.DAL.ORM.FORN;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FORNEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_W8UOEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UP;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator.MdmWorkforceSynchronizationEnums;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class WorkForceOperationalUnitV1ServiceTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GeTestDataForSyncMissingUO()
        {
            yield return new object[] { CancellationToken.None, true, true };
            yield return new object[] { CancellationToken.None, true, false };
            yield return new object[] { CancellationToken.None, false, false };
            yield return new object[] { CancellationToken.None, false, true };
        }

        [Theory, MemberData(nameof(GeTestDataForSyncMissingUO))]
        public async Task SyncMissingOperativeUnitsTestAsync(CancellationToken cancellationToken, bool isCreationTriggerEnabled, bool isConfigEnabled)
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                    var enabledTriggers1 = new List<string>() {
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate,
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete
                    };
                    if (isCreationTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate);
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementOperationalUnit, isConfigEnabled);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var uoRows1 = 15;
                    var uoExRows1 = 4;
                    var uoData1 = CreateUOData(idn1, uoRows1, "Descr-", uow);
                    var uoExData1 = CreateUOExData(idn1, uoExRows1, "ExDescr-", uow);

                    await uow.WorkforceOperationalUnitV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, cancellationToken).ConfigureAwait(false);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_W8UOEX>();
                    var uoexs = qb.Search<M_W8UOEX>();

                    var uoexs1 = uoexs.Where(item => item.IDN == idn1);
                    if (isCreationTriggerEnabled && isConfigEnabled)
                    {
                        Assert.Equal(uoRows1, uoexs1.Count());
                        Assert.True(uoexs1.All(item => uoData1.Where(uo => uo.IDN == item.IDN && uo.KUO == item.KUO).Count() == 1));
                        Assert.True(uoData1.All(item => uoexs1.Where(uoex => uoex.IDN == item.IDN && uoex.KUO == item.KUO).Count() == 1));
                    }
                    else
                    {
                        Assert.Equal(uoExRows1, uoexs1.Count());
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> GetTestDataForSyncMissingOperators()
        {
            yield return new object[] { CancellationToken.None, true, true };
            yield return new object[] { CancellationToken.None, true, false };
            yield return new object[] { CancellationToken.None, false, false };
            yield return new object[] { CancellationToken.None, false, true };
        }

        [Theory, MemberData(nameof(GetTestDataForSyncMissingOperators))]
        public async Task SyncMissingOperatorsTestAsync(CancellationToken cancellationToken, bool isCreationTriggerEnabled, bool isConfigEnabled)
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "FORN", "M_FORNEX");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                    var enabledTriggers1 = new List<string>() {
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete
                    };
                    if (isCreationTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate);
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, isConfigEnabled);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var opRows1 = 15;
                    var opExRows1 = 4;
                    var opData1 = CreateOPData(idn1, opRows1, "Descr-", uow);
                    var opExData1 = CreateOPExData(idn1, opExRows1, "ExDescr-", uow);
                    int nOpToSync1 = CountRowsWithFFOToSync(opRows1);
                    int nExistingOp1 = CountRowsWithFFOToSync(opExRows1);

                    await uow.WorkforceOperatorV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, cancellationToken).ConfigureAwait(false);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_FORNEX>();
                    var opexs = qb.Search<M_FORNEX>();

                    var opexs1 = opexs.Where(item => item.IDN == idn1);
                    if (isCreationTriggerEnabled && isConfigEnabled)
                    {
                        Assert.Equal(nOpToSync1, opexs1.Count());
                        Assert.True(opexs1.All(item => opData1.Where(uo => uo.IDN == item.IDN && uo.KFO == item.KFO).Count() == 1));
                        Assert.True(opData1.All(item => !IsFFOToSyncronize(GetFFOForIdx(int.Parse(item.KFO))) || opexs1.Where(uoex => uoex.IDN == item.IDN && uoex.KFO == item.KFO).Count() == 1));
                    }
                    else
                    {
                        Assert.Equal(nExistingOp1, opexs1.Count());
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> GetTestDataForUOTriggerCreation()
        {
            yield return new object[] { CancellationToken.None, true, true, true, true };
            yield return new object[] { CancellationToken.None, false, true, true, true };
            yield return new object[] { CancellationToken.None, true, false, true, true };
            yield return new object[] { CancellationToken.None, false, false, true, true };
            yield return new object[] { CancellationToken.None, true, true, false, true };
            yield return new object[] { CancellationToken.None, false, true, false, true };
            yield return new object[] { CancellationToken.None, true, false, false, true };
            yield return new object[] { CancellationToken.None, false, false, false, true };
            yield return new object[] { CancellationToken.None, true, true, true, false };
            yield return new object[] { CancellationToken.None, false, true, true, false };
            yield return new object[] { CancellationToken.None, true, false, true, false };
            yield return new object[] { CancellationToken.None, false, false, true, false };
            yield return new object[] { CancellationToken.None, true, true, false, false };
            yield return new object[] { CancellationToken.None, false, true, false, false };
            yield return new object[] { CancellationToken.None, true, false, false, false };
            yield return new object[] { CancellationToken.None, false, false, false, false };
        }

        [Theory, MemberData(nameof(GetTestDataForUOTriggerCreation))]
        public async Task TriggerOperativeUnitsTestAsync(CancellationToken cancellationToken, bool isCreateTriggerEnabled, bool isUpdateTriggerEnabled, bool isDeleteTriggerEnabled, bool isConfigEnabled)
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                    var enabledTriggers1 = new List<string>();
                    if (isUpdateTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate);
                    if (isDeleteTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete);
                    if (isCreateTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate);
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementOperationalUnit, isConfigEnabled);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var uoRows1 = 15;
                    var uoExRows1 = 4;
                    var uoToRemove = 2;
                    Assert.True(uoRows1 > uoExRows1);
                    Assert.True(uoExRows1 > uoToRemove);
                    var uoData1 = CreateUOData(idn1, uoRows1, "Descr-", uow, startFromIdx: uoToRemove);
                    var uoExData1 = CreateUOExData(idn1, uoExRows1, "ExDescr-", uow);

                    await uow.WorkforceOperationalUnitV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, cancellationToken).ConfigureAwait(false);

                    await uow.WorkforceOperationalUnitV1Service.CheckDataChangeForTriggerCreationAsync(10, 2, enabledTriggersForCompanies, 24, cancellationToken).ConfigureAwait(false);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_TRIG>();
                    var triggers = qb.Search<M_TRIG>();

                    var nExpectedTriggers = 0;
                    if (isConfigEnabled)
                    {
                        if (isCreateTriggerEnabled) nExpectedTriggers += uoRows1 - uoExRows1;
                        if (isUpdateTriggerEnabled) nExpectedTriggers += uoExRows1 - uoToRemove;
                        if (isDeleteTriggerEnabled) nExpectedTriggers += uoToRemove;
                    }
                    Assert.Equal(nExpectedTriggers, triggers.Where(item => item.IDN == idn1).Count());

                    if (isConfigEnabled && isCreateTriggerEnabled)
                    {
                        Assert.Equal(uoRows1 - uoExRows1, triggers.Where(item => item.IDN == idn1 && item.FST == MdmEventTriggerStatus.New && item.FSTD.IsNullOrEmpty() && item.TSRC == nameof(W8UO) && item.TYPT == MdmEventTriggerType.WorkforceOperationalUnitChange && item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate).Count());

                        var creationTriggers = triggers.Where(item => item.IDN == idn1 && item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate);
                        foreach (var trig in creationTriggers)
                        {
                            var trigInfo = trig.DAT.DeserializeJson<InternalWorkforceOperationalUnitCreateTriggerInfo>(uow.Context);
                            var testData = uoData1.Single(item => item.IDN == idn1 && item.KUO == trig.KSRC);
                            Assert.Equal(testData.RAG, trigInfo.Description);
                            if (testData.KFO == null)
                                Assert.Equal(WorkForceOperationalUnitKind.Internal, trigInfo.Kind);
                            else
                                Assert.Equal(WorkForceOperationalUnitKind.External, trigInfo.Kind);
                        }
                    }

                    if (isConfigEnabled && isUpdateTriggerEnabled)
                    {
                        Assert.Equal(uoExRows1 - uoToRemove, triggers.Where(item => item.IDN == idn1 && item.FST == MdmEventTriggerStatus.New && item.FSTD.IsNullOrEmpty() && item.TSRC == nameof(W8UO) && item.TYPT == MdmEventTriggerType.WorkforceOperationalUnitChange && item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate).Count());

                        var updateTriggers = triggers.Where(item => item.IDN == idn1 && item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate);
                        foreach (var trig in updateTriggers)
                        {
                            var trigInfo = trig.DAT.DeserializeJson<InternalWorkforceOperationalUnitUpdateTriggerInfo>(uow.Context);
                            var testData = uoData1.Single(item => item.IDN == idn1 && item.KUO == trig.KSRC);
                            Assert.Equal(testData.RAG, trigInfo.Description);
                            if (testData.KFO == null)
                                Assert.Equal(WorkForceOperationalUnitKind.Internal, trigInfo.Kind);
                            else
                                Assert.Equal(WorkForceOperationalUnitKind.External, trigInfo.Kind);
                        }
                    }

                    if (isConfigEnabled && isDeleteTriggerEnabled)
                    {
                        Assert.Equal(uoToRemove, triggers.Where(item => item.IDN == idn1 && item.FST == MdmEventTriggerStatus.New && item.FSTD.IsNullOrEmpty() && item.TSRC == nameof(W8UO) && item.TYPT == MdmEventTriggerType.WorkforceOperationalUnitChange && item.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete).Count());
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> GetTestDataForOperatorsTriggerCreation()
        {
            yield return new object[] { CancellationToken.None, true, true, true, true };
            yield return new object[] { CancellationToken.None, false, true, true, true };
            yield return new object[] { CancellationToken.None, true, false, true, true };
            yield return new object[] { CancellationToken.None, false, false, true, true };
            yield return new object[] { CancellationToken.None, true, true, false, true };
            yield return new object[] { CancellationToken.None, false, true, false, true };
            yield return new object[] { CancellationToken.None, true, false, false, true };
            yield return new object[] { CancellationToken.None, false, false, false, true };
            yield return new object[] { CancellationToken.None, true, true, true, false };
            yield return new object[] { CancellationToken.None, false, true, true, false };
            yield return new object[] { CancellationToken.None, true, false, true, false };
            yield return new object[] { CancellationToken.None, false, false, true, false };
            yield return new object[] { CancellationToken.None, true, true, false, false };
            yield return new object[] { CancellationToken.None, false, true, false, false };
            yield return new object[] { CancellationToken.None, true, false, false, false };
            yield return new object[] { CancellationToken.None, false, false, false, false };
        }

        [Theory, MemberData(nameof(GetTestDataForOperatorsTriggerCreation))]
        public async Task TriggerOperatorsTestAsync(CancellationToken cancellationToken, bool isCreateTriggerEnabled, bool isUpdateTriggerEnabled, bool isDeleteTriggerEnabled, bool isConfigEnabled)
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG", "FORN", "M_FORNEX", "W8UP");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                    var enabledTriggers1 = new List<string>();
                    if (isUpdateTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate);
                    if (isDeleteTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete);
                    if (isCreateTriggerEnabled)
                        enabledTriggers1.Add(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate);
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, isConfigEnabled);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var uoData1 = CreateUOData(idn1, 4, "DescrUO-", uow);

                    var email = "test@forn.it";
                    var opRows1 = 15;
                    var opExRows1 = 4;
                    var opToRemove = 2;
                    Assert.True(opRows1 > opExRows1);
                    Assert.True(opExRows1 > opToRemove);
                    var opData1 = CreateOPData(idn1, opRows1, "Descr-", uow, startFromIdx: opToRemove, email: email);
                    var upData1 = CreateUPData(uoData1, opData1, opToRemove, uow);
                    var opExData1 = CreateOPExData(idn1, opExRows1, "ExDescr-", uow, upData1);

                    await uow.WorkforceOperatorV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, cancellationToken).ConfigureAwait(false);

                    await uow.WorkforceOperatorV1Service.CheckDataChangeForTriggerCreationAsync(10, 2, enabledTriggersForCompanies, 24, cancellationToken).ConfigureAwait(false);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_TRIG>();
                    var triggers = qb.Search<M_TRIG>();

                    foreach (var forn in opData1)
                    {
                        var idx = int.Parse(forn.KFO);
                        var toSync = IsFFOToSyncronize(GetFFOForIdx(idx));
                        if (isConfigEnabled && toSync && isCreateTriggerEnabled)
                        {
                            if (!opExData1.Exists(e => e.IDN == forn.IDN && e.KFO == forn.KFO))
                            {
                                var trig = triggers.Single(e => e.FST == MdmEventTriggerStatus.New && e.IDN == forn.IDN && e.KSRC == forn.KFO && e.TYPT == MdmEventTriggerType.WorkforceOperatorChange && e.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate);
                                
                                var trigInfo = trig.DAT.DeserializeJson<InternalWorkforceOperatorCreateTriggerInfo>(uow.Context);

                                Assert.Equal(forn.RAG, trigInfo.Description);

                                if (GetFFOForIdx(idx) == ProviderKind.Operator.GetDbValue())
                                {
                                    var testUos = upData1.ElementAt(idx - opToRemove);
                                    var testKuos = testUos.Select(e => e.KUO).ToList();

                                    Assert.True((testKuos.IsNullOrEmpty() && trigInfo.OperationalUnits.IsNullOrEmpty()) || (testKuos.Count() == trigInfo.OperationalUnits.Count));
                                    foreach (var uo in testKuos)
                                    {
                                        var id = (new W8UOKEY() { IDN = forn.IDN, KUO = uo }).GetId(uow.Encryptor);
                                        var externalId = $"{forn.IDN}{uo}";
                                        Assert.Contains(id, trigInfo.OperationalUnits.Select(item => item.Id).ToList());
                                        Assert.Contains(id, trigInfo.OperationalUnits.Select(item => item.Id).ToList());
                                    }
                                }
                            }
                        }

                        if (isConfigEnabled && toSync && isUpdateTriggerEnabled)
                        {
                            if (opExData1.Exists(e => e.IDN == forn.IDN && e.KFO == forn.KFO))
                            {
                                var fornex = opExData1.Single(e => e.IDN == forn.IDN && e.KFO == forn.KFO);
                                var vcheck = fornex.VCHECK.DeserializeJson<InternalOperatorForTammSynchronizationV1>(uow.Context);
                                var uoChanged = false;
                                var uoApplicable = GetFFOForIdx(idx) == ProviderKind.Operator.GetDbValue();
                                if (uoApplicable)
                                {
                                    var testUos = upData1.ElementAt(idx - opToRemove);
                                    if ((vcheck.OperationalUnits.IsNullOrEmpty() && !testUos.IsNullOrEmpty()) ||
                                    (!vcheck.OperationalUnits.IsNullOrEmpty() && testUos.IsNullOrEmpty()) ||
                                    (vcheck.OperationalUnits.Count != testUos.Count))
                                    {
                                        uoChanged = true;
                                    }
                                    else
                                    {
                                        foreach (var uo in vcheck.OperationalUnits)
                                        {
                                            if (testUos.IsNullOrEmpty() || !testUos.Exists(e => $"{e.IDN}{e.KUO}" == uo.ExternalId))
                                            {
                                                uoChanged = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                                if ((vcheck.Description.IsNullOrEmpty() && !forn.RAG.IsNullOrEmpty()) ||     
                                    (!vcheck.Description.IsNullOrEmpty() && forn.RAG.IsNullOrEmpty()) || 
                                    vcheck.Description != forn.RAG || 
                                    (uoApplicable && uoChanged))
                                {
                                    var trig = triggers.Single(e => e.FST == MdmEventTriggerStatus.New && e.IDN == forn.IDN && e.KSRC == forn.KFO && e.TYPT == MdmEventTriggerType.WorkforceOperatorChange && e.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate);

                                    var trigInfo = trig.DAT.DeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(uow.Context);

                                    Assert.Equal(forn.RAG, trigInfo.Description);
                                    if (uoApplicable) {
                                        var testUos = upData1.ElementAt(idx - opToRemove);
                                        var uoEmpty = trigInfo.OperationalUnits.IsNullOrEmpty() && testUos.IsNullOrEmpty();
                                        Assert.True(uoEmpty || trigInfo.OperationalUnits.Count() == testUos.Count());
                                        if (!uoEmpty)
                                        {
                                            var kuos = trigInfo.OperationalUnits.Select(e => W8UOKEY.FromId<W8UOKEY>(e.Id, uow.Encryptor).KUO);
                                            foreach (var uo in testUos)
                                            {
                                                Assert.Contains(uo.KUO, kuos);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    foreach (var fornEx in opExData1)
                    {
                        var idx = int.Parse(fornEx.KFO);
                        var toSync = IsFFOToSyncronize(GetFFOForIdx(idx));
                        if (isConfigEnabled && toSync && isDeleteTriggerEnabled)
                        {
                            if (!opData1.Exists(e => e.IDN == fornEx.IDN && e.KFO == fornEx.KFO))
                            {
                                var trig = triggers.Single(e => e.FST == MdmEventTriggerStatus.New && e.IDN == fornEx.IDN && e.KSRC == fornEx.KFO && e.TYPT == MdmEventTriggerType.WorkforceOperatorChange && e.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete);
                            }
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public async Task TriggerOperatorsNotChangedTestAsync()
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG", "FORN", "M_FORNEX", "W8UP");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                    var enabledTriggers1 = new List<string>() {
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                       MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                    };
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, true);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var uoData1 = CreateUOData(idn1, 4, "DescrUO-", uow);

                    var opRows1 = 15;
                    var opExRows1 = 15;
                    var opToRemove = 0;
                    var opData1 = CreateOPData(idn1, opRows1, "Descr-", uow, startFromIdx: opToRemove);
                    var upData1 = CreateUPData(uoData1, opData1, opToRemove, uow);
                    var opExData1 = CreateOPExData(idn1, opExRows1, "Descr-", uow, upData1, upData1);

                    await uow.WorkforceOperatorV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, CancellationToken.None).ConfigureAwait(false);

                    await uow.WorkforceOperatorV1Service.CheckDataChangeForTriggerCreationAsync(10, 2, enabledTriggersForCompanies, 24, CancellationToken.None).ConfigureAwait(false);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_TRIG>();
                    var triggers = qb.Search<M_TRIG>();

                    Assert.Empty(triggers);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public async Task TriggerOperationalUnitNotChangedTestAsync()
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG", "FORN", "M_FORNEX", "W8UP");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);
                    string idn2 = "XXX2";
                    var companyId2 = new SINFOKEY { IDN = idn2 }.GetId(uow.Context.Encryptor);
                    var company2 = SampleDto.CreateSampleCompany(idn2, uow);

                    ConfigureModule(uow, idn1, true);
                    ConfigureModule(uow, idn2, false);

                    var enabledTriggers1 = new List<string>() {
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                       MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                    };
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, true);

                    var enabledTriggers2 = new List<string>() {
                         MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                       MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                    };
                    ConfigureTriggers(uow, idn2, enabledTriggers2, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, true);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var ouRows1 = 15;
                    var ouExRows1 = 15;
                    var ouToRemove = 0;
                    var ouData1 = CreateUOData(idn1, ouRows1, "Descr-", uow, startFromIdx: ouToRemove);
                    var ouExData1 = CreateUOExData(idn1, ouExRows1, "Descr-", uow, false);

                    var ouRows2 = 2;
                    var ouExRows2 = 1;
                    var ouData2 = CreateUOData(idn2, ouRows2, "Descr-", uow, startFromIdx: ouToRemove);
                    var ouExData2 = CreateUOExData(idn2, ouExRows2, "Descr-", uow);

                    await uow.WorkforceOperationalUnitV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, CancellationToken.None).ConfigureAwait(false);

                    await uow.WorkforceOperationalUnitV1Service.CheckDataChangeForTriggerCreationAsync(10, 2, enabledTriggersForCompanies, 24, CancellationToken.None).ConfigureAwait(false);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_TRIG>();
                    var triggers = qb.Search<M_TRIG>();

                    Assert.Empty(triggers);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public async Task TriggerExternalOperatorsTestAsync()
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG", "FORN", "M_FORNEX", "W8UP");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                    ConfigureModule(uow, idn1, true);

                    var enabledTriggers1 = new List<string>() {
                         MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                       MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                        MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                    };
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, true);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var opRows1 = 15;
                    var opExRows1 = 15;
                    var opToRemove = 0;
                    var opData1 = CreateOPData(idn1, opRows1, "Descr-", uow, startFromIdx: opToRemove);
                    var uoData1 = CreateUOData(idn1, 4, "DescrUO-", uow, opData: opData1);
                    var upData1 = CreateUPData(uoData1, opData1, opToRemove, uow);
                    var opExData1 = CreateOPExData(idn1, opExRows1, "Descr-", uow, upData1);

                    await uow.WorkforceOperatorV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, CancellationToken.None).ConfigureAwait(false);

                    await uow.WorkforceOperatorV1Service.CheckDataChangeForTriggerCreationAsync(10, 2, enabledTriggersForCompanies, 24, CancellationToken.None).ConfigureAwait(false);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_TRIG>();
                    var triggers = qb.Search<M_TRIG>();

                    var nToUpdate = 0;
                    foreach (var forn in opData1)
                    {
                        var trig = triggers.FirstOrDefault(e => e.FST == MdmEventTriggerStatus.New && e.IDN == forn.IDN && e.KSRC == forn.KFO && e.TYPT == MdmEventTriggerType.WorkforceOperatorChange && e.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate);

                        if (trig == null)
                            continue;

                        var idx = int.Parse(forn.KFO);

                        var trigInfo = trig.DAT.DeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(uow.Context);

                        var vcheck = opExData1.First(e => e.IDN == forn.IDN && e.KFO == forn.KFO).VCHECK.DeserializeJson<InternalOperatorForTammSynchronizationV1>(uow.Context);
                        var nExOU = vcheck.OperationalUnits?.Count ?? 0;

                        var trigUOs = trigInfo.OperationalUnits ?? new List<WorkForceOperationalUnitMainInfoV1>();
                        if (GetFFOForIdx(idx) == ProviderKind.ExternalServiceProvider.GetDbValue())
                        {
                            Assert.True(trigUOs.IsNullOrEmpty() || trigUOs.Count == 1);
                            if ((trigUOs?.Count ?? 0) == 1)
                                Assert.Equal(uoData1.ElementAt(idx).KFO, FORNKEY.FromId<FORNKEY>(trigUOs.First().Id, uow.Encryptor).KFO);

                            if (nExOU != 1 || nExOU != trigUOs.Count)
                                nToUpdate++;
                            else if (nExOU == 1 && vcheck.OperationalUnits.First().Id != (new W8UOKEY() { IDN = idn1, KUO = uoData1.ElementAt(idx).KUO }).GetId(uow.Encryptor))
                                nToUpdate++;
                        }
                        else if (IsFFOToSyncronize(GetFFOForIdx(int.Parse(forn.KFO))))
                        {
                            Assert.Equal(upData1.ElementAt(idx)?.Count ?? 0, trigUOs.Count);
                            foreach (var upData in upData1.ElementAt(idx))
                            {
                                Assert.Contains((new W8UOKEY() { IDN = upData.IDN, KUO = upData.KUO }).GetId(uow.Encryptor), trigUOs.Select(item => item.Id).ToList());
                            }

                            var differentOUs = (trigUOs?.Count ?? 0) != nExOU;
                            if (!differentOUs)
                            {
                                foreach (var ou in trigUOs)
                                {
                                    if (!vcheck.OperationalUnits.Exists(item => item.Id == ou.Id && item.ExternalId == ou.ExternalId))
                                    {
                                        differentOUs = true;
                                        break;
                                    }
                                }
                            }
                            if (vcheck.Description != forn.RAG || differentOUs)
                                nToUpdate++;
                        }
                    }
                    Assert.Equal(nToUpdate, triggers.Count);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TriggerOperatorsEmailChangedTestAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG", "FORN", "M_FORNEX", "W8UP");
                    string idn1 = "XXX1";
                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                    var email1Old = "abc1@test.it";
                    var email1New = "terranova1@ut.eu";

                    var email2Old = "abc2@test.it";
                    var email2New = email2Old;

                    ConfigureModule(uow, idn1, true);

                    var enabledTriggers1 = new List<string>()
                    {
                       MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate
                    };
                    ConfigureTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, true);

                    var enabledTriggersForCompanies = GetEnabledTriggersForCompanies(uow);

                    var opData1 = CreateOPData(idn1, 1, "Descr-", uow, startFromIdx: 0, email: email1New);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    var w8uo = new W8UO()
                    {
                        IDN = idn1,
                        KUO = "UO1",
                        KFO = null,
                        RAG = "DescrUO-1"
                    };
                    qb.Append($@"insert into W8UO (IDN, KUO, KFO, RAG, FST) VALUES (@IDN, @KUO, @KFO, @RAG, @FST)");
                    qb.AddParam("IDN", w8uo.IDN);
                    qb.AddParam("KUO", w8uo.KUO);
                    qb.AddParam("KFO", w8uo.KFO);
                    qb.AddParam("RAG", w8uo.RAG);
                    qb.AddParam("FST", "A");
                    var affectedItems = qb.Execute();
                    Assert.Equal(1, affectedItems);

                    var wup = new W8UP()
                    {
                        IDN = opData1[0].IDN,
                        KOP = opData1[0].KFO,
                        KUO = w8uo.KUO
                    };
                    qb.Append($@"insert into W8UP (IDN, KUO, KOP) VALUES (@IDN, @KUO, @KOP)");
                    qb.AddParam("IDN", wup.IDN);
                    qb.AddParam("KUO", wup.KUO);
                    qb.AddParam("KOP", wup.KOP);
                    affectedItems = qb.Execute();
                    Assert.Equal(1, affectedItems);

                    var forn = new FORN()
                    {
                        IDN = idn1,
                        KFO = "1",
                        RAG = "Descr-1",
                        EMC = email2New
                    };
                    qb.Append($@"insert into FORN (IDN, KFO, RAG, EMC, FFO) VALUES (@IDN, @KFO, @RAG, @EMC, @FFO)");
                    qb.AddParam("IDN", forn.IDN);
                    qb.AddParam("KFO", forn.KFO);
                    qb.AddParam("RAG", forn.RAG);
                    qb.AddParam("EMC", forn.EMC);
                    var ffo = ProviderKind.Operator.GetDbValue();
                    qb.AddParam("FFO", ffo);
                    affectedItems = qb.Execute();
                    Assert.Equal(1, affectedItems);

                    var uos = new List<List<W8UP>>()
                    {
                        new List<W8UP>() { wup },
                        new List<W8UP>() { new W8UP() }
                    };

                    var opExData = CreateOPExData(idn1, 2, "Descr-", uow, clearSomeVcheck: false, emails: new List<string>() { email1Old, email2Old }, changeDescription: false, setVaryingUOs: false, upData: uos);

                    await uow.WorkforceOperatorV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 2, enabledTriggersForCompanies, cancellationToken).ConfigureAwait(false);

                    await uow.WorkforceOperatorV1Service.CheckDataChangeForTriggerCreationAsync(10, 2, enabledTriggersForCompanies, 24, cancellationToken).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_TRIG>();
                    var triggers = qb.Search<M_TRIG>();

                    Assert.Single(triggers);
                    var trig = triggers.First();
                    Assert.True(trig.FST == MdmEventTriggerStatus.New && trig.IDN == idn1 && trig.KSRC == "0" && trig.TYPT == MdmEventTriggerType.WorkforceOperatorChange && trig.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate);

                    var trigInfo = trig.DAT.DeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(uow.Context);
                    Assert.Single(trigInfo.OperationalUnits);
                    Assert.Single(trigInfo.OldOperationalUnits);
                    Assert.Equal(trigInfo.OldOperationalUnits[0].Id, trigInfo.OperationalUnits[0].Id);
                    Assert.Equal(trigInfo.OldOperationalUnits[0].ExternalId, trigInfo.OperationalUnits[0].ExternalId);
                    Assert.Equal(email1Old, trigInfo.OldEmail);
                    Assert.Equal(email1New, trigInfo.Email);

                    inTransaction.Cancel = true;
                });
            }
        }

        private List<List<W8UP>> CreateUPData(List<W8UO> uoData, List<FORN> opData, int opToRemove, IWorkForceSynchronizationV1UnitOfWork uow)
        {
            Assert.True(uoData.Count >= 4);
            var result = new List<List<W8UP>>();
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            var idx = opToRemove;
            foreach (var op in opData)
            {
                var wupList = new List<W8UP>();
                if (GetFFOForIdx(idx) != ProviderKind.Operator.GetDbValue())
                {
                    result.Add(wupList);
                    continue;
                }

                for (var nUo = 0; nUo < idx % 4; nUo++)
                {
                    var wup = new W8UP()
                    {
                        IDN = op.IDN,
                        KOP = op.KFO,
                        KUO = uoData.ElementAt(nUo % uoData.Count).KUO
                    }; 
                    qb.Append($@"insert into W8UP (IDN, KUO, KOP) VALUES (@IDN, @KUO, @KOP)");
                    qb.AddParam("IDN", wup.IDN);
                    qb.AddParam("KUO", wup.KUO);
                    qb.AddParam("KOP", wup.KOP);
                    var affectedItems = qb.Execute();
                    Assert.Equal(1, affectedItems);

                    wupList.Add(wup);                   
                }
                result.Add(wupList);
                idx++;
            }

            return result;
        }

        private List<List<W8UP>> CreateUPData(List<FORN> opData, List<string> kuos, IWorkForceSynchronizationV1UnitOfWork uow, bool checkFFO = true)
        {
            var result = new List<List<W8UP>>();
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            var idx = 0;
            foreach (var op in opData)
            {
                var wupList = new List<W8UP>();
                if (checkFFO && GetFFOForIdx(idx) != ProviderKind.Operator.GetDbValue())
                {
                    result.Add(wupList);
                    continue;
                }

                var wup = new W8UP()
                {
                    IDN = op.IDN,
                    KOP = op.KFO,
                    KUO = kuos.ElementAt(idx % kuos.Count())
                };
                qb.Append($@"insert into W8UP (IDN, KUO, KOP) VALUES (@IDN, @KUO, @KOP)");
                qb.AddParam("IDN", wup.IDN);
                qb.AddParam("KUO", wup.KUO);
                qb.AddParam("KOP", wup.KOP);
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);

                wupList.Add(wup);

                result.Add(wupList);
                idx++;
            }

            return result;
        }

        private List<W8UO> CreateUOData(string idn, int nItems, string prefixDescr, IMdmUnitOfWork uow, int startFromIdx = 0, List<FORN> opData = null, bool onlyInternal = false)
        {
            var result = new List<W8UO>();

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            for (int idx = startFromIdx; idx < nItems; idx++)
            {
                var w8uo = new W8UO()
                {
                    IDN = idn,
                    KUO = idx.ToString(),
                    KFO = onlyInternal ? null : (!opData.IsNullOrEmpty() ? opData.ElementAt(idx % opData.Count).KFO : (idx % 2 == 0 ? "XYZ" : null)),
                    RAG = $"{prefixDescr}{idx}"
                };
                qb.Append($@"insert into W8UO (IDN, KUO, KFO, RAG, FST) VALUES (@IDN, @KUO, @KFO, @RAG, @FST)");
                qb.AddParam("IDN", w8uo.IDN);
                qb.AddParam("KUO", w8uo.KUO);
                qb.AddParam("KFO", w8uo.KFO);
                qb.AddParam("RAG", w8uo.RAG);
                qb.AddParam("FST", "A");
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);
                result.Add(w8uo);
            }

            return result;
        }

        private List<M_W8UOEX> CreateUOExData(string idn, int nItems, string prefixDescr, IMdmUnitOfWork uow, bool variableData = true)
        {
            var result = new List<M_W8UOEX>();

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            for (int idx = 0; idx < nItems; idx++)
            {
                WorkForceOperationalUnitKind kind;
                if (variableData)
                {
                    kind = idx % 3 == 0 ? WorkForceOperationalUnitKind.Internal : WorkForceOperationalUnitKind.External;
                }
                else
                {
                    kind = idx % 2 == 0 ? WorkForceOperationalUnitKind.Internal : WorkForceOperationalUnitKind.External;
                }
                var actualFields = new InternalOperationalUnitForTammSynchronizationV1()
                {
                    Description = variableData && idx % 3 == 0 ? $"{prefixDescr}{idx}-OLD" : $"{prefixDescr}{idx}",
                    Kind = kind
                };

                var w8uoex = new M_W8UOEX()
                {
                    IDN = idn,
                    KUO = idx.ToString(),
                    VCHECK = variableData && idx % 2 == 0 ? "{}" : actualFields.SerializeAsJson(uow.Context),
                    UPD = long.Parse(DateTime.Now.AddDays(-7).ToString("yyyyMMddHHmmss"))
                };
                qb.Append($@"insert into M_W8UOEX (IDN, KUO, VCHECK, UPD) VALUES (@IDN, @KUO, @VCHECK, @UPD)");
                qb.AddParam("IDN", w8uoex.IDN);
                qb.AddParam("KUO", w8uoex.KUO);
                qb.AddParam("VCHECK", w8uoex.VCHECK);
                qb.AddParam("UPD", w8uoex.UPD);
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);
                result.Add(w8uoex);
            }

            return result;
        }

        private List<FORN> CreateOPData(string idn, int nItems, string prefixDescr, IMdmUnitOfWork uow, int startFromIdx = 0, bool onlyOperatorType = false, string email = null)
        {
            var result = new List<FORN>();

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            for (int idx = startFromIdx; idx < nItems; idx++)
            {
                var forn = new FORN()
                {
                    IDN = idn,
                    KFO = idx.ToString(),
                    RAG = $"{prefixDescr}{idx}",
                    EMC = email
                };
                qb.Append($@"insert into FORN (IDN, KFO, RAG, EMC, FFO) VALUES (@IDN, @KFO, @RAG, @EMC, @FFO)");
                qb.AddParam("IDN", forn.IDN);
                qb.AddParam("KFO", forn.KFO);
                qb.AddParam("RAG", forn.RAG);
                qb.AddParam("EMC", forn.EMC);
                var ffo = onlyOperatorType ? ProviderKind.Operator.GetDbValue() : GetFFOForIdx(idx);
                qb.AddParam("FFO", ffo);
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);
                result.Add(forn);
            }

            return result;
        }

        private List<M_FORNEX> CreateOPExData(string idn, int nItems, string prefixDescr, IMdmUnitOfWork uow, List<List<W8UP>> wupListToModify = null, List<List<W8UP>> upData = null, bool clearSomeVcheck = true, List<string> emails = null, bool changeDescription = true, bool setVaryingUOs = true)
        {
            var result = new List<M_FORNEX>();

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            for (int idx = 0; idx < nItems; idx++)
            {
                if (!IsFFOToSyncronize(GetFFOForIdx(idx)))
                    continue;

                var actualFields = new InternalOperatorForTammSynchronizationV1();
                actualFields.Description = upData.IsNullOrEmpty() && idx % 3 == 0 && changeDescription ? $"{prefixDescr}{idx}-OLD" : $"{prefixDescr}{idx}";
                actualFields.Email = emails.IsNullOrEmpty() ? null : emails[idx % emails.Count];

                if (wupListToModify == null || !upData.IsNullOrEmpty())
                {
                    if (!upData.IsNullOrEmpty())
                    {
                        var uos = upData?.ElementAt(idx);
                        actualFields.OperationalUnits = uos.Where(e => e.IDN == idn && e.KOP == idx.ToString()).Select(e => 
                        new WorkForceOperationalUnitMainInfoV1() { 
                            Id = (new W8UOKEY() { IDN = e.IDN, KUO = e.KUO }).GetId(uow.Encryptor),
                            ExternalId = $"{e.IDN}{e.KUO}"
                        }).ToList();
                    }
                    else if (setVaryingUOs)
                    {
                        actualFields.OperationalUnits = idx % 3 == 0 ? 
                            new List<WorkForceOperationalUnitMainInfoV1>() {
                                new WorkForceOperationalUnitMainInfoV1() { Id = "UO1", ExternalId = "UO1" }
                                } : 
                            new List<WorkForceOperationalUnitMainInfoV1>() {
                                new WorkForceOperationalUnitMainInfoV1() { Id = "UO1", ExternalId = "UO1" },
                                new WorkForceOperationalUnitMainInfoV1() { Id = "UO2", ExternalId = "UO2" }
                            };
                    }
                }
                else
                {
                    actualFields.OperationalUnits = wupListToModify.ElementAt(idx).Select(item =>
                    new WorkForceOperationalUnitMainInfoV1()
                    {
                        Id = (new W8UOKEY() { IDN = item.IDN, KUO = item.KUO }).GetId(uow.Encryptor),
                        ExternalId = $"{item.IDN}{item.KUO}"
                    }).ToList();
                    switch (idx)
                    {
                        case 1:
                            actualFields.OperationalUnits.Add(new WorkForceOperationalUnitMainInfoV1() { 
                                Id = "UO-To-Remove", ExternalId = "UO-To-Remove" 
                            });
                            break;
                        case 3:
                            actualFields.OperationalUnits.Clear();
                            break;
                        default:
                            break;
                    }
                }

                var fornex = new M_FORNEX()
                {
                    IDN = idn,
                    KFO = idx.ToString(),
                    VCHECK = upData == null && idx % 2 == 0 && clearSomeVcheck ? "{}" : actualFields.SerializeAsJson(uow.Context),
                    UPD = long.Parse(DateTime.Now.AddDays(-7).ToString("yyyyMMddHHmmss"))
                };
                qb.Append($@"insert into M_FORNEX (IDN, KFO, VCHECK, UPD) VALUES (@IDN, @KFO, @VCHECK, @UPD)");
                qb.AddParam("IDN", fornex.IDN);
                qb.AddParam("KFO", fornex.KFO);
                qb.AddParam("VCHECK", fornex.VCHECK);
                qb.AddParam("UPD", fornex.UPD);
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);
                result.Add(fornex);
            }

            return result;
        }

        private void ConfigureTriggers(IMdmUnitOfWork uow, string idn, List<string> enabledTriggers, string param,bool isConfigEnabled)
        {
            var setting = new OperatorMasterfilesManagementSettingsV1()
            {
                IsEnabled = isConfigEnabled,
                EnabledTriggers = enabledTriggers
            };

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append($"insert into M_SCFG (IDN, PARAM, VALPARAM) values (@IDN, @PARAM, @VALPARAM)");
            qb.AddParam("IDN", idn);
            qb.AddParam("PARAM", param);
            qb.AddParam("VALPARAM", setting.SerializeAsJson(uow.Context));
            int affectedRows = qb.Execute();
            Assert.Equal(1, affectedRows);
        }

        private static void ConfigureModule(IMdmUnitOfWork uow, string idn, bool enabled)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append($"insert into CFGNEG (IDN, PARAM, VALPARAM) values (@IDN, @PARAM, @VALPARAM)");
            qb.AddParam("IDN", idn);
            qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);
            qb.AddParam("VALPARAM", enabled ? "X" : string.Empty);
            int affectedRows = qb.Execute();
            Assert.Equal(1, affectedRows);
        }

        private Dictionary<string, List<string>> GetEnabledTriggersForCompanies(IMdmUnitOfWork uow)
        {
            var companies = uow.Framework.SearchCompanies(false, null, null);
            return uow.Masterfiles.GetEnabledWorkforceTriggersForCompanies(uow.Context, companies, (companyId, searchParams) => uow.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));
        }

        private string GetFFOForIdx(int idx)
        {
            return (idx % 5) switch
            {
                0 => ProviderKind.Operator.GetDbValue(),
                1 => ProviderKind.Operator.GetDbValue(),
                2 => ProviderKind.Operator.GetDbValue(),
                3 => ProviderKind.ExternalServiceProvider.GetDbValue(),
                _ => ProviderKind.Carrier.GetDbValue()
            };
        }

        private bool IsFFOToSyncronize(string ffo)
        {
            return ffo == ProviderKind.Operator.GetDbValue() || ffo == ProviderKind.ExternalServiceProvider.GetDbValue();
        }

        private int CountRowsWithFFOToSync(int opRows1)
        {
            int nOpToSync1 = 0;
            for (int idx = 0; idx < opRows1; idx++)
                if (IsFFOToSyncronize(GetFFOForIdx(idx)))
                    nOpToSync1++;
            return nOpToSync1;
        }
    }
}
