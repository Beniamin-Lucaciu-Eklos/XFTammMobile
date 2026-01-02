using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.JMS.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public partial class WorkOrderServiceTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GetRemoteWorkOrderResultDataSet()
        {
            yield return new object[] { true, false, false, CancellationToken.None };
            yield return new object[] { false, false, false, CancellationToken.None };
            yield return new object[] { true, true, false, CancellationToken.None };
            yield return new object[] { false, true, false, CancellationToken.None };

            yield return new object[] { true, false, true, CancellationToken.None };
        }

        public static IEnumerable<object[]> GetRemoteWorkOrderWithDirectionalityChangeCaseResultDataSet()
        {
            yield return new object[] { true, true, false, CancellationToken.None };
            yield return new object[] { true, false, false, CancellationToken.None };
            yield return new object[] { false, true, false, CancellationToken.None };
            yield return new object[] { false, false, false, CancellationToken.None };

            yield return new object[] { true, true, true, CancellationToken.None };
            yield return new object[] { true, false, true, CancellationToken.None };
            yield return new object[] { false, true, true, CancellationToken.None };
            yield return new object[] { false, false, true, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteSupplyDisconnectionEnelTBWorkOrderAsync(bool cmoResult, bool simulateAnomalousStatus, bool simulateDuplicateCommand, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5A7414012801", uow.Context.Data.Settings.Dto)
                                    .SupplyDisconnectionForSecondGenerationDeviceOfElectricService();

                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, sampleRequest.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, null, null, false, simulateAnomalousStatus, simulateDuplicateCommand);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteTariffReprogrammingEnelTBWorkOrderAsync(bool cmoResult, bool simulateAnomalousStatus, bool simulateDuplicateCommand, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5A7414012801", uow.Context.Data.Settings.Dto)
                                    .DeviceReprogrammingWithTariffReprogrammingCommandForSecondGenerationDeviceOfElectricService();

                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, sampleRequest.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, null, null, false, simulateAnomalousStatus, simulateDuplicateCommand);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceWeekTariffEnelTBWorkOrderAsync(bool cmoResult, bool simulateAnomalousStatus, bool simulateDuplicateCommand, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string tariffCodeForRequest1 = "TAR1";

                    var confForRequest1 = new List<TariffConfigurationV1>();
                    confForRequest1.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
                    confForRequest1.Add(new TariffConfigurationV1 { Code = "2", EndTime = new TimeSpan(23, 59, 59) });

                    var tariffConfigurationsForRequest1 = new List<DayTariffConfigurationV1>();
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = confForRequest1 });
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = confForRequest1 });
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = confForRequest1 });
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = confForRequest1 });
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = confForRequest1 });
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = confForRequest1 });
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Sunday, Configurations = confForRequest1 });
                    tariffConfigurationsForRequest1.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Holiday, Configurations = confForRequest1 });

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest1 = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5A7414012801", uow.Context.Data.Settings.Dto)
                                    .DeviceReprogrammingWithTariffReprogrammingCommandForSecondGenerationDeviceOfElectricService(tariffCodeForRequest1, tariffConfigurationsForRequest1);

                    sampleRequest1.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest1.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest1.Value.ExternalCompanyCode = setupIdnex;

                    DateTime executionDate = DateTime.Now.AddDays(-2);

                    var setupWo = await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, sampleRequest1.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, null, executionDate, false, simulateAnomalousStatus, simulateDuplicateCommand);

                    var storedTariffConfiguration = uow.SupplyPointInformations.Load(sampleRequest1.Value.Service.Value, sampleRequest1.Value.SupplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);
                    IWeekTariffConfigurationV1 storedWeekConfiguration = storedTariffConfiguration;

                    if (cmoResult)
                        AssertTrue(storedWeekConfiguration.IsEquivalent(new WeekTariffConfigurationV1 { TariffCode = tariffCodeForRequest1, TariffConfigurations = tariffConfigurationsForRequest1 }));
                    else
                        AssertTrue(storedTariffConfiguration == null);

                    var ededItems = GetEdedItems(uow);
                    if (cmoResult)
                        AssertTrue(ededItems.Count() == 1);
                    else
                        AssertTrue(ededItems.Count() == 0);

                    var sampleRequest2 = WorkOrders.Request(MdmServiceKind.Electric, sampleRequest1.Value.SupplyPointCode, sampleRequest1.Value.DeviceSerialNumber, uow.Context.Data.Settings.Dto)
                                    .SupplyDisconnectionForSecondGenerationDeviceOfElectricService();

                    var content = sampleRequest2.Value.Content.Raw.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentV1>(uow.Context);
                    content.TariffCode = null;
                    content.TariffConfigurations = null;

                    sampleRequest2.Value.Content.Raw = content.SerializeAsJson(uow.Context);

                    sampleRequest2.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest2.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest2.Value.ExternalCompanyCode = setupIdnex;

                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    executionDate = executionDate.AddDays(1).AddHours(1);

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, sampleRequest2.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, setupWo, executionDate);

                    storedTariffConfiguration = uow.SupplyPointInformations.Load(sampleRequest2.Value.Service.Value, sampleRequest2.Value.SupplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);
                    storedWeekConfiguration = storedTariffConfiguration;

                    if (cmoResult)
                        AssertTrue(storedWeekConfiguration.IsEquivalent(new WeekTariffConfigurationV1 { TariffCode = tariffCodeForRequest1, TariffConfigurations = tariffConfigurationsForRequest1 }));
                    else
                        AssertTrue(storedTariffConfiguration == null);

                    ededItems = GetEdedItems(uow);
                    if (cmoResult)
                        AssertTrue(ededItems.Count() == 2);
                    else
                        AssertTrue(ededItems.Count() == 0);

                    sampleRequest2 = WorkOrders.Request(MdmServiceKind.Electric, sampleRequest1.Value.SupplyPointCode, sampleRequest1.Value.DeviceSerialNumber, uow.Context.Data.Settings.Dto)
                                    .SupplyDisconnectionForSecondGenerationDeviceOfElectricService();

                    content = sampleRequest2.Value.Content.Raw.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentV1>(uow.Context);
                    content.TariffCode = "DEFAULTTARIF";
                    content.TariffConfigurations = null;

                    sampleRequest2.Value.Content.Raw = content.SerializeAsJson(uow.Context);

                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    executionDate = executionDate.AddHours(1);

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, sampleRequest2.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, setupWo, executionDate);

                    storedTariffConfiguration = uow.SupplyPointInformations.Load(sampleRequest2.Value.Service.Value, sampleRequest2.Value.SupplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);
                    storedWeekConfiguration = storedTariffConfiguration;

                    if (cmoResult)
                        AssertTrue(storedWeekConfiguration.IsEquivalent(new WeekTariffConfigurationV1 { TariffCode = content.TariffCode }));
                    else
                        AssertTrue(storedTariffConfiguration == null);

                    ededItems = GetEdedItems(uow);
                    if (cmoResult)
                        AssertTrue(ededItems.Count() == 3);
                    else
                        AssertTrue(ededItems.Count() == 0);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderWithDirectionalityChangeCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteSupplyActivationEnelTBWorkOrderAsync(bool cmoResult, bool isDirectionalityChanged, bool simulateAnomalousStatus, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .SupplyActivationForSecondGenerationDeviceOfElectricService();

                    var request = sampleRequest.Value;
                    var parameters = request.Content.Raw.DeserializeJson<InternalWorkOrderElectricContentExtendedV1>(uow.Context);

                    parameters.CurrentBidirectionalSupply = false;
                    parameters.BidirectionalSupply = isDirectionalityChanged;

                    request.DueDate = DateTime.Today.AddDays(3);
                    request.ErpCode = MdmErpCode.TerranovaWorkForce;
                    request.ExternalCompanyCode = setupIdnex;

                    request.Content.Raw = parameters.SerializeAsJson(uow.Context);

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, request, cmoResult, setupIdn, setupIdnex, cancellationToken, null, null, isDirectionalityChanged, simulateAnomalousStatus);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetRemoteWorkOrderWithMeasurementConfigChangeCaseResultDataSet()
        {
            yield return new object[] { true, true, false, false, false, false, CancellationToken.None };
            yield return new object[] { true, false, true, false, false, false, CancellationToken.None };
            yield return new object[] { true, false, false, true, false, false, CancellationToken.None };
            yield return new object[] { true, false, false, false, true, false, CancellationToken.None };
            yield return new object[] { true, false, false, false, false, true, CancellationToken.None };
            yield return new object[] { true, true, true, true, true, true, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderWithMeasurementConfigChangeCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteSupplyActivationEnelTBReprogrammingAsync(bool cmoResult, bool isDirectionalityChanged, bool isAvailablePowerChanged, bool isEngagedPowerChanged, bool isDeviceSizeClassChanged, bool isSupplyPointRoleChanged, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .SupplyActivationForSecondGenerationDeviceOfElectricService(isDirectionalityChanged, false, availablePowerChanged: isAvailablePowerChanged, engagedPowerChanged: isEngagedPowerChanged, deviceSizeClassChanged: isDeviceSizeClassChanged, supplyPointRoleChanged: isSupplyPointRoleChanged);

                    var request = sampleRequest.Value;
                    var parameters = request.Content.Raw.DeserializeJson<InternalWorkOrderElectricContentExtendedV1>(uow.Context);

                    parameters.CurrentBidirectionalSupply = false;
                    parameters.BidirectionalSupply = isDirectionalityChanged;

                    request.DueDate = DateTime.Today.AddDays(3);
                    request.ErpCode = MdmErpCode.TerranovaWorkForce;
                    request.ExternalCompanyCode = setupIdnex;

                    request.Content.Raw = parameters.SerializeAsJson(uow.Context);

                    var changeMeasurementConfiguration = isDirectionalityChanged || isAvailablePowerChanged || isEngagedPowerChanged || isDeviceSizeClassChanged || isSupplyPointRoleChanged;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, request, cmoResult, setupIdn, setupIdnex, cancellationToken, null, null, changeMeasurementConfiguration, false);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderWithDirectionalityChangeCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteDeviceReprogrammingEnelTBWorkOrderAsync(bool cmoResult, bool isDirectionalityChanged, bool simulateAnomalousStatus, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var builder = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto);

                    builder.DeviceReprogrammingWithDeviceReprogrammingCommandForSecondGenerationDeviceOfElectricService(isDirectionalityChanged, false);

                    builder.Value.DueDate = DateTime.Today.AddDays(3);
                    builder.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    builder.Value.ExternalCompanyCode = setupIdnex;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, builder.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, null, null, isDirectionalityChanged, simulateAnomalousStatus);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderWithMeasurementConfigChangeCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteDeviceReprogrammingEnelTBReprogrammingAsync(bool cmoResult, bool isDirectionalityChanged, bool isAvailablePowerChanged, bool isEngagedPowerChanged, bool isDeviceSizeClassChanged, bool isSupplyPointRoleChanged, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var builder = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto);

                    builder.DeviceReprogrammingWithDeviceReprogrammingCommandForSecondGenerationDeviceOfElectricService(isDirectionalityChanged, false, availablePowerChanged: isAvailablePowerChanged, engagedPowerChanged: isEngagedPowerChanged, deviceSizeClassChanged: isDeviceSizeClassChanged, supplyPointRoleChanged: isSupplyPointRoleChanged);

                    builder.Value.DueDate = DateTime.Today.AddDays(3);
                    builder.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    builder.Value.ExternalCompanyCode = setupIdnex;

                    var changeMeasurementConfiguration = isDirectionalityChanged || isAvailablePowerChanged || isEngagedPowerChanged || isDeviceSizeClassChanged || isSupplyPointRoleChanged;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, builder.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, null, null, changeMeasurementConfiguration, false);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetRemoteWorkOrderWithMeasurementConfigChangeSetupCaseResultDataSet()
        {
            yield return new object[] { 1, CancellationToken.None };
            yield return new object[] { 2, CancellationToken.None };
            yield return new object[] { 3, CancellationToken.None };
            yield return new object[] { 4, CancellationToken.None };
            yield return new object[] { 5, CancellationToken.None };
            yield return new object[] { 6, CancellationToken.None };
            yield return new object[] { 7, CancellationToken.None };
            yield return new object[] { 8, CancellationToken.None };
            yield return new object[] { 9, CancellationToken.None };
            yield return new object[] { 10, CancellationToken.None };
            yield return new object[] { 11, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetRemoteWorkOrderWithMeasurementConfigChangeSetupCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteDeviceReprogrammingEnelTBReprogrammingWithSetupAsync(uint measConfig, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED", "M_SCFG");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var defaultMeasures = new List<MdmReadingMeasureType>()
                    {
                        MdmReadingMeasureType.Tot_EnActive_Wit,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                        MdmReadingMeasureType.Tot_EnActive_Exc,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                        MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                        MdmReadingMeasureType.Tot_CapReactiveEn_Exc
                    };

                    var defaultLP = new List<MdmQuarterHourLoadProfileMeasureType>() {
                         MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                         MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export,
                    };

                    MeasurementProgrammingConfigurationV1 reprogrammingConfiguration = null;

                    List<MdmReadingMeasureType> expectedDCTypes = null;
                    List<MdmQuarterHourLoadProfileMeasureType> expectedLPTypes = null;
                    switch (measConfig)
                    {
                        case 1:
                            {
                                expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.MinFlow_Corrected, MdmReadingMeasureType.MinFlow_Measured };
                                expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import };
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                    new MeasurementProgrammingElectricConfigurationV1() {
                                        BidirectionalSupply = true,
                                        SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.ThreePhase },
                                        SupplyPointCategories = new List<MdmPhysicalDeliveryPointsCategory>() { MdmPhysicalDeliveryPointsCategory.ElectricExchange },
                                        PowerCriteria = new MeasurementProgrammingPowerCriteriaV1() {
                                            PowerKind = MdmPowerKind.Engaged,
                                            ComparisonCriteria = new List<MdmPowerComparisonCriteriaV1>() {
                                                new MdmPowerComparisonCriteriaV1() {
                                                    ComparisonOperator = MdmPowerComparisonOperator.GreaterOrEqualThan,
                                                    PowerValueReference = 3100
                                                },
                                                new MdmPowerComparisonCriteriaV1() {
                                                    ComparisonOperator = MdmPowerComparisonOperator.LessOrEqualThan,
                                                    PowerValueReference = 4000
                                                },
                                            }
                                        },
                                        DailyClosureMeasurementTypes = expectedDCTypes,
                                        LoadProfileMeasurementTypes = expectedLPTypes
                                    }
                                }
                                };
                            }
                            break;
                        case 2:
                            {
                                expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc };
                                expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export };
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                    new MeasurementProgrammingElectricConfigurationV1() {
                                        BidirectionalSupply = true,
                                        SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.ThreePhase },
                                        SupplyPointCategories = new List<MdmPhysicalDeliveryPointsCategory>() { MdmPhysicalDeliveryPointsCategory.ElectricExchange },
                                        PowerCriteria = new MeasurementProgrammingPowerCriteriaV1() {
                                            PowerKind = MdmPowerKind.Engaged,
                                            ComparisonCriteria = new List<MdmPowerComparisonCriteriaV1>() {
                                                new MdmPowerComparisonCriteriaV1() {
                                                    ComparisonOperator = MdmPowerComparisonOperator.GreaterThan,
                                                    PowerValueReference = 3050
                                                }
                                            }
                                        },
                                        DailyClosureMeasurementTypes = expectedDCTypes,
                                        LoadProfileMeasurementTypes = expectedLPTypes
                                    }
                                }
                                };
                            }
                            break;
                        case 3:
                            {
                                expectedDCTypes = defaultMeasures;
                                expectedLPTypes = defaultLP;
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                    new MeasurementProgrammingElectricConfigurationV1() {
                                        BidirectionalSupply = true,
                                        SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.ThreePhase },
                                        SupplyPointCategories = new List<MdmPhysicalDeliveryPointsCategory>() { MdmPhysicalDeliveryPointsCategory.ElectricExchange },
                                        PowerCriteria = new MeasurementProgrammingPowerCriteriaV1() {
                                            PowerKind = MdmPowerKind.Engaged,
                                            ComparisonCriteria = new List<MdmPowerComparisonCriteriaV1>() {
                                                new MdmPowerComparisonCriteriaV1() {
                                                    ComparisonOperator = MdmPowerComparisonOperator.GreaterThan,
                                                    PowerValueReference = 8000
                                                }
                                            }
                                        },
                                        DailyClosureMeasurementTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc },
                                        LoadProfileMeasurementTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }
                                    }
                                }
                                };
                            }
                            break;
                        case 4:
                            {
                                expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc };
                                expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export };
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = true,
                                            SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.ThreePhase },
                                            SupplyPointCategories = new List<MdmPhysicalDeliveryPointsCategory>() { MdmPhysicalDeliveryPointsCategory.ElectricExchange },
                                            DailyClosureMeasurementTypes = expectedDCTypes,
                                            LoadProfileMeasurementTypes = expectedLPTypes
                                        }
                                    }
                                };
                            }
                            break;
                        case 5:
                            {
                                expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc };
                                expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export };
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = true,
                                            SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.ThreePhase },
                                            DailyClosureMeasurementTypes = expectedDCTypes,
                                            LoadProfileMeasurementTypes = expectedLPTypes
                                        }
                                    }
                                };
                            }
                            break;
                        case 6:
                            {
                                expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc };
                                expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export };
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = true,
                                            DailyClosureMeasurementTypes = expectedDCTypes,
                                            LoadProfileMeasurementTypes = expectedLPTypes
                                        }
                                    }
                                };
                            }
                            break;
                        case 7:
                            {
                                expectedDCTypes = defaultMeasures;
                                expectedLPTypes = defaultLP;
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = false,
                                            DailyClosureMeasurementTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc },
                                            LoadProfileMeasurementTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export }
                                        }
                                    }
                                };
                            }
                            break;
                        case 8:
                            {
                                expectedDCTypes = defaultMeasures;
                                expectedLPTypes = defaultLP;
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = true,
                                            SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.SinglePhase },
                                            DailyClosureMeasurementTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc },
                                            LoadProfileMeasurementTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export }
                                        }
                                    }
                                };
                            }
                            break;
                        case 9:
                            {
                                expectedDCTypes = defaultMeasures;
                                expectedLPTypes = defaultLP;
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = true,
                                            SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.SinglePhase },
                                            SupplyPointCategories = new List<MdmPhysicalDeliveryPointsCategory>() { MdmPhysicalDeliveryPointsCategory.ElectricOutput },
                                            DailyClosureMeasurementTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc },
                                            LoadProfileMeasurementTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export }
                                        }
                                    }
                                };
                            }
                            break;
                        case 10:
                            {
                                expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc };
                                expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export };
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                    new MeasurementProgrammingElectricConfigurationV1() {
                                        BidirectionalSupply = true,
                                        SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.ThreePhase },
                                        SupplyPointCategories = new List<MdmPhysicalDeliveryPointsCategory>() { MdmPhysicalDeliveryPointsCategory.ElectricExchange },
                                        PowerCriteria = new MeasurementProgrammingPowerCriteriaV1() {
                                            PowerKind = MdmPowerKind.Available,
                                            ComparisonCriteria = new List<MdmPowerComparisonCriteriaV1>() {
                                                new MdmPowerComparisonCriteriaV1() {
                                                    ComparisonOperator = MdmPowerComparisonOperator.GreaterThan,
                                                    PowerValueReference = 3350
                                                }
                                            }
                                        },
                                        DailyClosureMeasurementTypes = expectedDCTypes,
                                        LoadProfileMeasurementTypes = expectedLPTypes
                                    }
                                }
                                };
                            }
                            break;
                        case 11:
                            {
                                expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.PeakPower_CapReactive_Exc };
                                expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export };
                                reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                                {
                                    ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = false,
                                            DailyClosureMeasurementTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.ActiveEn_Wit, MdmReadingMeasureType.Tot_EnActive_Exc },
                                            LoadProfileMeasurementTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import }
                                        },
                                        new MeasurementProgrammingElectricConfigurationV1() {
                                            BidirectionalSupply = true,
                                            SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.ThreePhase },
                                            PowerCriteria = new MeasurementProgrammingPowerCriteriaV1() {
                                                PowerKind = MdmPowerKind.Available,
                                                ComparisonCriteria = new List<MdmPowerComparisonCriteriaV1>() {
                                                    new MdmPowerComparisonCriteriaV1() {
                                                        ComparisonOperator = MdmPowerComparisonOperator.LessThan,
                                                        PowerValueReference = 4200
                                                    }
                                                }
                                            },
                                            DailyClosureMeasurementTypes = expectedDCTypes,
                                            LoadProfileMeasurementTypes = expectedLPTypes
                                        }
                                    }
                                };
                            }
                            break;
                        default:
                            throw new Exception("Unexpected test data");
                    }

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append("insert into M_SCFG (IDN, PARAM, VALPARAM) VALUES (@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", SampleStorage.SampleORM.SampleIDN);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ParamCodeForMeasurementProgrammingConfiguration);
                    var valParam = reprogrammingConfiguration.TrySerializeAsJson(uow.Context);
                    qb.AddParam("VALPARAM", valParam);
                    var affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    var builder = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto);

                    builder.DeviceReprogrammingWithDeviceReprogrammingCommandForSecondGenerationDeviceOfElectricService(true, false, availablePowerChanged: true, engagedPowerChanged: true, deviceSizeClassChanged: true, supplyPointRoleChanged: true);

                    builder.Value.DueDate = DateTime.Today.AddDays(3);
                    builder.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    builder.Value.ExternalCompanyCode = setupIdnex;

                    var changeMeasurementConfiguration = true;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, builder.Value, true, setupIdn, setupIdnex, cancellationToken, null, null, changeMeasurementConfiguration, false);

                    qb.AppendSelectQuery<M_PROCD>();
                    var commands = qb.Search<M_PROCD>();
                    Assert.Equal(2, commands.Count);
                    var measReprog = commands.Where(x => x.DKEY == CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.MeasurementReprogramming)).Single();

                    var cmdContent = measReprog.DAT.DeserializeJson<MeasurementReprogrammingElectricCommandContentExtendedV1>(uow.Context);
                    Assert.NotNull(cmdContent.DailyClosureReprogramming.StartDate);
                    Assert.NotNull(cmdContent.LoadProfileReprogramming.StartDate);
                    Assert.Equal(expectedDCTypes.Count, cmdContent.DailyClosureReprogramming.Measures.Count);
                    foreach (var measure in expectedDCTypes)
                        Assert.Contains(measure, cmdContent.DailyClosureReprogramming.Measures);
                    Assert.Equal(expectedLPTypes.Count, cmdContent.LoadProfileReprogramming.Measures.Count);
                    foreach (var loadProfile in expectedLPTypes)
                        Assert.Contains(loadProfile, cmdContent.LoadProfileReprogramming.Measures);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task WorkOrderService_TerranovaDeviceReprogrammingEnelTBForceMeasurementProgrammingAsync(bool forceMeasurementProgramming)
        {
            CancellationToken cancellationToken = CancellationToken.None;

            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var builder = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto);

                    builder.DeviceReprogrammingWithDeviceReprogrammingCommandForSecondGenerationDeviceOfElectricService(false, false, availablePowerChanged: false, engagedPowerChanged: false, deviceSizeClassChanged: false, supplyPointRoleChanged: false, executionStrategyCode: forceMeasurementProgramming ? MdmWorkOrderExecutionStrategyCode.SecondGenerationMeasurementReprogrammingForFirstGenerationElectricDevice : MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice);

                    builder.Value.DueDate = DateTime.Today.AddDays(3);
                    builder.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    builder.Value.ExternalCompanyCode = setupIdnex;

                    var expectingMeasurementProgramming = forceMeasurementProgramming;
                    var cmoResult = true;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, builder.Value, cmoResult, setupIdn, setupIdnex, cancellationToken, null, null, expectingMeasurementProgramming, false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact(Skip = "For Debug purposes")]
        public async Task EnelTBReprogrammingTestAsync()
        {
            CancellationToken cancellationToken = CancellationToken.None;

            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED", "M_SCFG");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var defaultMeasures = new List<MdmReadingMeasureType>()
                    {
                        MdmReadingMeasureType.Tot_EnActive_Wit,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                        MdmReadingMeasureType.Tot_EnActive_Exc,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                        MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                        MdmReadingMeasureType.Tot_CapReactiveEn_Exc
                    };

                    var defaultLP = new List<MdmQuarterHourLoadProfileMeasureType>() {
                         MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export,
                    };

                    MeasurementProgrammingConfigurationV1 reprogrammingConfiguration = null;

                    List<MdmReadingMeasureType> expectedDCTypes = null;
                    List<MdmQuarterHourLoadProfileMeasureType> expectedLPTypes = null;

                    expectedDCTypes = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingMeasureType.Tot_IndReactiveEn_Wit };
                    expectedLPTypes = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import };
                    reprogrammingConfiguration = new MeasurementProgrammingConfigurationV1()
                    {
                        ElectricConfigurations = new List<MeasurementProgrammingElectricConfigurationV1>() {
                        new MeasurementProgrammingElectricConfigurationV1() {
                            BidirectionalSupply = false,
                            SizeClass = new List<MdmExternalSizeClassKind>() { MdmExternalSizeClassKind.SinglePhase },
                            SupplyPointCategories = new List<MdmPhysicalDeliveryPointsCategory>() { MdmPhysicalDeliveryPointsCategory.ElectricOutput },
                            PowerCriteria = new MeasurementProgrammingPowerCriteriaV1() {
                                ComparisonCriteria = new List<MdmPowerComparisonCriteriaV1>()
                            },
                            DailyClosureMeasurementTypes = expectedDCTypes,
                            LoadProfileMeasurementTypes = expectedLPTypes
                        }
                    }
                    };

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append("insert into M_SCFG (IDN, PARAM, VALPARAM) VALUES (@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", SampleStorage.SampleORM.SampleIDN);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ParamCodeForMeasurementProgrammingConfiguration);
                    var valParam = reprogrammingConfiguration.TrySerializeAsJson(uow.Context);
                    qb.AddParam("VALPARAM", valParam);
                    var affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    var builder = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto);

                    builder.DeviceReprogrammingWithDeviceReprogrammingCommandForSecondGenerationDeviceOfElectricService(false, false, availablePowerChanged: true, engagedPowerChanged: true, deviceSizeClassChanged: false, supplyPointRoleChanged: false);

                    builder.Value.DueDate = DateTime.Today.AddDays(3);
                    builder.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    builder.Value.ExternalCompanyCode = setupIdnex;

                    var changeMeasurementConfiguration = true;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, builder.Value, true, setupIdn, setupIdnex, cancellationToken, null, null, changeMeasurementConfiguration, false);

                    qb.AppendSelectQuery<M_PROCD>();
                    var commands = qb.Search<M_PROCD>();
                    Assert.Equal(2, commands.Count);
                    var measReprog = commands.Where(x => x.DKEY == CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.MeasurementReprogramming)).Single();

                    var cmdContent = measReprog.DAT.DeserializeJson<MeasurementReprogrammingElectricCommandContentExtendedV1>(uow.Context);
                    Assert.NotNull(cmdContent.DailyClosureReprogramming.StartDate);
                    Assert.NotNull(cmdContent.LoadProfileReprogramming.StartDate);
                    Assert.Equal(expectedDCTypes.Count, cmdContent.DailyClosureReprogramming.Measures.Count);
                    foreach (var measure in expectedDCTypes)
                        Assert.Contains(measure, cmdContent.DailyClosureReprogramming.Measures);
                    Assert.Equal(expectedLPTypes.Count, cmdContent.LoadProfileReprogramming.Measures.Count);
                    foreach (var loadProfile in expectedLPTypes)
                        Assert.Contains(loadProfile, cmdContent.LoadProfileReprogramming.Measures);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private async Task<WorkOrderEnvironmentSetup> TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(EnelTwoBeatQueuesV1UnitOfWork uowQueues, ConcurrentQueue<QueueCommandV1> sendQueue, IWorkOrderV1UnitOfWork uow, WorkOrderRequestV1 request, bool cmoResult, string idn, string idnex, CancellationToken cancellationToken, WorkOrderEnvironmentSetup woSetup = null, DateTime? executionDate = null, bool expectingMeasurementProgramming = false, bool simulateAnomalousStatus = false, bool simulateDuplicateCommand = false)
        {
            WorkOrderEnvironmentSetup woSetup1 = woSetup != null ? woSetup : null;

            var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

            string primaryCommandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(request.Service.Value, request.Code, request.Content, uow.Context);

            DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
            DateTime? setupDmof = null;
            string setupIdn = idn;
            string setupIdnex = idnex;
            MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
            MdmServiceKind setupService = MdmServiceKind.Electric;

            if (woSetup1 == null)
            {
                woSetup1 = new WorkOrderEnvironmentSetup();
                woSetup1.Create(uow, setupService, setupIdn, setupIdnex, request.DeviceSerialNumber, request.SupplyPointCode, setupMmuDmon, setupDmof, setupPlugin, null, null);
            }

            SINFO setupSinfo = woSetup1.Sinfo;
            M_PLG setupMplg = woSetup1.Mplg;
            CompanyMainInfoV1 setupCompany = woSetup1.Company;

            uow.Context.User.CompanyIdItems.Clear();
            uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

            var result1 = serviceWo.EnqueueForExternalApi(request, false);
            AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);

            var woFilters = new WorkOrderV1Filters { ExternalId = new TrnStringFilter(request.ExternalId) };

            var inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

            AssertTrue(inProgressWo.Count() == 1);

            var wo = inProgressWo.First();

            Func<List<InternalCommandV1>> searchWorkOrderCommands = () => { return repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1()).OrderBy(x => x.CreationDate.Value).ToList(); };
            Func<List<InternalWorkOrderV1>> searchWorkOrders = () => { return serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1()); };
            Func<InternalWorkOrderV1> loadWorkOrder = () =>
            {
                var woItems = searchWorkOrders();
                return woItems.First(x => x.ExternalId == request.ExternalId);
            };

            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
            AssertTrue(wo.Status == MdmWorkOrderStatus.New);

            await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                .ConfigureAwait(false);

            wo = loadWorkOrder();

            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
            AssertTrue(wo.Status == MdmWorkOrderStatus.New);

            await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                .ConfigureAwait(false);

            wo = loadWorkOrder();

            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
            AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
            AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

            var cmdsWo = searchWorkOrderCommands();
            AssertTrue(cmdsWo != null && cmdsWo.Count == 1 && cmdsWo.First().Code == primaryCommandCode && cmdsWo.First().Status == MdmCommandStatus.New);

            if (simulateDuplicateCommand)
            {
                wo.Status = MdmWorkOrderStatus.New;
                wo.ExecutionStatus = MdmWorkOrderMacroPhaseStatus.Disabled;

                repoWorkOrders.Update(wo);

                await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                    .ConfigureAwait(false);

                wo = loadWorkOrder();

                AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                cmdsWo = searchWorkOrderCommands();
                AssertTrue(cmdsWo != null && cmdsWo.Count == 1 && cmdsWo.First().Code == primaryCommandCode && cmdsWo.First().Status == MdmCommandStatus.New);
            }

            var cmdWoMse = cmdsWo.First();

            Func<string, string> getWoType = (code) =>
            {
                switch (code)
                {
                    case MdmCommandCode.SupplyActivation:
                        return WorkOrderType.ATT.GetDbValue();

                    case MdmCommandCode.SupplyDisconnection:
                        return WorkOrderType.DIS.GetDbValue();

                    case MdmCommandCode.ContractDataVariations:
                        return WorkOrderType.VDC.GetDbValue();

                    case MdmCommandCode.AccountTransfer:
                        return WorkOrderType.VOL.GetDbValue();

                    case MdmCommandCode.DeviceReprogramming:
                        return WorkOrderType.RIP.GetDbValue();

                    case MdmCommandCode.SupplyReductionForArrearage:
                        return WorkOrderType.RPM.GetDbValue();

                    case MdmCommandCode.SupplyDisconnectionForArrearage:
                        return WorkOrderType.DPM.GetDbValue();

                    case MdmCommandCode.SupplyActivationPostArrearage:
                        return WorkOrderType.APM.GetDbValue();

                    case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                        return WorkOrderType.RCL.GetDbValue();

                    case MdmCommandCode.DeviceDisplayReprogramming:
                        return WorkOrderType.RCD.GetDbValue();

                    case MdmCommandCode.TariffReprogramming:
                        return WorkOrderType.RCT.GetDbValue();

                    case MdmCommandCode.TotalizersReading:
                        {
                            var content = wo.ExternalContent.Request.Content.Raw.DeserializeJson<WorkOrderDeviceDataReadingElectricContentExtendedV1>(uow.Context);
                            if (content.TotalizersKind == MdmDeviceDataReadingTotalizersKind.Instantaneous)
                                return WorkOrderType.LPC.GetDbValue();
                            else
                                return WorkOrderType.LPP.GetDbValue();
                        }

                    default:
                        throw new NotSupportedException("Unable to map command code to woType");
                }
            };

            Func<InternalCommandV1, string, string, Task> sendCommandWorkflowAsync = async (cmd, cmdCode, expectedQueue) =>
             {
                 var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                 var commands = sendQueue.Where(x => x.Command.Code == cmdCode);

                 AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmd.Id)?.Count() == 1);

                 var enqueueCmdWoMse1 = commands.Where(y => y.Command.Id == cmd.Id).First();

                 QueueCommandV1 queueCommand = null;
                 AssertTrue(sendQueue.TryPeek(out queueCommand));
                 AssertTrue(queueCommand != null && queueCommand.Command.Code == cmdCode);
                 sendQueue.TryDequeue(out _);

                 var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                 AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                 AssertTrue(hesQueueMessage.QueueName == expectedQueue);
                 EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                 if (expectedQueue == JMSEnelTwoBeatContants.EnterCmoRequestQueueName)
                 {
                     var xmlCmo = hesQueueMessage.Value.DeserializeXml<WorkOrderActivityExecutionRequest>();
                     Assert.True(xmlCmo.Payload[0].ActivityType == getWoType(cmd.Code));
                 }

                 var cmdSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmd.Id, RawContent = "sentrawcontent", Ticket = Guid.NewGuid() };

                 var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                 commandsSentInfo.Add(cmdSentInfo);

                 var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                 AssertTrue(updatedCmds == 1);

                 var cmds = searchWorkOrderCommands();
                 AssertTrue(cmds != null && cmds.Where(x => x.Code == cmdCode).First().Status == MdmCommandStatus.Pending);
             };

            await sendCommandWorkflowAsync(cmdWoMse, primaryCommandCode, JMSEnelTwoBeatContants.EnterCmoRequestQueueName).ConfigureAwait(false);

            cmdsWo = searchWorkOrderCommands();
            cmdWoMse = cmdsWo.First();

            await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                .ConfigureAwait(false);

            wo = loadWorkOrder();

            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
            AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

            Action<InternalCommandV1, int> receiveCommandWorkflow = (cmd, expectedCmds) =>
            {
                string woTYPE = getWoType(cmd.Code);

                var xmlEnelTwoBeatPublishCmoMse1 = SampleEnelTwoBeat.CreateXMLPublishCmo(cmd.HesTicket.Value, cmoResult, woTYPE, cmd.SupplyPointCode, cmd.DeviceSerialNumber, executionDate);

                uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmoMse1 });

                inProgressWo = searchWorkOrders();

                wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                cmdsWo = searchWorkOrderCommands();

                AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds && cmdsWo.Last().Status == MdmCommandStatus.Received);
            };

            int expectedCmds = 1;

            receiveCommandWorkflow(cmdWoMse, expectedCmds);

            if (simulateAnomalousStatus)
            {
                wo.Status = MdmWorkOrderStatus.New;
                repoWorkOrders.Update(wo);

                await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                    .ConfigureAwait(false);

                await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                    .ConfigureAwait(false);
            }

            await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                .ConfigureAwait(false);

            if (expectingMeasurementProgramming && cmoResult)
                ++expectedCmds;

            cmdsWo = searchWorkOrderCommands();
            if (cmoResult)
                AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds && cmdsWo.Where(x => x.Code == primaryCommandCode).First().Status == MdmCommandStatus.Completed);
            else
                AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds && cmdsWo.First().Status == MdmCommandStatus.Failed);

            cmdWoMse = cmdsWo.First();

            if (expectingMeasurementProgramming)
            {
                if (cmoResult)
                {
                    string commandCodeToValidate = MdmCommandCode.MeasurementReprogramming;
                    AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds && cmdsWo.Where(x => x.Code == commandCodeToValidate).First().Status == MdmCommandStatus.New);

                    cmdWoMse = cmdsWo.Where(x => x.Code == commandCodeToValidate).First();

                    await sendCommandWorkflowAsync(cmdWoMse, commandCodeToValidate, JMSEnelTwoBeatContants.EnterLpRequestQueueName).ConfigureAwait(false);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    cmdWoMse.Status = MdmCommandStatus.Completed;
                    repoCommands.Update(cmdWoMse);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    cmdsWo = searchWorkOrderCommands();
                    AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds && cmdsWo.Where(x => x.Code == commandCodeToValidate).First().Status == MdmCommandStatus.Completed);

                    cmdWoMse = cmdsWo.Where(x => x.Code == commandCodeToValidate).First();

                }
                else
                    AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds);
            }

            wo = loadWorkOrder();

            Action validateFinalOutcome = () =>
            {
                if (cmoResult)
                {
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                }
                else
                {
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);
                }
            };

            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
            validateFinalOutcome();

            var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

            var esito = cmoResult ? Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders.Esito.Positivo.GetDbValue() : Abstractions.V1.Erp.Reti.WorkOrders.Esito.Negativo.GetDbValue();
            AssertTrue(mdmwOutcome.Esito == esito);
            if (cmoResult)
            {
                AssertTrue(mdmwOutcome.Letture.Count > 0);
            }
            else
                AssertTrue(mdmwOutcome.Letture.IsNullOrEmpty());

            repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
            {
                Id = wo.Id,
                CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                Result = true,
                Status = cmoResult ? MdmWorkOrderStatus.Completed : MdmWorkOrderStatus.Failed,
                EndDate = DateTime.Now,
                LastEditingDate = DateTime.Now,
                OutcomeDate = DateTime.Now,
                OutcomeRawContent = "ORC",
                SentDate = DateTime.Now,
                SentRawContent = "SRC",
            });

            wo = loadWorkOrder();

            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);
            validateFinalOutcome();

            return woSetup1;
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TerranovaReadingsRemoteDataReadingMassiveWorkOrderWithRetrieveDataFromStorageOrDefaultStrategyAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup3 = new WorkOrderEnvironmentSetup();
                    woSetup3.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012803", "IT017E90000003", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup4 = new WorkOrderEnvironmentSetup();
                    woSetup4.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012804", "IT017E90000004", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup5 = new WorkOrderEnvironmentSetup();
                    woSetup5.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012805", "IT017E90000005", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var notExistingSerialNumber = "08T4E5A7414012806";
                    var notExistingSupplyPointCode = "IT017E90000006";

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    string requestWorkOrderCode = MdmWorkOrderCode.DataReading;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";
                    string requestExternalId2 = "CA2";

                    var requestContent1 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                    };

                    var requestContent2 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                        Sign = MdmElectricReadingSign.Input
                    };

                    var request1_1 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code}
                        }).ToList(),
                    };

                    var request1_2 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = woSetup3.Device.SerialNumber, SupplyPointCode = woSetup3.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ4", DeviceSerialNumber = woSetup4.Device.SerialNumber, SupplyPointCode = woSetup4.SupplyPoint.Code}
                        }).ToList(),
                    };

                    var request2 = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent2.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId2,
                        LinkedId = request1_1.ExternalId,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ5", DeviceSerialNumber = woSetup5.Device.SerialNumber, SupplyPointCode = woSetup5.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ6", DeviceSerialNumber = notExistingSerialNumber, SupplyPointCode = notExistingSupplyPointCode}
                        }).ToList(),
                    };

                    var result1_1 = serviceWo.EnqueueForMassiveExternalApi(request1_1);
                    AssertTrue(result1_1.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1_1.Info.Count == request1_1.WorkOrderRequests.Count());
                    AssertTrue(result1_1.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1_1.WorkOrderRequests.Count());
                    AssertTrue(result1_1.Data.Where(x => x.Id == request1_1.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1_1.Data.Where(x => x.Id == request1_1.WorkOrderRequests[1].RequestId).Count() == 1);

                    var result1_2 = serviceWo.EnqueueForMassiveExternalApi(request1_2);
                    AssertTrue(result1_2.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1_2.Info.Count == request1_2.WorkOrderRequests.Count());
                    AssertTrue(result1_2.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1_2.WorkOrderRequests.Count());
                    AssertTrue(result1_2.Data.Where(x => x.Id == request1_2.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1_2.Data.Where(x => x.Id == request1_2.WorkOrderRequests[1].RequestId).Count() == 1);


                    var result2 = serviceWo.EnqueueForMassiveExternalApi(request2);
                    AssertTrue(result2.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result2.Info.Count == request2.WorkOrderRequests.Count());
                    AssertTrue(result2.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request2.WorkOrderRequests.Count());
                    AssertTrue(result2.Data.Where(x => x.Id == request2.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result2.Data.Where(x => x.Id == request2.WorkOrderRequests[1].RequestId).Count() == 1);

                    var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1_1.ExternalId, request2.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count() == 2);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);
                    M_CAMKEY mcamKey2 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where (IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}') or (IDN ='{mcamKey2.IDN}' and kcam='{mcamKey2.KCAM}')");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1_1.WorkOrderRequests.Count() + request1_2.WorkOrderRequests.Count();
                    int totWo2 = request2.WorkOrderRequests.Count();
                    int totWo = totWo1 + totWo2;

                    AssertTrue(affectedRowsCount == totWo);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).Count() == 1);

                    var mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    var mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == (request1_1.WorkOrderRequests.Count() + request1_2.WorkOrderRequests.Count()));
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == request2.WorkOrderRequests.Count());
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;
                    var mse3 = woSetup3.Mse;
                    var mse4 = woSetup4.Mse;
                    var mse5 = woSetup5.Mse;
                    var codmse6 = notExistingSerialNumber;

                    var lastBillingDateTime = new DateTime(dtNow.Year, dtNow.Month, 1, 0, 0, 0, DateTimeKind.Local);

                    M_IREA mireaMse1Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage4 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage5 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage6 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse1Storage1, uow);
                    M_IREADB.Create(mireaMse1Storage2, uow);
                    M_IREADB.Create(mireaMse1Storage3, uow);
                    M_IREADB.Create(mireaMse1Storage4, uow);
                    M_IREADB.Create(mireaMse1Storage5, uow);
                    M_IREADB.Create(mireaMse1Storage6, uow);

                    M_IREA mireaMse2Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage4 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage5 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage6 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse2Storage1, uow);
                    M_IREADB.Create(mireaMse2Storage2, uow);
                    M_IREADB.Create(mireaMse2Storage3, uow);
                    M_IREADB.Create(mireaMse2Storage4, uow);
                    M_IREADB.Create(mireaMse2Storage5, uow);
                    M_IREADB.Create(mireaMse2Storage6, uow);

                    M_IREA mireaMse5Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse5Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse5Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse5Storage1, uow);
                    M_IREADB.Create(mireaMse5Storage2, uow);
                    M_IREADB.Create(mireaMse5Storage3, uow);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    var mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    var mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    var woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    var woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    var woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    var woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();
                    var woMse5 = mwo2Items.Where(x => x.DeviceSerialNumber == mse5.CODMSE).First();
                    var woMse6 = mwo2Items.Where(x => x.DeviceSerialNumber == codmse6).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse5.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse5.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse5.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse6.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse6.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse6.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse6.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woMse6.FailureInfo != null && !woMse6.FailureInfo.Message.IsNullOrWhiteSpace());

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse1?.Count() ?? 0) == 0);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse2?.Count() ?? 0) == 0);

                    var cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse3.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse4.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse5 = repoCommands.SearchForWorkOrder(woMse5.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse5?.Count() ?? 0) == 0);

                    var cmdsWoMse6 = repoCommands.SearchForWorkOrder(woMse6.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse6?.Count() ?? 0) == 0);

                    var cmdWoMse3 = cmdsWoMse3.First();
                    var cmdWoMse4 = cmdsWoMse4.First();

                    var groupedCommands = serviceWo.EnqueueForHes()?.Where(x => x.LinkedCommands.Count >= 2).FirstOrDefault();

                    AssertTrue(groupedCommands != null && groupedCommands.LinkedCommands?.Count() >= 2 && groupedCommands.LinkedCommands.Where(y => (y.Id == cmdWoMse3.Id || y.Id == cmdWoMse4.Id))?.Count() == 2);

                    var enqueueCmdWoMse3 = groupedCommands.LinkedCommands.Where(y => y.Id == cmdWoMse3.Id).First();
                    var enqueueCmdWoMse4 = groupedCommands.LinkedCommands.Where(y => y.Id == cmdWoMse4.Id).First();

                    var cmdWoMse3SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse3.Id, RawContent = null, Ticket = Guid.NewGuid(), TicketGroup = enqueueCmdWoMse3.HesTicketForGroup };
                    var cmdWoMse4SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse4.Id, RawContent = null, Ticket = Guid.NewGuid(), TicketGroup = enqueueCmdWoMse4.HesTicketForGroup };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMse3SentInfo);
                    commandsSentInfo.Add(cmdWoMse4SentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 2);

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Pending);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();
                    woMse5 = mwo2Items.Where(x => x.DeviceSerialNumber == mse5.CODMSE).First();
                    woMse6 = mwo2Items.Where(x => x.DeviceSerialNumber == codmse6).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse5.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse5.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse5.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse6.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse6.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse6.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse6.Status == MdmWorkOrderStatus.Failed);

                    var spidRROItems = new List<SupplyPointMeterV1WithCommand>();
                    spidRROItems.Add(new SupplyPointMeterV1WithCommand { IsValidPublish = false, ReplyId = cmdWoMse3.HesTicket.Value, SerialNumber = cmdWoMse3.DeviceSerialNumber, SupplyPointCode = cmdWoMse3.SupplyPointCode });

                    var xmlEnelTwoBeatRroResponseList = CreateXMLPublishRroList(spidRROItems);
                    serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, Value = xmlEnelTwoBeatRroResponseList });

                    spidRROItems = new List<SupplyPointMeterV1WithCommand>();
                    spidRROItems.Add(new SupplyPointMeterV1WithCommand { IsValidPublish = true, ReplyId = cmdWoMse4.HesTicket.Value, SerialNumber = cmdWoMse4.DeviceSerialNumber, SupplyPointCode = cmdWoMse4.SupplyPointCode });

                    xmlEnelTwoBeatRroResponseList = CreateXMLPublishRroList(spidRROItems);
                    serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, Value = xmlEnelTwoBeatRroResponseList });

                    await serviceWo.ImportCommandsRawDataAsync(100, 10, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Received);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Failed);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse1.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse2.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse3.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse4.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse5.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse6.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    mwoFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 3);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 4);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 4);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 2);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 2);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }


        public static IEnumerable<object[]> GetTerranovaReadingsRemoteDataReadingMassiveWorkOrderWithRetrieveDataFromDeviceOnlyStrategyDataSet()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTerranovaReadingsRemoteDataReadingMassiveWorkOrderWithRetrieveDataFromDeviceOnlyStrategyDataSet))]
        public async Task WorkOrderService_TerranovaReadingsRemoteDataReadingMassiveWorkOrderWithRetrieveDataFromDeviceOnlyStrategyAsync(bool simulateDuplicateCommand, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_PROCLOG");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    string requestWorkOrderCode = MdmWorkOrderCode.DataReading;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";

                    var requestContent1 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromDeviceOnly,
                    };

                    var request1 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code}
                        }).ToList(),
                    };

                    var result1 = serviceWo.EnqueueForMassiveExternalApi(request1);
                    AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1.Info.Count == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[1].RequestId).Count() == 1);

                    var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}'");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1.WorkOrderRequests.Count();

                    AssertTrue(affectedRowsCount == totWo1);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);

                    var mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    var mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    var woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse1.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse2.First().Status == MdmCommandStatus.New);

                    if (simulateDuplicateCommand)
                    {
                        woMse1.SetStatus(MdmWorkOrderStatus.New);
                        woMse1.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Disabled);

                        woMse2.SetStatus(MdmWorkOrderStatus.New);
                        woMse2.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Disabled);

                        repoWorkOrders.Update(woMse1);
                        repoWorkOrders.Update(woMse2);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                                .ConfigureAwait(false);

                        mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                        woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                        woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                        AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                        AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                        cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                        AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse1.First().Status == MdmCommandStatus.New);

                        cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                        AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse2.First().Status == MdmCommandStatus.New);
                    }

                    var cmdWoMse1 = cmdsWoMse1.First();
                    var cmdWoMse2 = cmdsWoMse2.First();

                    var groupedCommands = serviceWo.EnqueueForHes()?.Where(x => x.LinkedCommands.Count >= 2).FirstOrDefault();

                    AssertTrue(groupedCommands != null && groupedCommands.LinkedCommands?.Count() >= 2 && groupedCommands.LinkedCommands.Where(y => (y.Id == cmdWoMse1.Id || y.Id == cmdWoMse2.Id))?.Count() == 2);

                    var enqueueCmdWoMse1 = groupedCommands.LinkedCommands.Where(y => y.Id == cmdWoMse1.Id).First();
                    var enqueueCmdWoMse2 = groupedCommands.LinkedCommands.Where(y => y.Id == cmdWoMse2.Id).First();

                    var cmdWoMse1SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse1.Id, RawContent = null, Ticket = Guid.NewGuid(), TicketGroup = enqueueCmdWoMse1.HesTicketForGroup };
                    var cmdWoMse2SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse2.Id, RawContent = null, Ticket = Guid.NewGuid(), TicketGroup = enqueueCmdWoMse2.HesTicketForGroup };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMse1SentInfo);
                    commandsSentInfo.Add(cmdWoMse2SentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 2);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Pending);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    var spidRROItems = new List<SupplyPointMeterV1WithCommand>();
                    spidRROItems.Add(new SupplyPointMeterV1WithCommand { IsValidPublish = false, ReplyId = cmdWoMse1.HesTicket.Value, SerialNumber = cmdWoMse1.DeviceSerialNumber, SupplyPointCode = cmdWoMse1.SupplyPointCode });

                    var xmlEnelTwoBeatRroResponseList = CreateXMLPublishRroList(spidRROItems);
                    serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, Value = xmlEnelTwoBeatRroResponseList });

                    spidRROItems = new List<SupplyPointMeterV1WithCommand>();
                    spidRROItems.Add(new SupplyPointMeterV1WithCommand { IsValidPublish = true, ReplyId = cmdWoMse2.HesTicket.Value, SerialNumber = cmdWoMse2.DeviceSerialNumber, SupplyPointCode = cmdWoMse2.SupplyPointCode });

                    xmlEnelTwoBeatRroResponseList = CreateXMLPublishRroList(spidRROItems);
                    serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, Value = xmlEnelTwoBeatRroResponseList });

                    await serviceWo.ImportCommandsRawDataAsync(100, 10, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Received);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Failed);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse1.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse2.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    mwoFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == totWo1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_MDMRemoteDataReadingMassiveWorkOrderWithRetrieveDataFromDeviceOnlyStrategyAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var notExistingSerialNumber = "08T4E5A7414012806";
                    var notExistingSupplyPointCode = "IT017E90000006";

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.Tamm;
                    string requestWorkOrderCode = MdmWorkOrderCode.DataReading;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";

                    var requestContent1 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromDeviceOnly,
                    };

                    var request1 = new WebMassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code},
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = notExistingSerialNumber, SupplyPointCode = notExistingSupplyPointCode}
                        }).ToList(),
                        CompanyId = setupCompany.Id,
                    };

                    var result1 = serviceWo.EnqueueForMassiveWebApi(request1);
                    AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1.Info.Count == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[1].RequestId).Count() == 1);
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[2].RequestId).Count() == 1);

                    var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}'");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1.WorkOrderRequests.Count();

                    AssertTrue(affectedRowsCount == totWo1);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);

                    var mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    var mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    var woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    var woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    var woMmuNotExisting = mwo1Items.Where(x => x.DeviceSerialNumber == notExistingSerialNumber).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMmuNotExisting.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMmuNotExisting.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMmuNotExisting.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMmuNotExisting.Status == MdmWorkOrderStatus.Failed);

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse1.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse2.First().Status == MdmCommandStatus.New);

                    var cmdWoMse1 = cmdsWoMse1.First();
                    var cmdWoMse2 = cmdsWoMse2.First();

                    var groupedCommands = serviceWo.EnqueueForHes()?.Where(x => x.LinkedCommands.Count >= 2).FirstOrDefault();

                    AssertTrue(groupedCommands != null && groupedCommands.LinkedCommands?.Count() >= 2 && groupedCommands.LinkedCommands.Where(y => (y.Id == cmdWoMse1.Id || y.Id == cmdWoMse2.Id))?.Count() == 2);

                    var enqueueCmdWoMse1 = groupedCommands.LinkedCommands.Where(y => y.Id == cmdWoMse1.Id).First();
                    var enqueueCmdWoMse2 = groupedCommands.LinkedCommands.Where(y => y.Id == cmdWoMse2.Id).First();

                    var cmdWoMse1SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse1.Id, RawContent = null, Ticket = Guid.NewGuid(), TicketGroup = enqueueCmdWoMse1.HesTicketForGroup };
                    var cmdWoMse2SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse2.Id, RawContent = null, Ticket = Guid.NewGuid(), TicketGroup = enqueueCmdWoMse2.HesTicketForGroup };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMse1SentInfo);
                    commandsSentInfo.Add(cmdWoMse2SentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 2);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Pending);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    var spidRROItems = new List<SupplyPointMeterV1WithCommand>();
                    spidRROItems.Add(new SupplyPointMeterV1WithCommand { IsValidPublish = false, ReplyId = cmdWoMse1.HesTicket.Value, SerialNumber = cmdWoMse1.DeviceSerialNumber, SupplyPointCode = cmdWoMse1.SupplyPointCode });

                    var xmlEnelTwoBeatRroResponseList = CreateXMLPublishRroList(spidRROItems);
                    serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, Value = xmlEnelTwoBeatRroResponseList });

                    spidRROItems = new List<SupplyPointMeterV1WithCommand>();
                    spidRROItems.Add(new SupplyPointMeterV1WithCommand { IsValidPublish = true, ReplyId = cmdWoMse2.HesTicket.Value, SerialNumber = cmdWoMse2.DeviceSerialNumber, SupplyPointCode = cmdWoMse2.SupplyPointCode });

                    xmlEnelTwoBeatRroResponseList = CreateXMLPublishRroList(spidRROItems);
                    serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, Value = xmlEnelTwoBeatRroResponseList });

                    await serviceWo.ImportCommandsRawDataAsync(100, 10, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Received);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Failed);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    mwoFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 2);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == totWo1 - 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == totWo1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TerranovaReadingsRemoteDataReadingMassiveWorkOrderWithRetrieveDataFromStorageOrDefaultStrategy_Atlantica_Async(CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_IREA");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup3 = new WorkOrderEnvironmentSetup();
                    woSetup3.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012803", "IT017E90000003", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup4 = new WorkOrderEnvironmentSetup();
                    woSetup4.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012804", "IT017E90000004", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup5 = new WorkOrderEnvironmentSetup();
                    woSetup5.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012805", "IT017E90000005", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var notExistingSerialNumber = "08T4E5A7414012806";
                    var notExistingSupplyPointCode = "IT017E90000006";

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    string requestWorkOrderCode = MdmWorkOrderCode.DataReading;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";
                    string requestExternalId2 = "CA2";

                    var requestContent1 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                    };

                    var requestContent2 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                        Sign = MdmElectricReadingSign.Input
                    };

                    var request1_1 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code}
                        }).ToList(),
                    };

                    var request1_2 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = woSetup3.Device.SerialNumber, SupplyPointCode = woSetup3.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ4", DeviceSerialNumber = woSetup4.Device.SerialNumber, SupplyPointCode = woSetup4.SupplyPoint.Code}
                        }).ToList(),
                    };

                    var request2 = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent2.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId2,
                        LinkedId = request1_1.ExternalId,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ5", DeviceSerialNumber = woSetup5.Device.SerialNumber, SupplyPointCode = woSetup5.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ6", DeviceSerialNumber = notExistingSerialNumber, SupplyPointCode = notExistingSupplyPointCode}
                        }).ToList(),
                    };

                    var result1_1 = serviceWo.EnqueueForMassiveExternalApi(request1_1);
                    AssertTrue(result1_1.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1_1.Info.Count == request1_1.WorkOrderRequests.Count());
                    AssertTrue(result1_1.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1_1.WorkOrderRequests.Count());
                    AssertTrue(result1_1.Data.Where(x => x.Id == request1_1.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1_1.Data.Where(x => x.Id == request1_1.WorkOrderRequests[1].RequestId).Count() == 1);

                    var result1_2 = serviceWo.EnqueueForMassiveExternalApi(request1_2);
                    AssertTrue(result1_2.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1_2.Info.Count == request1_2.WorkOrderRequests.Count());
                    AssertTrue(result1_2.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1_2.WorkOrderRequests.Count());
                    AssertTrue(result1_2.Data.Where(x => x.Id == request1_2.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1_2.Data.Where(x => x.Id == request1_2.WorkOrderRequests[1].RequestId).Count() == 1);


                    var result2 = serviceWo.EnqueueForMassiveExternalApi(request2);
                    AssertTrue(result2.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result2.Info.Count == request2.WorkOrderRequests.Count());
                    AssertTrue(result2.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request2.WorkOrderRequests.Count());
                    AssertTrue(result2.Data.Where(x => x.Id == request2.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result2.Data.Where(x => x.Id == request2.WorkOrderRequests[1].RequestId).Count() == 1);

                    Func<List<InternalMassiveWorkOrderExtendedV1>> searchMassiveWo = () =>
                    {
                        var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1_1.ExternalId, request2.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                        return serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1()); ;
                    };

                    var inProgressMWo = searchMassiveWo();

                    AssertTrue(inProgressMWo.Count() == 2);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);
                    M_CAMKEY mcamKey2 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where (IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}') or (IDN ='{mcamKey2.IDN}' and kcam='{mcamKey2.KCAM}')");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1_1.WorkOrderRequests.Count() + request1_2.WorkOrderRequests.Count();
                    int totWo2 = request2.WorkOrderRequests.Count();
                    int totWo = totWo1 + totWo2;

                    AssertTrue(affectedRowsCount == totWo);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).Count() == 1);

                    var mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    var mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == (request1_1.WorkOrderRequests.Count() + request1_2.WorkOrderRequests.Count()));
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == request2.WorkOrderRequests.Count());
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;
                    var mse3 = woSetup3.Mse;
                    var mse4 = woSetup4.Mse;
                    var mse5 = woSetup5.Mse;
                    var codmse6 = notExistingSerialNumber;

                    var lastBillingDateTime = new DateTime(dtNow.Year, dtNow.Month, 1, 0, 0, 0, DateTimeKind.Local);

                    M_IREA mireaMse1Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage4 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage5 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage6 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse1Storage1, uow);
                    M_IREADB.Create(mireaMse1Storage2, uow);
                    M_IREADB.Create(mireaMse1Storage3, uow);
                    M_IREADB.Create(mireaMse1Storage4, uow);
                    M_IREADB.Create(mireaMse1Storage5, uow);
                    M_IREADB.Create(mireaMse1Storage6, uow);

                    M_IREA mireaMse2Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage4 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage5 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage6 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse2Storage1, uow);
                    M_IREADB.Create(mireaMse2Storage2, uow);
                    M_IREADB.Create(mireaMse2Storage3, uow);
                    M_IREADB.Create(mireaMse2Storage4, uow);
                    M_IREADB.Create(mireaMse2Storage5, uow);
                    M_IREADB.Create(mireaMse2Storage6, uow);

                    M_IREA mireaMse5Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse5Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse5Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse5Storage1, uow);
                    M_IREADB.Create(mireaMse5Storage2, uow);
                    M_IREADB.Create(mireaMse5Storage3, uow);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    var mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    var mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    var woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    var woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    var woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    var woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();
                    var woMse5 = mwo2Items.Where(x => x.DeviceSerialNumber == mse5.CODMSE).First();
                    var woMse6 = mwo2Items.Where(x => x.DeviceSerialNumber == codmse6).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse5.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse5.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse5.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse6.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse6.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse6.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse6.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woMse6.FailureInfo != null && !woMse6.FailureInfo.Message.IsNullOrWhiteSpace());

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse1?.Count() ?? 0) == 0);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse2?.Count() ?? 0) == 0);

                    var cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse3.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse4.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse5 = repoCommands.SearchForWorkOrder(woMse5.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse5?.Count() ?? 0) == 0);

                    var cmdsWoMse6 = repoCommands.SearchForWorkOrder(woMse6.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse6?.Count() ?? 0) == 0);

                    var cmdWoMse3 = cmdsWoMse3.First();
                    var cmdWoMse4 = cmdsWoMse4.First();

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.LinkedCommands.Count() >= 2 && queueCommand.LinkedCommands.Where(y => (y.Id == cmdWoMse3.Id || y.Id == cmdWoMse4.Id))?.Count() == 2);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.ReadingOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);


                    var enqueueCmdWoMse3 = queueCommand.LinkedCommands.Where(y => y.Id == cmdWoMse3.Id).First();
                    var enqueueCmdWoMse4 = queueCommand.LinkedCommands.Where(y => y.Id == cmdWoMse4.Id).First();

                    var cmdWoMse3SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse3.Id, RawContent = null, Ticket = cmdWoMse3.HesTicket, TicketGroup = enqueueCmdWoMse3.HesTicketForGroup };
                    var cmdWoMse4SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse4.Id, RawContent = null, Ticket = cmdWoMse4.HesTicket, TicketGroup = enqueueCmdWoMse4.HesTicketForGroup };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                        cmdWoMse3SentInfo,
                        cmdWoMse4SentInfo
                    };

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 2);

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Pending);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();
                    woMse5 = mwo2Items.Where(x => x.DeviceSerialNumber == mse5.CODMSE).First();
                    woMse6 = mwo2Items.Where(x => x.DeviceSerialNumber == codmse6).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse5.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse5.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse5.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse6.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse6.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse6.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse6.Status == MdmWorkOrderStatus.Failed);


                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.ReadingOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildReadingOrderResponseRawValue(enqueueCmdWoMse3.HesTicket.Value.ToString(), true),
                    };
                    uow.AtlanticaService.ParseResponse(response);
                    response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.ReadingOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildReadingOrderResponseRawValue(enqueueCmdWoMse4.HesTicket.Value.ToString(), true),
                    };
                    uow.AtlanticaService.ParseResponse(response);

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    AssertTrue(cmdWoMse3.Status == MdmCommandStatus.Pending);
                    AssertTrue(cmdWoMse4.Status == MdmCommandStatus.Pending);

                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.ReadingOrderPublishQueueName,
                        Value = SampleStandardHesIntegration.BuildReadingOrderPublish(enqueueCmdWoMse3.HesTicket.Value.ToString(), false, enqueueCmdWoMse3.DeviceSerialNumber, woMse3.SupplyPointCode).SerializeAsXml(Encoding.UTF8),
                    };
                    uow.AtlanticaService.ParsePublish(publish);
                    publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.ReadingOrderPublishQueueName,
                        Value = SampleStandardHesIntegration.BuildReadingOrderPublish(enqueueCmdWoMse4.HesTicket.Value.ToString(), true, enqueueCmdWoMse4.DeviceSerialNumber, woMse4.SupplyPointCode).SerializeAsXml(Encoding.UTF8),
                    };
                    uow.AtlanticaService.ParsePublish(publish);

                    await serviceWo.ImportCommandsRawDataAsync(100, 10, cancellationToken).ConfigureAwait(false);

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Received);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);


                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Failed);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    inProgressMWo = searchMassiveWo();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse1.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse2.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse3.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse4.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse5.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse6.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(new MassiveWorkOrderV1Filters() { Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished) }, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 3);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 4);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 4);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 2);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 2);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_MDMRemoteSupplyActivationMassiveWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var notExistingSerialNumber = "08T4E5A7414012806";
                    var notExistingSupplyPointCode = "IT017E90000006";


                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.Tamm;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";

                    var requestContent1 = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = dtNow,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    var request1 = new WebMassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code},
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = notExistingSerialNumber, SupplyPointCode = notExistingSupplyPointCode},
                        }).ToList(),
                        CompanyId = setupCompany.Id,
                    };

                    var result1 = serviceWo.EnqueueForMassiveWebApi(request1);
                    AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1.Info.Count == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[1].RequestId).Count() == 1);

                    var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}'");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1.WorkOrderRequests.Count();

                    AssertTrue(affectedRowsCount == totWo1);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);

                    var mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    var mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    var woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    var woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    var woMmuNotExisting = mwo1Items.Where(x => x.DeviceSerialNumber == notExistingSerialNumber).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMmuNotExisting.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMmuNotExisting.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMmuNotExisting.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMmuNotExisting.Status == MdmWorkOrderStatus.Failed);

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Code == MdmCommandCode.SupplyActivation && cmdsWoMse1.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Code == MdmCommandCode.SupplyActivation && cmdsWoMse2.First().Status == MdmCommandStatus.New);

                    var cmdWoMse1 = cmdsWoMse1.First();
                    var cmdWoMse2 = cmdsWoMse2.First();

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.SupplyActivation);

                    AssertTrue(commands != null && commands.Count() >= 2 && commands.Where(y => (y.Command.Id == cmdWoMse1.Id || y.Command.Id == cmdWoMse2.Id))?.Count() == 2);

                    var enqueueCmdWoMse1 = commands.Where(y => y.Command.Id == cmdWoMse1.Id).First();
                    var enqueueCmdWoMse2 = commands.Where(y => y.Command.Id == cmdWoMse2.Id).First();

                    var cmdWoMse1SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse1.Id, RawContent = "sentrawcontent", Ticket = Guid.NewGuid() };
                    var cmdWoMse2SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse2.Id, RawContent = "sentrawcontent", Ticket = Guid.NewGuid() };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMse1SentInfo);
                    commandsSentInfo.Add(cmdWoMse2SentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 2);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Pending);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    var xmlEnelTwoBeatPublishCmoMse1 = SampleEnelTwoBeat.CreateXMLPublishCmo(cmdWoMse1.HesTicket.Value, false, "ATT", cmdWoMse1.SupplyPointCode, cmdWoMse1.DeviceSerialNumber);
                    //serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmoMse1 });

                    var xmlEnelTwoBeatPublishCmoMse2 = SampleEnelTwoBeat.CreateXMLPublishCmo(cmdWoMse2.HesTicket.Value, true, "ATT", cmdWoMse2.SupplyPointCode, cmdWoMse2.DeviceSerialNumber);
                    //serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmoMse2 });     

                    repoCommands.UpdateOutcomeReceivedInfoFromHes(cmdWoMse1.HesTicket.Value.ToString(), DateTime.Now, new CommandOutcomeContentV1() { Address = "address", Raw = xmlEnelTwoBeatPublishCmoMse1, Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCMO });
                    repoCommands.UpdateOutcomeReceivedInfoFromHes(cmdWoMse2.HesTicket.Value.ToString(), DateTime.Now, new CommandOutcomeContentV1() { Address = "address", Raw = xmlEnelTwoBeatPublishCmoMse2, Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCMO });

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Received);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Failed);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    mwoFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 2);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == totWo1 - 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == totWo1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetTerranovaWorkForceRemoteSupplyActivationMassiveWorkOrderDataSet()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceRemoteSupplyActivationMassiveWorkOrderDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteSupplyActivationMassiveWorkOrderAsync(bool simulateDuplicateCommand, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var notExistingSerialNumber = "08T4E5A7414012806";
                    var notExistingSupplyPointCode = "IT017E90000006";


                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";

                    var requestContent1 = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = dtNow,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    var request1 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code},
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = notExistingSerialNumber, SupplyPointCode = notExistingSupplyPointCode},
                        }).ToList(),
                    };

                    var result1 = serviceWo.EnqueueForMassiveExternalApi(request1);
                    AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1.Info.Count == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1.WorkOrderRequests.Count());
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1.Data.Where(x => x.Id == request1.WorkOrderRequests[1].RequestId).Count() == 1);

                    var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}'");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1.WorkOrderRequests.Count();

                    AssertTrue(affectedRowsCount == totWo1);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);

                    var mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    var mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    var woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    var woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    var woMmuNotExisting = mwo1Items.Where(x => x.DeviceSerialNumber == notExistingSerialNumber).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMmuNotExisting.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMmuNotExisting.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMmuNotExisting.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMmuNotExisting.Status == MdmWorkOrderStatus.Failed);

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Code == MdmCommandCode.SupplyActivation && cmdsWoMse1.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Code == MdmCommandCode.SupplyActivation && cmdsWoMse2.First().Status == MdmCommandStatus.New);

                    if (simulateDuplicateCommand)
                    {
                        woMse1.SetStatus(MdmWorkOrderStatus.New);
                        woMse1.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Disabled);

                        woMse2.SetStatus(MdmWorkOrderStatus.New);
                        woMse2.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Disabled);

                        repoWorkOrders.Update(woMse1);
                        repoWorkOrders.Update(woMse2);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                                .ConfigureAwait(false);

                        mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                        woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                        woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                        AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                        AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                        cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                        AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Code == MdmCommandCode.SupplyActivation && cmdsWoMse1.First().Status == MdmCommandStatus.New);

                        cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                        AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Code == MdmCommandCode.SupplyActivation && cmdsWoMse2.First().Status == MdmCommandStatus.New);
                    }

                    var cmdWoMse1 = cmdsWoMse1.First();
                    var cmdWoMse2 = cmdsWoMse2.First();

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.SupplyActivation);

                    AssertTrue(commands != null && commands.Count() >= 2 && commands.Where(y => (y.Command.Id == cmdWoMse1.Id || y.Command.Id == cmdWoMse2.Id))?.Count() == 2);

                    var enqueueCmdWoMse1 = commands.Where(y => y.Command.Id == cmdWoMse1.Id).First();
                    var enqueueCmdWoMse2 = commands.Where(y => y.Command.Id == cmdWoMse2.Id).First();

                    var cmdWoMse1SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse1.Id, RawContent = "sentrawcontent", Ticket = Guid.NewGuid() };
                    var cmdWoMse2SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse2.Id, RawContent = "sentrawcontent", Ticket = Guid.NewGuid() };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMse1SentInfo);
                    commandsSentInfo.Add(cmdWoMse2SentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 2);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Pending);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    var xmlEnelTwoBeatPublishCmoMse1 = SampleEnelTwoBeat.CreateXMLPublishCmo(cmdWoMse1.HesTicket.Value, false, "ATT", cmdWoMse1.SupplyPointCode, cmdWoMse1.DeviceSerialNumber);
                    //serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmoMse1 });

                    var xmlEnelTwoBeatPublishCmoMse2 = SampleEnelTwoBeat.CreateXMLPublishCmo(cmdWoMse2.HesTicket.Value, true, "ATT", cmdWoMse2.SupplyPointCode, cmdWoMse2.DeviceSerialNumber);
                    //serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmoMse2 });     

                    repoCommands.UpdateOutcomeReceivedInfoFromHes(cmdWoMse1.HesTicket.Value.ToString(), DateTime.Now, new CommandOutcomeContentV1() { Address = "address", Raw = xmlEnelTwoBeatPublishCmoMse1, Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCMO });
                    repoCommands.UpdateOutcomeReceivedInfoFromHes(cmdWoMse2.HesTicket.Value.ToString(), DateTime.Now, new CommandOutcomeContentV1() { Address = "address", Raw = xmlEnelTwoBeatPublishCmoMse2, Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCMO });

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Received);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Failed);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.Failed);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.Completed);

                    AssertTrue(woMmuNotExisting.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMmuNotExisting.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMmuNotExisting.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMmuNotExisting.Status == MdmWorkOrderStatus.Failed);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse1.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse2.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMmuNotExisting.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    mwoFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 2);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1 - 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == totWo1 - 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == totWo1);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_MDMRemoteSupplyActivationWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.Tamm;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    var requestContent1 = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = dtNow,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    var request1 = new WebWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "EXT",
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        DeviceId = woSetup1.Device.Id,
                        DeviceSerialNumber = woSetup1.Device.SerialNumber,
                        SupplyPointCode = woSetup1.SupplyPoint.Code,
                        SupplyPointId = woSetup1.SupplyPoint.Id,
                        CompanyId = setupCompany.Id,
                    };

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result1 = serviceWo.EnqueueForWebApi(request1, true);
                    AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);

                    var woFilters = new WorkOrderV1Filters { ExternalId = new TrnStringFilter(request1.ExternalId) };
                    var inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressWo.Count() == 1);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    var wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    AssertTrue(wo1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo1.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Code == MdmCommandCode.SupplyActivation && cmdsWo1.First().Status == MdmCommandStatus.New);

                    var cmdWoMse1 = cmdsWo1.First();

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.SupplyActivation);

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMse1.Id)?.Count() == 1);

                    var enqueueCmdWoMse1 = commands.Where(y => y.Command.Id == cmdWoMse1.Id).First();

                    var cmdWoMse1SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse1.Id, RawContent = "sentrawcontent", Ticket = Guid.NewGuid() };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMse1SentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse1 = cmdsWo1.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    AssertTrue(wo1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo1.Status == MdmWorkOrderStatus.InProgress);

                    var xmlEnelTwoBeatPublishCmoMse1 = SampleEnelTwoBeat.CreateXMLPublishCmo(cmdWoMse1.HesTicket.Value, false, "ATT", cmdWoMse1.SupplyPointCode, cmdWoMse1.DeviceSerialNumber);
                    //serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmoMse1 });

                    repoCommands.UpdateOutcomeReceivedInfoFromHes(cmdWoMse1.HesTicket.Value.ToString(), DateTime.Now, new CommandOutcomeContentV1() { Address = "address", Raw = xmlEnelTwoBeatPublishCmoMse1, Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCMO });

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Status == MdmCommandStatus.Received);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Status == MdmCommandStatus.Failed);

                    cmdWoMse1 = cmdsWo1.First();

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    AssertTrue(wo1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo1.Status == MdmWorkOrderStatus.Failed);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteSupplyActivationWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;


                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    var requestContent1 = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = dtNow,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    var request1 = new WorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "EXT",
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        DeviceSerialNumber = woSetup1.Device.SerialNumber,
                        SupplyPointCode = woSetup1.SupplyPoint.Code,
                    };

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result1 = serviceWo.EnqueueForExternalApi(request1, false);
                    AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);

                    var woFilters = new WorkOrderV1Filters { ExternalId = new TrnStringFilter(request1.ExternalId) };
                    var inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressWo.Count() == 1);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    var wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    AssertTrue(wo1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo1.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Code == MdmCommandCode.SupplyActivation && cmdsWo1.First().Status == MdmCommandStatus.New);

                    var cmdWoMse1 = cmdsWo1.First();

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.SupplyActivation);

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMse1.Id)?.Count() == 1);

                    var enqueueCmdWoMse1 = commands.Where(y => y.Command.Id == cmdWoMse1.Id).First();

                    var cmdWoMse1SentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = cmdWoMse1.Id, RawContent = "sentrawcontent", Ticket = Guid.NewGuid() };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMse1SentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse1 = cmdsWo1.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    AssertTrue(wo1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo1.Status == MdmWorkOrderStatus.InProgress);

                    var xmlEnelTwoBeatPublishCmoMse1 = SampleEnelTwoBeat.CreateXMLPublishCmo(cmdWoMse1.HesTicket.Value, false, "ATT", cmdWoMse1.SupplyPointCode, cmdWoMse1.DeviceSerialNumber);
                    //serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmoMse1 });

                    repoCommands.UpdateOutcomeReceivedInfoFromHes(cmdWoMse1.HesTicket.Value.ToString(), DateTime.Now, new CommandOutcomeContentV1() { Address = "address", Raw = xmlEnelTwoBeatPublishCmoMse1, Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCMO });

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Status == MdmCommandStatus.Received);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    cmdsWo1 = repoCommands.SearchForWorkOrder(wo1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo1 != null && cmdsWo1.Count == 1 && cmdsWo1.First().Status == MdmCommandStatus.Failed);

                    cmdWoMse1 = cmdsWo1.First();

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    AssertTrue(wo1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo1.Status == MdmWorkOrderStatus.Failed);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = wo1.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo1 = inProgressWo.Where(x => x.ExternalId == request1.ExternalId).First();

                    AssertTrue(wo1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo1.Status == MdmWorkOrderStatus.Failed);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteAccountTransferElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);

                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderAccountTransferElectricContentV1 requestContent = new WorkOrderAccountTransferElectricContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        ReductionFactor = 100,
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Activated,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.AccountTransfer,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.AccountTransfer);

                    var commandContent = command.Content.DeserializeJson<WorkOrderAccountTransferElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(requestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(requestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(requestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(requestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(requestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(requestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(requestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(requestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(requestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(requestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(requestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(requestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(requestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && requestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && requestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(requestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(requestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(requestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(requestContent.ReductionFactor == commandContent.ReductionFactor);
                    AssertTrue(requestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(commandContent.SupplyStatus == MdmSupplyStatus.Activated);
                    AssertTrue(requestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(requestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(requestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(requestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(requestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(requestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(requestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && requestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && requestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(requestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(requestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(requestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(requestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(requestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(requestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(requestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(requestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(requestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(requestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertObjectsEqual(requestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(requestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    requestContent.PegiCode = null;
                    requestContent.TariffCode = null;
                    requestContent.CalendarCode = null;
                    requestContent.BillingStartDate = null;
                    requestContent.BillingPeriodicity = null;
                    requestContent.LoadProfileSamplingFrequency = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<WorkOrderAccountTransferElectricContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);

                    requestContent.TariffCode = null;
                    requestContent.TariffConfigurations = null;
                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;
                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteContractDataVariationsElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderContractDataVariationsElectricContentV1 requestContent = new WorkOrderContractDataVariationsElectricContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.ContractDataVariations,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.ContractDataVariations);

                    var commandContent = command.Content.DeserializeJson<WorkOrderContractDataVariationsElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(requestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(requestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(requestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(requestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(requestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(requestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(requestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(requestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(requestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(requestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(requestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(requestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(requestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && requestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && requestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(requestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(requestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(requestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandContent.ReductionFactor == 100);
                    AssertTrue(commandContent.SupplyStatus == MdmSupplyStatus.Activated);
                    AssertTrue(requestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(requestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(requestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(requestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(requestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(requestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(requestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(requestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && requestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && requestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(requestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(requestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(requestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(requestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(requestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(requestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(requestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(requestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(requestContent.Tsen == commandContent.Tsen);
                    AssertTrue(requestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && requestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && requestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(requestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && requestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && requestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(requestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(requestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertObjectsEqual(requestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(requestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    requestContent.PegiCode = null;
                    requestContent.TariffCode = null;
                    requestContent.CalendarCode = null;
                    requestContent.BillingStartDate = null;
                    requestContent.BillingPeriodicity = null;
                    requestContent.LoadProfileSamplingFrequency = null;
                    requestContent.SupplyStartDate = null;
                    requestContent.SupplyEndDate = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<WorkOrderContractDataVariationsElectricContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    requestContent.TariffCode = null;
                    requestContent.TariffConfigurations = null;
                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;
                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteMeasurementReprogrammingElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    string commandCode = MdmCommandCode.MeasurementReprogramming;
                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();
                    defaultWoSettings.CompanyCode = "CompanyCode";

                    MeasurementReprogrammingElectricCommandContentV1 commandRequestContent = new MeasurementReprogrammingElectricCommandContentV1
                    {
                        DailyClosureReprogramming = new DailyClosureReprogrammingElectricCommandContentV1 { Measures = new List<MdmReadingMeasureType>() { MdmReadingMeasureType.Tot_EnActive_Wit }, StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(10) },
                        Kind = new List<MdmMeasurementReprogrammingKind>() { MdmMeasurementReprogrammingKind.DailyClosure, MdmMeasurementReprogrammingKind.LoadProfile },
                        LoadProfileReprogramming = new LoadProfileReprogrammingElectricCommandContentV1 { Measures = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import }, StartDate = DateTime.Now.AddDays(1), EndDate = DateTime.Now.AddDays(11) }
                    };

                    var commands = new List<CommandContentV1>();
                    commands.Add(new CommandContentV1() { Code = commandCode, Raw = commandRequestContent.SerializeAsJson(uow.Context) });

                    WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.DeviceReprogramming,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == commandCode);

                    var commandContent = command.Content.DeserializeJson<MeasurementReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(commandRequestContent.Kind.Count() == commandContent.Kind.Count());
                    foreach (var kind in commandRequestContent.Kind)
                        AssertTrue(commandContent.Kind.Contains(kind));


                    AssertTrue(commandRequestContent.LoadProfileReprogramming.Measures.Count() == commandContent.LoadProfileReprogramming.Measures.Count());
                    foreach (var measure in commandRequestContent.LoadProfileReprogramming.Measures)
                        AssertTrue(commandContent.LoadProfileReprogramming.Measures.Contains(measure));

                    AssertTrue(commandRequestContent.DailyClosureReprogramming.Measures.Count() == commandContent.DailyClosureReprogramming.Measures.Count());
                    foreach (var measure in commandRequestContent.DailyClosureReprogramming.Measures)
                        AssertTrue(commandContent.DailyClosureReprogramming.Measures.Contains(measure));

                    Validate(commandRequestContent.LoadProfileReprogramming.StartDate, commandContent.LoadProfileReprogramming.StartDate, true);
                    Validate(commandRequestContent.LoadProfileReprogramming.EndDate, commandContent.LoadProfileReprogramming.EndDate, true);
                    Validate(commandRequestContent.DailyClosureReprogramming.StartDate, commandContent.DailyClosureReprogramming.StartDate, true);
                    Validate(commandRequestContent.DailyClosureReprogramming.EndDate, commandContent.DailyClosureReprogramming.EndDate, true);
                    Validate(commandContent.CompanyCode, defaultWoSettings.CompanyCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteDataReadingElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderDataReadingElectricContentV1 requestContent = new WorkOrderDataReadingElectricContentV1
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        Sign = MdmElectricReadingSign.Input,
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.TotalizersReading);

                    var commandContent = command.Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.Sign == commandContent.Sign);
                    AssertTrue(requestContent.BillingPeriod == commandContent.BillingPeriod);
                    AssertTrue(requestContent.Criteria == commandContent.Criteria);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteDeviceReprogrammingElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    DeviceReprogrammingElectricCommandContentV1 commandRequestContent = new DeviceReprogrammingElectricCommandContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Configuration,
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        SupplyStatus = MdmSupplyStatus.Disconnected,
                        ReductionFactor = 0,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Activated,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };

                    var commands = new List<CommandContentV1>();
                    commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceReprogramming, Raw = commandRequestContent.SerializeAsJson(uow.Context) });

                    WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.DeviceReprogramming,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.DeviceReprogramming);

                    var commandContent = command.Content.DeserializeJson<DeviceReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(commandRequestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(commandRequestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(commandRequestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(commandRequestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(commandRequestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(commandRequestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(commandRequestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(commandRequestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(commandRequestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(commandRequestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(commandRequestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(commandRequestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(commandRequestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(commandRequestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && commandRequestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && commandRequestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(commandRequestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(commandRequestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(commandRequestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandRequestContent.ReductionFactor == commandContent.ReductionFactor);
                    AssertTrue(commandRequestContent.SupplyStatus == commandContent.SupplyStatus);
                    AssertTrue(commandRequestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(commandRequestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(commandRequestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(commandRequestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(commandRequestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(commandRequestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(commandRequestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(commandRequestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(commandRequestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(commandRequestContent.Tsen == commandContent.Tsen);
                    AssertTrue(commandRequestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && commandRequestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && commandRequestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(commandRequestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && commandRequestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && commandRequestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(commandRequestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(commandRequestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(commandRequestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(commandRequestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(commandRequestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    commandRequestContent.PegiCode = null;
                    commandRequestContent.TariffCode = null;
                    commandRequestContent.CalendarCode = null;
                    commandRequestContent.BillingStartDate = null;
                    commandRequestContent.BillingPeriodicity = null;
                    commandRequestContent.LoadProfileSamplingFrequency = null;
                    commandRequestContent.SupplyStartDate = null;
                    commandRequestContent.SupplyEndDate = null;

                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<DeviceReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    commandRequestContent.TariffCode = null;
                    commandRequestContent.TariffConfigurations = null;
                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteDeviceDisplayLanguageReprogrammingElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    DeviceDisplayLanguageReprogrammingElectricCommandContentV1 commandRequestContent = new DeviceDisplayLanguageReprogrammingElectricCommandContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        SupplyStatus = MdmSupplyStatus.Disconnected,
                        ReductionFactor = 0,
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Configuration,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };

                    var commands = new List<CommandContentV1>();
                    commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceDisplayLanguageReprogramming, Raw = commandRequestContent.SerializeAsJson(uow.Context) });

                    WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.DeviceReprogramming,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.DeviceDisplayLanguageReprogramming);

                    var commandContent = command.Content.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(commandRequestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(commandRequestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(commandRequestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(commandRequestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(commandRequestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(commandRequestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(commandRequestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(commandRequestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(commandRequestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(commandRequestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(commandRequestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(commandRequestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(commandRequestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(commandRequestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && commandRequestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && commandRequestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(commandRequestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(commandRequestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(commandRequestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandRequestContent.ReductionFactor == commandContent.ReductionFactor);
                    AssertTrue(commandRequestContent.SupplyStatus == commandContent.SupplyStatus);
                    AssertTrue(commandRequestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(commandRequestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(commandRequestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(commandRequestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(commandRequestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(commandRequestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(commandRequestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(commandRequestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(commandRequestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(commandRequestContent.Tsen == commandContent.Tsen);
                    AssertTrue(commandRequestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && commandRequestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && commandRequestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(commandRequestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && commandRequestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && commandRequestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(commandRequestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(commandRequestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(commandRequestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(commandRequestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(commandRequestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    commandRequestContent.PegiCode = null;
                    commandRequestContent.TariffCode = null;
                    commandRequestContent.CalendarCode = null;
                    commandRequestContent.BillingStartDate = null;
                    commandRequestContent.BillingPeriodicity = null;
                    commandRequestContent.LoadProfileSamplingFrequency = null;
                    commandRequestContent.SupplyStartDate = null;
                    commandRequestContent.SupplyEndDate = null;

                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    commandRequestContent.TariffCode = null;
                    commandRequestContent.TariffConfigurations = null;
                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteDeviceDisplayReprogrammingElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    DeviceDisplayReprogrammingElectricCommandContentV1 commandRequestContent = new DeviceDisplayReprogrammingElectricCommandContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        SupplyStatus = MdmSupplyStatus.Disconnected,
                        ReductionFactor = 0,
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Configuration,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };

                    var commands = new List<CommandContentV1>();
                    commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceDisplayReprogramming, Raw = commandRequestContent.SerializeAsJson(uow.Context) });

                    WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.DeviceReprogramming,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.DeviceDisplayReprogramming);

                    var commandContent = command.Content.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(commandRequestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(commandRequestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(commandRequestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(commandRequestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(commandRequestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(commandRequestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(commandRequestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(commandRequestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(commandRequestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(commandRequestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(commandRequestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(commandRequestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(commandRequestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(commandRequestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && commandRequestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && commandRequestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(commandRequestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(commandRequestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(commandRequestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandRequestContent.ReductionFactor == commandContent.ReductionFactor);
                    AssertTrue(commandRequestContent.SupplyStatus == commandContent.SupplyStatus);
                    AssertTrue(commandRequestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(commandRequestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(commandRequestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(commandRequestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(commandRequestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(commandRequestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(commandRequestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(commandRequestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(commandRequestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(commandRequestContent.Tsen == commandContent.Tsen);
                    AssertTrue(commandRequestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && commandRequestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && commandRequestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(commandRequestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && commandRequestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && commandRequestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(commandRequestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(commandRequestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(commandRequestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(commandRequestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(commandRequestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    commandRequestContent.PegiCode = null;
                    commandRequestContent.TariffCode = null;
                    commandRequestContent.CalendarCode = null;
                    commandRequestContent.BillingStartDate = null;
                    commandRequestContent.BillingPeriodicity = null;
                    commandRequestContent.LoadProfileSamplingFrequency = null;
                    commandRequestContent.SupplyStartDate = null;
                    commandRequestContent.SupplyEndDate = null;

                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    commandRequestContent.TariffCode = null;
                    commandRequestContent.TariffConfigurations = null;
                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteTariffReprogrammingElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    var commandRequestContent = new TariffReprogrammingElectricCommandContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        SupplyStatus = MdmSupplyStatus.Disconnected,
                        ReductionFactor = 0,
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Configuration,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };

                    var commands = new List<CommandContentV1>();
                    commands.Add(new CommandContentV1() { Code = MdmCommandCode.TariffReprogramming, Raw = commandRequestContent.SerializeAsJson(uow.Context) });

                    WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.DeviceReprogramming,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.TariffReprogramming);

                    var commandContent = command.Content.DeserializeJson<TariffReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(commandRequestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(commandRequestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(commandRequestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(commandRequestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(commandRequestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(commandRequestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(commandRequestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(commandRequestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(commandRequestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(commandRequestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(commandRequestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(commandRequestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(commandRequestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(commandRequestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && commandRequestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && commandRequestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(commandRequestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(commandRequestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(commandRequestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandRequestContent.ReductionFactor == commandContent.ReductionFactor);
                    AssertTrue(commandRequestContent.SupplyStatus == commandContent.SupplyStatus);
                    AssertTrue(commandRequestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(commandRequestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(commandRequestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(commandRequestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(commandRequestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && commandRequestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(commandRequestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(commandRequestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(commandRequestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(commandRequestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(commandRequestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(commandRequestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(commandRequestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(commandRequestContent.Tsen == commandContent.Tsen);
                    AssertTrue(commandRequestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && commandRequestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && commandRequestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(commandRequestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && commandRequestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && commandRequestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(commandRequestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(commandRequestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(commandRequestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertTrue(commandRequestContent.TariffConfigurations.Equivalent(commandContent.TariffConfigurations));
                    AssertTrue(commandRequestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    commandRequestContent.PegiCode = null;
                    commandRequestContent.TariffCode = null;
                    commandRequestContent.CalendarCode = null;
                    commandRequestContent.BillingStartDate = null;
                    commandRequestContent.BillingPeriodicity = null;
                    commandRequestContent.LoadProfileSamplingFrequency = null;
                    commandRequestContent.SupplyStartDate = null;
                    commandRequestContent.SupplyEndDate = null;

                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<TariffReprogrammingElectricCommandContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());

                    commandRequestContent.TariffCode = null;
                    commandRequestContent.TariffConfigurations = null;
                    commands.ElementAt(0).Raw = commandRequestContent.SerializeAsJson(uow.Context);

                    requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
                    {
                        Commands = commands
                    };

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteSupplyActivationElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderSupplyActivationElectricContentV1 requestContent = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Configuration,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.SupplyActivation,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.SupplyActivation);

                    var commandContent = command.Content.DeserializeJson<WorkOrderSupplyActivationElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(requestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(requestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(requestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(requestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(requestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(requestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(requestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(requestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(requestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(requestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(requestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(requestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(requestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && requestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && requestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(requestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(requestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(requestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandContent.ReductionFactor == 100);
                    AssertTrue(commandContent.SupplyStatus == MdmSupplyStatus.Activated);
                    AssertTrue(requestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(requestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(requestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(requestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(requestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(requestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(requestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(requestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && requestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && requestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(requestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(requestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(requestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(requestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(requestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(requestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(requestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(requestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(requestContent.Tsen == commandContent.Tsen);
                    AssertTrue(requestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && requestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && requestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(requestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && requestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && requestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(requestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(requestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(requestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(requestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(requestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    requestContent.PegiCode = null;
                    requestContent.TariffCode = null;
                    requestContent.CalendarCode = null;
                    requestContent.BillingStartDate = null;
                    requestContent.BillingPeriodicity = null;
                    requestContent.LoadProfileSamplingFrequency = null;
                    requestContent.SupplyStartDate = null;
                    requestContent.SupplyEndDate = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<WorkOrderSupplyActivationElectricContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    requestContent.TariffCode = null;
                    requestContent.TariffConfigurations = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteSupplyActivationPostArrearageElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderSupplyActivationPostArrearageElectricContentV1 requestContent = new WorkOrderSupplyActivationPostArrearageElectricContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Configuration,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.SupplyActivationPostArrearage,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.SupplyActivationPostArrearage);

                    var commandContent = command.Content.DeserializeJson<WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(requestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(requestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(requestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(requestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(requestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(requestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(requestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(requestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(requestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(requestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(requestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(requestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(requestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && requestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && requestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(requestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(requestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(requestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandContent.ReductionFactor == 100);
                    AssertTrue(commandContent.SupplyStatus == MdmSupplyStatus.Activated);
                    AssertTrue(requestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(requestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(requestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(requestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(requestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(requestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(requestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(requestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && requestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && requestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(requestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(requestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(requestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(requestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(requestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(requestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(requestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(requestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(requestContent.Tsen == commandContent.Tsen);
                    AssertTrue(requestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && requestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && requestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(requestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && requestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && requestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(requestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(requestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(requestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(requestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(requestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    requestContent.PegiCode = null;
                    requestContent.TariffCode = null;
                    requestContent.CalendarCode = null;
                    requestContent.BillingStartDate = null;
                    requestContent.BillingPeriodicity = null;
                    requestContent.LoadProfileSamplingFrequency = null;
                    requestContent.SupplyStartDate = null;
                    requestContent.SupplyEndDate = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    requestContent.TariffCode = null;
                    requestContent.TariffConfigurations = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteSupplyDisconnectionElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderSupplyDisconnectionElectricContentV1 requestContent = new WorkOrderSupplyDisconnectionElectricContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Activated,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.SupplyDisconnection,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.SupplyDisconnection);

                    var commandContent = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(requestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(requestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(requestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(requestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(requestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(requestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(requestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(requestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(requestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(requestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(requestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(requestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(requestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && requestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && requestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(requestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(requestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(requestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandContent.ReductionFactor == 0);
                    AssertTrue(commandContent.SupplyStatus == MdmSupplyStatus.Disconnected);
                    AssertTrue(requestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(requestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(requestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(requestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(requestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(requestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(requestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(requestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && requestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && requestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(requestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(requestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(requestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(requestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(requestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(requestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(requestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(requestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(requestContent.Tsen == commandContent.Tsen);
                    AssertTrue(requestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && requestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && requestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(requestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && requestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && requestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(requestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(requestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(requestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(requestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(requestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    requestContent.PegiCode = null;
                    requestContent.TariffCode = null;
                    requestContent.CalendarCode = null;
                    requestContent.BillingStartDate = null;
                    requestContent.BillingPeriodicity = null;
                    requestContent.LoadProfileSamplingFrequency = null;
                    requestContent.SupplyStartDate = null;
                    requestContent.SupplyEndDate = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    requestContent.TariffCode = null;
                    requestContent.TariffConfigurations = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteSupplyDisconnectionForArrearageElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderSupplyDisconnectionForArrearageElectricContentV1 requestContent = new WorkOrderSupplyDisconnectionForArrearageElectricContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Activated,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.SupplyDisconnectionForArrearage,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.SupplyDisconnectionForArrearage);

                    var commandContent = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(requestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(requestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(requestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(requestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(requestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(requestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(requestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(requestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(requestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(requestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(requestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(requestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(requestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && requestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && requestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(requestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(requestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(requestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(commandContent.ReductionFactor == 0);
                    AssertTrue(commandContent.SupplyStatus == MdmSupplyStatus.Disconnected);
                    AssertTrue(requestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(requestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(requestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(requestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(requestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(requestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(requestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(requestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && requestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && requestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(requestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(requestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(requestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(requestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(requestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(requestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(requestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(requestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(requestContent.Tsen == commandContent.Tsen);
                    AssertTrue(requestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && requestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && requestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(requestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && requestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && requestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(requestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(requestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(requestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(requestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(requestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    requestContent.PegiCode = null;
                    requestContent.TariffCode = null;
                    requestContent.CalendarCode = null;
                    requestContent.BillingStartDate = null;
                    requestContent.BillingPeriodicity = null;
                    requestContent.LoadProfileSamplingFrequency = null;
                    requestContent.SupplyStartDate = null;
                    requestContent.SupplyEndDate = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.BillingStartDate.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    requestContent.TariffCode = null;
                    requestContent.TariffConfigurations = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_BuildDefaultRemoteSupplyReductionForArrearageElectricCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var device = SampleDto.BuildSampleDeviceMainInfoV1(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow.Context);
                    var supplyPoint = SampleDto.BuildSampleSupplyPointMainInfoV1(uow.Context, MdmServiceKind.Electric);
                    var defaultWoSettings = SampleStorage.BuildSampleDefaultWorkOrderCommandSettings();

                    WorkOrderSupplyReductionForArrearageElectricContentV1 requestContent = new WorkOrderSupplyReductionForArrearageElectricContentV1
                    {
                        AvailablePowerT1 = 1000,
                        AvailablePowerT2 = 2000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 4000,
                        AvailablePowerT5 = 5000,
                        AvailablePowerT6 = 6000,
                        BidirectionalSupply = true,
                        BillingStartDate = DateTime.Now,
                        BillingPeriodicity = 1,
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 1000,
                        EngagedPowerT2 = 2000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 4000,
                        EngagedPowerT5 = 5000,
                        EngagedPowerT6 = 6000,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                        PegiCode = "1234",
                        DeviceDisplayCode = "DISP",
                        DeviceDisplayTraderDescription = "TRADER",
                        CalendarCode = "cal",
                        DeviceDisplayCustomerCode = "ccode",
                        DeviceDisplayCustomMessages = new string[] { "msg1", "msg2" }.ToList(),
                        DeviceDisplayLanguage = MdmDeviceLanguage.es_ES,
                        DeviceDisplaySupplyContractStartDate = new DateTime(2020, 8, 25),
                        DeviceDisplayTraderPhoneNumber = "3424233",
                        TariffCode = "tarif",
                        LoadProfileSamplingFrequency = 30,
                        MaximumProducedPower = 5000,
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        Tsen = 255,
                        SupplyStartDate = DateTime.Today.AddDays(1),
                        SupplyEndDate = DateTime.Today.AddDays(10),
                        ReductionFactor = 15,
                        CurrentBidirectionalSupply = true,
                        CurrentSupplyStatus = MdmSupplyStatus.Activated,
                        DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        AlternativeSupplyPointCode = "ALTSUPCODE",
                    };
                    string raw = requestContent.SerializeAsJson(uow.Context);

                    InternalWorkOrderV1 wo = new InternalWorkOrderV1()
                    {
                        Code = MdmWorkOrderCode.SupplyReductionForArrearage,
                        Company = new CompanyMainInfoV1() { Id = SampleDto.BuildSampleCompanyMainInfoV1(uow.Context).Id },
                        DeviceId = device.Id,
                        DeviceSerialNumber = device.SerialNumber,
                        DueDate = DateTime.Now.AddDays(10),
                        ErpCode = MdmErpCode.TerranovaWorkForce,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        Service = MdmServiceKind.Electric,
                        StartDate = DateTime.Now,
                        SupplyPointCode = supplyPoint.Code,
                        SupplyPointId = supplyPoint.Id,
                        ExternalContent = new WorkOrderExternalContentV1() { Request = new WorkOrderRequestV1() { Content = new WorkOrderContentV1() { Raw = raw } } }
                    };

                    var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);

                    AssertTrue(defaultCommands.Count == 1);

                    var command = defaultCommands.First();

                    AssertTrue(command.Code == MdmCommandCode.SupplyReductionForArrearage);

                    var commandContent = command.Content.DeserializeJson<WorkOrderSupplyReductionForArrearageElectricContentExtendedV1>(uow.Context);

                    AssertTrue(requestContent.AvailablePowerT1 == commandContent.AvailablePowerT1);
                    AssertTrue(requestContent.AvailablePowerT2 == commandContent.AvailablePowerT2);
                    AssertTrue(requestContent.AvailablePowerT3 == commandContent.AvailablePowerT3);
                    AssertTrue(requestContent.AvailablePowerT4 == commandContent.AvailablePowerT4);
                    AssertTrue(requestContent.AvailablePowerT5 == commandContent.AvailablePowerT5);
                    AssertTrue(requestContent.AvailablePowerT6 == commandContent.AvailablePowerT6);
                    AssertTrue(requestContent.EngagedPowerT1 == commandContent.EngagedPowerT1);
                    AssertTrue(requestContent.EngagedPowerT2 == commandContent.EngagedPowerT2);
                    AssertTrue(requestContent.EngagedPowerT3 == commandContent.EngagedPowerT3);
                    AssertTrue(requestContent.EngagedPowerT4 == commandContent.EngagedPowerT4);
                    AssertTrue(requestContent.EngagedPowerT5 == commandContent.EngagedPowerT5);
                    AssertTrue(requestContent.EngagedPowerT6 == commandContent.EngagedPowerT6);
                    AssertTrue(requestContent.BidirectionalSupply == commandContent.BidirectionalSupply);
                    AssertTrue(requestContent.BillingStartDate.Value.Year == commandContent.BillingStartDate.Value.Year && requestContent.BillingStartDate.Value.Month == commandContent.BillingStartDate.Value.Month && requestContent.BillingStartDate.Value.Day == commandContent.BillingStartDate.Value.Day);
                    AssertTrue(requestContent.BillingPeriodicity == commandContent.BillingPeriodicity);
                    AssertTrue(requestContent.DisconnectableSupply == commandContent.DisconnectableSupply);
                    AssertTrue(requestContent.PegiCode == commandContent.PegiCode);
                    AssertTrue(requestContent.ReductionFactor == commandContent.ReductionFactor);
                    AssertTrue(commandContent.SupplyStatus == MdmSupplyStatus.Activated);
                    AssertTrue(requestContent.ExecutionStrategyCode == commandContent.ExecutionStrategyCode);
                    AssertTrue(requestContent.DeviceDisplayCode == commandContent.DeviceDisplayCode);
                    AssertTrue(requestContent.DeviceDisplayTraderDescription == commandContent.DeviceDisplayTraderDescription);
                    AssertTrue(requestContent.CalendarCode == commandContent.CalendarCode);
                    AssertTrue(requestContent.DeviceDisplayCustomerCode == commandContent.DeviceDisplayCustomerCode);
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(0) == commandContent.DeviceDisplayCustomMessages.ElementAt(0));
                    AssertTrue(requestContent.DeviceDisplayCustomMessages.ElementAt(1) == commandContent.DeviceDisplayCustomMessages.ElementAt(1));
                    AssertTrue(requestContent.DeviceDisplayLanguage == commandContent.DeviceDisplayLanguage);
                    AssertTrue(requestContent.TariffCode == commandContent.TariffCode);
                    AssertTrue(requestContent.DeviceDisplaySupplyContractStartDate.Value.Year == commandContent.DeviceDisplaySupplyContractStartDate.Value.Year && requestContent.DeviceDisplaySupplyContractStartDate.Value.Month == commandContent.DeviceDisplaySupplyContractStartDate.Value.Month && requestContent.DeviceDisplaySupplyContractStartDate.Value.Day == commandContent.DeviceDisplaySupplyContractStartDate.Value.Day);
                    AssertTrue(requestContent.DeviceDisplayTraderPhoneNumber == commandContent.DeviceDisplayTraderPhoneNumber);
                    AssertTrue(requestContent.LoadProfileSamplingFrequency == commandContent.LoadProfileSamplingFrequency);
                    AssertTrue(requestContent.MaximumProducedPower == commandContent.MaximumProducedPower);
                    AssertTrue(requestContent.PrimaryElementRatioTransformer == commandContent.PrimaryElementRatioTransformer);
                    AssertTrue(requestContent.SecondaryElementRatioTransformer == commandContent.SecondaryElementRatioTransformer);
                    AssertTrue(requestContent.ReadingDay == commandContent.ReadingDay);
                    AssertTrue(requestContent.ReadingMonth == commandContent.ReadingMonth);
                    AssertTrue(requestContent.ReadingRecurrence == commandContent.ReadingRecurrence);
                    AssertTrue(requestContent.Tsen == commandContent.Tsen);
                    AssertTrue(requestContent.SupplyStartDate.Value.Year == commandContent.SupplyStartDate.Value.Year && requestContent.SupplyStartDate.Value.Month == commandContent.SupplyStartDate.Value.Month && requestContent.SupplyStartDate.Value.Day == commandContent.SupplyStartDate.Value.Day);
                    AssertTrue(requestContent.SupplyEndDate.Value.Year == commandContent.SupplyEndDate.Value.Year && requestContent.SupplyEndDate.Value.Month == commandContent.SupplyEndDate.Value.Month && requestContent.SupplyEndDate.Value.Day == commandContent.SupplyEndDate.Value.Day);
                    AssertTrue(requestContent.CurrentBidirectionalSupply == commandContent.CurrentBidirectionalSupply);
                    AssertTrue(requestContent.CurrentSupplyStatus == commandContent.CurrentSupplyStatus);
                    AssertTrue(requestContent.DeviceDisplayMessageMode == commandContent.DeviceDisplayMessageMode);
                    AssertObjectsEqual(requestContent.TariffConfigurations, commandContent.TariffConfigurations);
                    AssertTrue(requestContent.AlternativeSupplyPointCode == commandContent.AlternativeSupplyPointCode);

                    requestContent.PegiCode = null;
                    requestContent.TariffCode = null;
                    requestContent.CalendarCode = null;
                    requestContent.BillingStartDate = null;
                    requestContent.BillingPeriodicity = null;
                    requestContent.LoadProfileSamplingFrequency = null;
                    requestContent.SupplyStartDate = null;
                    requestContent.SupplyEndDate = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, defaultWoSettings);
                    command = defaultCommands.First();
                    commandContent = command.Content.DeserializeJson<WorkOrderSupplyReductionForArrearageElectricContentExtendedV1>(uow.Context);

                    AssertTrue(!commandContent.CompanyCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.CalendarCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.TariffCode.IsNullOrWhiteSpace());
                    AssertTrue(!commandContent.PegiCode.IsNullOrWhiteSpace());
                    AssertTrue(commandContent.BillingPeriodicity.HasValue);
                    AssertTrue(commandContent.LoadProfileSamplingFrequency.HasValue);
                    AssertTrue(commandContent.SupplyStartDate.HasValue);
                    AssertTrue(commandContent.SupplyEndDate.HasValue);

                    requestContent.TariffCode = null;
                    requestContent.TariffConfigurations = null;

                    raw = requestContent.SerializeAsJson(uow.Context);
                    wo.ExternalContent.Request.Content.Raw = raw;

                    ValidateCurrentSupplyPointTariffConfigurationsSetting(uow.Context, workOrderService, wo);

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> MarkAndBuildGroupedSendStrategyWorkOrderCommandsDataSet()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.EnelTwoBeat, CancellationToken.None };
        }

        [Theory(), MemberData(nameof(MarkAndBuildGroupedSendStrategyWorkOrderCommandsDataSet))]
        public async Task WorkOrderService_MarkAndBuildGroupedSendStrategyWorkOrderCommandsAsync(MdmHesPluginKind pluginKind, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = pluginKind;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup3 = new WorkOrderEnvironmentSetup();
                    woSetup3.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012803", "IT017E90000003", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup4 = new WorkOrderEnvironmentSetup();
                    woSetup4.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012804", "IT017E90000004", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup5 = new WorkOrderEnvironmentSetup();
                    woSetup5.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012805", "IT017E90000005", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    string requestWorkOrderCode = MdmWorkOrderCode.DataReading;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";
                    string requestExternalId2 = "CA2";

                    var requestContent1 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                    };

                    var requestContent2 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                        Sign = MdmElectricReadingSign.Input
                    };

                    var request1 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code},
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = woSetup3.Device.SerialNumber, SupplyPointCode = woSetup3.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var request2 = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent2.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId2,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ4", DeviceSerialNumber = woSetup4.Device.SerialNumber, SupplyPointCode = woSetup4.SupplyPoint.Code},
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ5", DeviceSerialNumber = woSetup5.Device.SerialNumber, SupplyPointCode = woSetup5.SupplyPoint.Code }
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request1);
                    result = serviceWo.EnqueueForMassiveExternalApi(request2);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    var groupedMarkedCommands = new List<QueueCommandV1>();

                    switch (pluginKind)
                    {
                        case MdmHesPluginKind.Atlantica:
                            groupedMarkedCommands = serviceWo.MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(pluginKind, 0);
                            break;

                        case MdmHesPluginKind.EnelTwoBeat:
                            groupedMarkedCommands = serviceWo.MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(0);
                            break;

                        default:
                            break;
                    }

                    Assert.Equal(2, groupedMarkedCommands.Count);
                    Assert.Equal(3, groupedMarkedCommands.Where(x => x.LinkedCommands.Exists(y => y.WorkOrder.RequestId.Equals("REQ1"))).FirstOrDefault().LinkedCommands.Count);
                    Assert.Equal(2, groupedMarkedCommands.Where(x => x.LinkedCommands.Exists(y => y.WorkOrder.RequestId.Equals("REQ4"))).FirstOrDefault().LinkedCommands.Count);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private void ValidateCurrentSupplyPointTariffConfigurationsSetting(ITrnContext context, IWorkOrderV1Service workOrderService, InternalWorkOrderV1 wo)
        {
            string idn = TrnModelKey.FromId<SINFOKEY>(wo.Company.Id, context.Encryptor).IDN;

            var supplyPointConfiguration = SampleStorage.BuildSampleWeekTariffConfigurationV1(true, true, true);

            CleanUpDbTables(workOrderService.UnitOfWork, "M_IUTD", "UTE");

            var ute = SampleORM.BuildSampleUTE(wo.Service, context, idn, wo.SupplyPointCode);
            ute = UTEDB.Create(ute, workOrderService.UnitOfWork);

            var iutd = SampleORM.BuildSampleTariffConfigurationsM_IUTD(DateTime.Today, context, ute.IDN, ute.KUT, SampleORM.SampleKSE, supplyPointConfiguration);
            M_IUTDDB.Create(iutd, workOrderService.UnitOfWork);

            var defaultCommands = workOrderService.BuildDefaultWorkOrderCommands(wo, new DefaultWorkOrderCommandSettingsV1());
            var command = defaultCommands.First();

            var tariffContent = command.Content.DeserializeJson<WeekTariffConfigurationV1>(context);

            AssertObjectsEqual(supplyPointConfiguration, tariffContent);
        }

        public static IEnumerable<object[]> GetDeviceDataReadingRemoteOrHesFlowWorkOrderResultDataSet()
        {
            yield return new object[] { true, true, CancellationToken.None };
            yield return new object[] { false, true, CancellationToken.None };

            yield return new object[] { true, false, CancellationToken.None };
            yield return new object[] { false, false, CancellationToken.None };
        }

        private void ValidateNotNullFinalTariffConfiguration(IWorkOrderV1UnitOfWork uow, WorkOrderRequestV1 sampleRequest, bool cmoResult, string tariffCode, List<DayTariffConfigurationV1> tariffConf)
        {
            var storedTariffConfiguration = uow.SupplyPointInformations.Load(sampleRequest.Service.Value, sampleRequest.SupplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);
            IWeekTariffConfigurationV1 storedWeekConfiguration = storedTariffConfiguration;

            if (cmoResult)
                AssertTrue(storedWeekConfiguration.IsEquivalent(new WeekTariffConfigurationV1 { TariffCode = tariffCode, TariffConfigurations = tariffConf }));
            else
                AssertTrue(storedTariffConfiguration == null);

            var ededItems = GetEdedItems(uow);
            if (cmoResult)
                AssertTrue(ededItems.Count() == 1);
            else
                AssertTrue(ededItems.Count() == 0);
        }

        [Theory, MemberData(nameof(GetDeviceDataReadingRemoteOrHesFlowWorkOrderResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteDeviceDataReadingWorkOrderForInstantaneousReadingWithEnelTBAsync(bool cmoResult, bool useTariffConfig, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    string tariffCodeForRequest = null;
                    List<DayTariffConfigurationV1> tariffConfigurationsForRequest = null;

                    if (useTariffConfig)
                    {
                        tariffCodeForRequest = "TAR1";
                        var confForRequest = new List<TariffConfigurationV1>();
                        confForRequest.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
                        confForRequest.Add(new TariffConfigurationV1 { Code = "2", EndTime = new TimeSpan(23, 59, 59) });

                        tariffConfigurationsForRequest = new List<DayTariffConfigurationV1>();
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Sunday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Holiday, Configurations = confForRequest });
                    }

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .DeviceDataReadingTotalizersElectricService(MdmDeviceDataReadingTotalizersKind.Instantaneous, null, tariffCodeForRequest, tariffConfigurationsForRequest);

                    var request = sampleRequest.Value;

                    request.DueDate = DateTime.Today.AddDays(3);
                    request.ErpCode = MdmErpCode.TerranovaWorkForce;
                    request.ExternalCompanyCode = setupIdnex;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, request, cmoResult, setupIdn, setupIdnex, cancellationToken);

                    ValidateNotNullFinalTariffConfiguration(uow, request, cmoResult, tariffCodeForRequest, tariffConfigurationsForRequest);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }


        [Theory, MemberData(nameof(GetDeviceDataReadingRemoteOrHesFlowWorkOrderResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceRemoteDeviceDataReadingWorkOrderForLastBillingReadingWithEnelTBAsync(bool cmoResult, bool useTariffConfig, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    string tariffCodeForRequest = null;
                    List<DayTariffConfigurationV1> tariffConfigurationsForRequest = null;

                    if (useTariffConfig)
                    {
                        tariffCodeForRequest = "TAR1";
                        var confForRequest = new List<TariffConfigurationV1>();
                        confForRequest.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
                        confForRequest.Add(new TariffConfigurationV1 { Code = "2", EndTime = new TimeSpan(23, 59, 59) });

                        tariffConfigurationsForRequest = new List<DayTariffConfigurationV1>();
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Sunday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Holiday, Configurations = confForRequest });
                    }

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .DeviceDataReadingTotalizersElectricService(MdmDeviceDataReadingTotalizersKind.LastBillingPeriod, null, tariffCodeForRequest, tariffConfigurationsForRequest);

                    var request = sampleRequest.Value;

                    request.DueDate = DateTime.Today.AddDays(3);
                    request.ErpCode = MdmErpCode.TerranovaWorkForce;
                    request.ExternalCompanyCode = setupIdnex;

                    await TerranovaWorkForceRemoteEnelTBCMOWorkOrderWorkFlowAsync(uowQueues, sendQueue, uow, request, cmoResult, setupIdn, setupIdnex, cancellationToken);

                    ValidateNotNullFinalTariffConfiguration(uow, request, cmoResult, tariffCodeForRequest, tariffConfigurationsForRequest);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }


        #region Skip

        [Theory(Skip = "For debug use ONLY!", DisplayName = "Creazione Processo di tipo Configurazione finestra di chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DebugTammOutboundCallingSlotsConfigurationWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_CMD", "M_PROCLOG", "M_IUTD", "M_PLG", "M_PLGMSE", "M_MSEEX");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = "0AF";
                    string setupIdnex = "0AF";
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var sinfo = SampleORM.BuildSampleSINFO(setupIdn, $"Company {setupIdn}", setupIdn);
                    sinfo = SampleORM.CreateSampleSINFO(uow, sinfo);

                    var mse = SampleORM.BuildSampleMSE(setupService, uow.Context, sinfo.IDN, "08837344");
                    mse.IDTLT = "08837344";
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var mplg = SampleORM.BuildSampleM_PLG(setupPlugin, "http://172.31.60.68:8731/SACService/", "http://172.31.60.67/TexnoparkWSFake/WSImplService.svc", uow.Context, sinfo.IDN, true);
                    mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, mse.CODMSE, "123456789", setupMmuDmon, setupDmof, setupPlugin, sinfo, mplg, "EMH", mse);

                    SINFO setupSinfo = woSetup.Sinfo;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;
                    var setupUTE = woSetup.Ute;
                    var setupDevice = woSetup.Device;

                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.Tamm;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    var content = new WorkOrderOutboundCallingSlotsConfigurationElectricContentV1()
                    {
                        StartTime = 10,
                        EndTime = 12,
                        AttemptCallWindow = 1,
                        InterruptWindow = 0,
                    };
                    WebWorkOrderRequestV1 request = WorkOrders
                                    .WebRequest(MdmServiceKind.Electric, woSetup.SupplyPoint.Id, woSetup.SupplyPoint.Code, woSetup.Device.Id, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .OutboundCallingSlotsConfigurationForElectricService(content);

                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.CompanyId = setupCompany.Id;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;
                    request.CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForWebApi(request, true);
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    //Creazione comando
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                                    .ConfigureAwait(false);

                    //Invio comando
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.OutboundCallingSlotsConfiguration);


                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        var inProgressWo = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(inProgressWo.Count() == 1);
                        return inProgressWo.First();
                    };
                    var wo = loadWorkOrder();

                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                    var current = M_IUTDDB.LoadCurrent(setupUTE.IDN, setupUTE.KUT, MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration, uow);
                    var data = SupplyPointRawDataV1MappingHelper.ExtractOutboundCallingSlotsConfigurationFromRawInfo(current.VAL, uow.Context);
                    AssertObjectsEqual(data, content);
                    AssertTrue(current.TSRC == MdmDataSourceKind.Assumed);
                    AssertTrue(current.RSRC == MdmExternalDataSource.Hes);
                    AssertTrue(current.CODE == MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration);

                    var mprockey = TrnModelKey.FromId<M_PROCKEY>(wo.Id, uow.Encryptor);
                    var cmds = M_PROCDDB.SearchForWorkOrder(mprockey, 0, uow);

                    var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var logs = repoWorkOrderLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = wo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    inTransaction.Cancel = true;
                }).ConfigureAwait(false);
            }
        }

        #endregion
    }
}
