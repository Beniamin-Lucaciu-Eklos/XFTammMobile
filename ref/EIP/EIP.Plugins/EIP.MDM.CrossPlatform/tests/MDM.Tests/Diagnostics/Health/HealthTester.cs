using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCFG;
using Terranova.EIP.Plugin.MDM.Health;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.Diagnostics.Health
{
    [Collection(NonParallelCollection)]
    public class HealthTester : MdmNonParallelTester
    {
        private const int ConfiguredTaskDelaySec = 2;

        [Fact]
        public void NoRunHealthTest()
        {
            string hostId = $"{MdmConstants.AllHostsId}_Test";
            string serviceName = $"{MdmConstants.HealthMdmServiceName}_Test";

            var settingsBuilder = new MdmHealthSettingsBuilder(new MdmHealthSettings())
                                    .HostId(hostId)
                                    .ServiceName(serviceName)
                                    .ServiceVersion(MdmConstants.HealthMdmServiceVersion1);

            var settings = settingsBuilder.Build();

            var healthBuilder = new MdmHealthBuilder(settings);

            using IMdmHealth health = healthBuilder.Build(false);

            var healthStatus = health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.TelemanagementServiceName);
            Assert.False(healthStatus);

            healthStatus = health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.MeasurementsServiceName);
            Assert.False(healthStatus);

            healthStatus = health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.RetiEnergiaConnectorServiceName);
            Assert.False(healthStatus);

            healthStatus = health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.MCDMConnectorServiceName);
            Assert.False(healthStatus);

            healthStatus = health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.EnelTBConnectorServiceName);
            Assert.False(healthStatus);

            healthStatus = health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.AtlanticaConnectorServiceName);
            Assert.False(healthStatus);

            healthStatus = health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.ZeccaConnectorServiceName);
            Assert.False(healthStatus);
        }

        [Theory]
        //[InlineData(true, true)] // the test on Reti Energia needs the communication to be established
        [InlineData(false, false)]
        public async Task HealthFactoryTestAsync(bool testRetiEnergia, bool testUnhealthyAfterRun)
        {
            string hostId = $"{MdmConstants.AllHostsId}_Test";
            string serviceName = $"{MdmConstants.HealthMdmServiceName}_Test";

            var settingsBuilder = new MdmHealthSettingsBuilder(new MdmHealthSettings())
                                    .HostId(hostId)
                                    .ServiceName(serviceName)
                                    .ServiceVersion(MdmConstants.HealthMdmServiceVersion1);

            var settings = settingsBuilder.Build();

            var healthBuilder = new MdmHealthBuilder(settings);

            var cancellationToken = CancellationToken.None;

            using IMdmHealth health = healthBuilder.Build(false);

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    SaveTestVSConfig(uow);

                    health.ForceReloadFromDatabase(uow);

                    await CheckHealth(true, uow, true, true, true);

                    await Task.Delay(1000);

                    await CheckHealth(true, uow, true, true, true);

                    await Task.Delay(1500);

                    await CheckHealth(false, uow, false, false, false);

                    await RunAndCheckTelemanagement(uow, cancellationToken);

                    await RunAndCheckMeasurement(uow, cancellationToken);

                    if (testRetiEnergia)
                        await RunAndCheckRetiEnergia(uow, cancellationToken);

                    await RunAndCheckMcdm(uow, cancellationToken);

                    // NOTE: ENEL TB/Atlantica JMS Receiver and Sender cannot be tested by UT

                    if (testUnhealthyAfterRun)
                    {
                        await Task.Delay(3000);
                        await CheckHealth(false, uow, false, false, false);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        private async Task RunAndCheckMcdm(MdmV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            using var loadProfileUow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(uow);
            await loadProfileUow.QuarterHourLoadProfileV1Service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1, 1, cancellationToken);

            using var readingUow = DependencyResolverV1.GetReadingsV1UnitOfWork(uow);
            await readingUow.ReadingV1Service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1, 1, cancellationToken);

            var healthResult = await new MCDMConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.Equal(Model.Health.HealthStatus.Healthy, healthResult.Status);
        }

        private async Task RunAndCheckRetiEnergia(MdmV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            await uow.RetiEnergia.NotifyWorkOrdersOutcomeToRetiEnergiaAsync(1, 1, cancellationToken);
            await uow.RetiEnergia.NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(1, 1, cancellationToken);
            await uow.RetiEnergia.SendQuarterHourLoadProfileToErpAsync(1, 1, cancellationToken);

            var healthResult = await new RetiEnergiaConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.Equal(Model.Health.HealthStatus.Healthy, healthResult.Status);
        }

        private async Task RunAndCheckMeasurement(MdmV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            using var loadProfileUow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(uow);
            await loadProfileUow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformPrevalidationBaseAsync(1, 1, cancellationToken);

            using var readingUow = DependencyResolverV1.GetReadingsV1UnitOfWork(uow);
            await readingUow.ReadingV1Service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1, 1, cancellationToken);

            var healthResult = await new MeasurementHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.Equal(Model.Health.HealthStatus.Healthy, healthResult.Status);
        }

        private async Task RunAndCheckTelemanagement(MdmV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(1, 1, cancellationToken);
            await uow.Telemanagement.Command.ProcessStandAloneCommandsV1Async(1, 1, cancellationToken);

            var healthResult = await new TelemanagementHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.Equal(Model.Health.HealthStatus.Healthy, healthResult.Status);
        }

        private async Task CheckHealth(bool expected, MdmV1UnitOfWork uow, bool includeEnelCheck, bool includeAtlanticaCheck, bool includeQueueCheck)
        {
            var healthResult = await new TelemanagementHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.True(expected ? healthResult.Status == Model.Health.HealthStatus.Healthy : healthResult.Status == Model.Health.HealthStatus.Unhealthy);

            healthResult = await new MeasurementHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.True(expected ? healthResult.Status == Model.Health.HealthStatus.Healthy : healthResult.Status == Model.Health.HealthStatus.Unhealthy);

            healthResult = await new RetiEnergiaConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.True(expected ? healthResult.Status == Model.Health.HealthStatus.Healthy : healthResult.Status == Model.Health.HealthStatus.Unhealthy);

            healthResult = await new MCDMConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
            Assert.True(expected ? healthResult.Status == Model.Health.HealthStatus.Healthy : healthResult.Status == Model.Health.HealthStatus.Unhealthy);

            if (includeEnelCheck)
            {
                healthResult = await new EnelTBConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
                Assert.True(expected ? healthResult.Status == Model.Health.HealthStatus.Healthy : healthResult.Status == Model.Health.HealthStatus.Unhealthy);
            }

            if (includeAtlanticaCheck)
            {
                healthResult = await new AtlanticaConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
                Assert.True(expected ? healthResult.Status == Model.Health.HealthStatus.Healthy : healthResult.Status == Model.Health.HealthStatus.Unhealthy);
            }

            if (includeQueueCheck)
            {
                var zeccaHealthResult = await new ZeccaConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
                Assert.True(expected ? zeccaHealthResult.Status == Model.Health.HealthStatus.Healthy : zeccaHealthResult.Status == Model.Health.HealthStatus.Unhealthy);

                var ibmHealthResult = await new ZeccaConnectorHealthCheck().CheckHealthAsync(new Model.Health.HealthCheckContext(), CancellationToken.None);
                Assert.True(expected ? ibmHealthResult.Status == Model.Health.HealthStatus.Healthy : ibmHealthResult.Status == Model.Health.HealthStatus.Unhealthy);
            }
        }

        private void SaveTestVSConfig(MdmV1UnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            qb = uow.CreateQueryBuilder();
            qb.Append("UPDATE M_MDMCFG SET DTEN='20200801000000'");
            qb.Execute();

            var vsConfigTelemanagement = new TelemanagementVirtualServiceConfiguration()
            {
                WorkOrdersValidateAndProcessIncomingRequests = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
                CommandsProcessStandAloneCommands = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
            };

            M_MDMCFGDB.Create(new M_MDMCFG()
            {
                PARAM = VirtualServicesKeys.TelemanagementVirtualServiceConfiguration.ServiceName,
                CORE = MdmConstants.AllHostsId,
                DTIN = DateTime.Now.AddHours(-1),
                DTEN = DateTime.MaxValue,
                VALPARAM = vsConfigTelemanagement.SerializeAsJson(uow.Context)
            }, uow);

            var vsConfigMeasurement = new MeasurementsVirtualServiceConfiguration()
            {
                PerformPrevalidationReadingElaborated = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
                QuarterHourLoadProfilesPrevalidation = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
            };

            M_MDMCFGDB.Create(new M_MDMCFG()
            {
                PARAM = VirtualServicesKeys.MeasurementsVirtualServiceConfiguration.ServiceName,
                CORE = MdmConstants.AllHostsId,
                DTIN = DateTime.Now.AddHours(-1),
                DTEN = DateTime.MaxValue,
                VALPARAM = vsConfigMeasurement.SerializeAsJson(uow.Context)
            }, uow);

            var vsConfiRetiEnergia = new RetiEnergiaVirtualServiceConfiguration()
            {
                NotifyStandAloneCommandsOutcomeToErp = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
                WorkOrdersNotifyOutcomeToErp = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
                DataExportSendQuarterHourLoadProfileToErp = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
            };

            M_MDMCFGDB.Create(new M_MDMCFG()
            {
                PARAM = VirtualServicesKeys.RetiEnergiaVirtualServiceConfiguration.ServiceName,
                CORE = MdmConstants.AllHostsId,
                DTIN = DateTime.Now.AddHours(-1),
                DTEN = DateTime.MaxValue,
                VALPARAM = vsConfiRetiEnergia.SerializeAsJson(uow.Context)
            }, uow);

            var vsConfigMcdm = new McdmIntegrationVirtualServiceConfiguration()
            {
                SendQuarterlyHourLoadProfiles = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
                SendToValidationAndReconstructionModule = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
            };

            M_MDMCFGDB.Create(new M_MDMCFG()
            {
                PARAM = VirtualServicesKeys.McdmIntegrationVirtualServiceConfiguration.ServiceName,
                CORE = MdmConstants.AllHostsId,
                DTIN = DateTime.Now.AddHours(-1),
                DTEN = DateTime.MaxValue,
                VALPARAM = vsConfigMcdm.SerializeAsJson(uow.Context)
            }, uow);

            var vsConfigQueue = new QueueVirtualServiceConfiguration()
            {
                QueueProcessing = new TaskVirtualServiceConfiguration()
                {
                    Delay = ConfiguredTaskDelaySec,
                    Enabled = true,
                    MaxItemsPerIteration = 10,
                    MaxIterations = 10
                },
            };

            M_MDMCFGDB.Create(new M_MDMCFG()
            {
                PARAM = QueueVirtualServiceConfiguration.ServiceName,
                CORE = MdmConstants.AllHostsId,
                DTIN = DateTime.Now.AddHours(-1),
                DTEN = DateTime.MaxValue,
                VALPARAM = vsConfigQueue.SerializeAsJson(uow.Context)
            }, uow);

        }
    }
}
