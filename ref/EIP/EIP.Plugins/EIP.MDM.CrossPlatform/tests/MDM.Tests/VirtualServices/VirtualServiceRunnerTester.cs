using Moq.Protected;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Entities;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class VirtualServiceRunnerTester : MdmNonParallelTester
    {
        [Fact]
        public Task TestAlarmsVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<AlarmsVirtualService, AlarmsVirtualServiceConfiguration>();
        }

        [Fact]
        public Task TestAtlanticaMasterfilesCommandsVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<AtlanticaMasterfilesCommandsVirtualService, AtlMasterfilesCommandsVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestZeccaMasterfilesCommandsVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<ZeccaMasterfilesCommandsVirtualService, ZecMasterfilesCommandsVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestIBMMasterfilesCommandsVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<IBMMasterfilesCommandsVirtualService, IBMMasterfilesCommandsVirtualServiceConfiguration>();
        }

        [Fact]
        public Task TestMeasurementsVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<MeasurementsVirtualService, MeasurementsVirtualServiceConfiguration>();
        }

        [Fact]
        public Task TestMasterfilesManagementVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestCDMIntegrationVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<McdmIntegrationVirtualService, McdmIntegrationVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestTerranovaHesIntegrationVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<TerranovaHesIntegrationVirtualService, TerranovaHesIntegrationVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestTerranovaTammIntegrationVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<TerranovaRetiAMMVirtualService, TerranovaRetiAMMVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestDeviceDiagnosticVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestMdmCoreOperationsVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<MdmCoreOperationsVirtualService, MdmCoreOperationsVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestRetiEnergiaVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<RetiEnergiaVirtualService, RetiEnergiaVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestTammMobileVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<TammMobileVirtualService, TammMobileVirtualServiceConfiguration>();
        }
        [Fact]
        public Task TestTelemanagementVirtualServiceRunAsync()
        {
            return GenericTestStartVirtualServiceAsync<TelemanagementVirtualService, TelemanagementVirtualServiceConfiguration>();
        }

        [Theory]
        [InlineData(StandardHesIntegrationConstants.PublishReadingsQueueName, nameof(ZeccaQueueDCServer1Consumer1Service), ZeccaQueueVirtualServiceConstants.QueueDCServer1Consumer1VSName, ZeccaQueueDCServiceBase.ZeccaOperatorDescription, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.PublishCommissioningQueueName, nameof(ZeccaQueueCOMServer1Consumer1Service), ZeccaQueueVirtualServiceConstants.QueueCOMServer1Consumer1VSName, ZeccaQueueCOMServiceBase.ZeccaOperatorDescription, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.PublishLoadProfileQueueName, nameof(ZeccaQueueLPRServer1Consumer1Service), ZeccaQueueVirtualServiceConstants.QueueLPRServer1Consumer1VSName, ZeccaQueueLPRServiceBase.ZeccaOperatorDescription, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.ReadingOrderPublishQueueName, nameof(ZeccaQueueRROServer1Consumer1Service), ZeccaQueueVirtualServiceConstants.QueueRROServer1Consumer1VSName, ZeccaQueueRROServiceBase.ZeccaOperatorDescription, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName, nameof(ZeccaQueueDefaultReceiverServer1Consumer1Service), ZeccaQueueVirtualServiceConstants.QueueDefaultReceiverServer1Consumer1VSName, ZeccaQueueDefaultReceiverServiceBase.ZeccaOperatorDescription, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointRequestQueueName, nameof(ZeccaQueueSender1VirtualService), ZeccaQueueVirtualServiceConstants.QueueSender1VSName, ZeccaQueueSender1VirtualService.ZeccaOperatorDescription, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.PublishReadingsQueueName, nameof(IBMQueueDCServer1Consumer1Service), IBMQueueVirtualServiceConstants.QueueDCServer1Consumer1VSName, IBMQueueDCServiceBase.IBMOperatorDescription, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.PublishCommissioningQueueName, nameof(IBMQueueCOMServer1Consumer1Service), IBMQueueVirtualServiceConstants.QueueCOMServer1Consumer1VSName, IBMQueueCOMServiceBase.IBMOperatorDescription, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.PublishLoadProfileQueueName, nameof(IBMQueueLPRServer1Consumer1Service), IBMQueueVirtualServiceConstants.QueueLPRServer1Consumer1VSName, IBMQueueLPRServiceBase.IBMOperatorDescription, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.ReadingOrderPublishQueueName, nameof(IBMQueueRROServer1Consumer1Service), IBMQueueVirtualServiceConstants.QueueRROServer1Consumer1VSName, IBMQueueRROServiceBase.IBMOperatorDescription, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName, nameof(IBMQueueDefaultReceiverServer1Consumer1Service), IBMQueueVirtualServiceConstants.QueueDefaultReceiverServer1Consumer1VSName, IBMQueueDefaultReceiverServiceBase.IBMOperatorDescription, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointRequestQueueName, nameof(IBMQueueSender1VirtualService), IBMQueueVirtualServiceConstants.QueueSender1VSName, IBMQueueSender1VirtualService.IBMOperatorDescription, MdmHesPluginKind.IBM)]
        public Task TestRabbitMQVirtualServiceRunAsync(string queueName, string virtualServiceClassName, string vsName, string operatorDescription, MdmHesPluginKind hesPluginKind)
        {
            var idn = "Q.E!";
            var descr = "IDN for VS Tests on queues";
            ITrnQueryBuilder qb = null;
            try
            {
                var serverAddress = "amqp://fakeaddr.com";

                // NOTE: Cannot use transaction for this test on VS
                var uow = DependencyResolverV1.GetQueueV1UnitOfWork(TestContext);
                qb = uow.CreateQueryBuilder();
                qb.Append(@"INSERT INTO SINFO (IDN, DNE1) 
                    SELECT @IDN IDN, @DESCR DNE1
                    FROM DUAL
                    WHERE NOT EXISTS(select IDN from SINFO where IDN = @IDN)");
                qb.AddParam("IDN", idn);
                qb.AddParam("DESCR", descr);
                qb.Execute();

                M_PLG mplg = new M_PLG();
                mplg.IDN = idn;
                mplg.KPL = qb.NewId(x => x.Idn(mplg.IDN).Sequence("M_PLG").Size(3));
                var customPars = new InternalHesPluginV1CustomParameters()
                {
                    QueueSystemUsername = "fakeuser",
                    QueueSystemPassword = "fakepwd"
                };
                mplg.CUSPARS = customPars.SerializeAsJson(uow.Context);
                mplg.DPL = "test plugin";
                mplg.TYP = hesPluginKind;
                mplg.URL = serverAddress;
                mplg.EFEAT = $"{queueName},";
                mplg.EPRT = "CEWE|ACTARIS";
                M_PLGDB.Create(mplg, uow);
                
                var taskNameSuffix = $"-{serverAddress}-{queueName}";
             
                return GetVirtualServiceStarter(uow, virtualServiceClassName, taskNameSuffix, vsName, operatorDescription);
            }
            finally
            {
                // NOTE: Cannot use transaction for this test on VS
                if (qb != null)
                {
                    qb.Append("DELETE from SINFO WHERE IDN=@IDN and DNE1=@DESCR");
                    qb.AddParam("IDN", idn);
                    qb.AddParam("DESCR", descr);
                    qb.Execute();

                    qb.Append("DELETE from M_PLG WHERE IDN=@IDN");
                    qb.AddParam("IDN", idn);
                    qb.Execute();
                }
            }
        }

        private async Task GenericTestStartVirtualServiceAsync<T, Tconfiguration>(Action<Moq.Mock<T>, IMdmContext> customMockSetup = null, string taskNameSuffix = null, string virtualServiceName = null, List<string> forcedDisabledTaskSubNames = null) where T : class, IMdmVirtualService<Tconfiguration> where Tconfiguration : IVirtualServiceConfiguration
        {
            var testContext = TestContext;
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(testContext))
            {
                string serviceName;
                string configurationServiceName;
                var configurationType = typeof(Tconfiguration);
                var fieldServiceName = configurationType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).Where(tt => tt.Name == "ServiceName").FirstOrDefault();
                configurationServiceName = fieldServiceName.GetValue(configurationType).ToString();

                if (virtualServiceName == null)
                {
                    serviceName = configurationServiceName;
                }
                else
                {
                    serviceName = virtualServiceName;
                }

                var resources = LoadResourcesFromConfigTab2(configurationServiceName);

                var properties = typeof(Tconfiguration).GetProperties().Where(tt => tt.PropertyType.FullName == typeof(TaskVirtualServiceConfiguration).FullName).ToArray();
                foreach (var itemTest in properties)
                {
                    Assert.True(resources.ContainsKey(itemTest.Name), $"Add nameof {itemTest.Name} in mConfigTab2_{configurationServiceName}_.....resx ");
                    ConcurrentDictionary<string, CheckVirtualServiceRun> taskOperations = new ConcurrentDictionary<string, CheckVirtualServiceRun>();

                    var configuration = (Tconfiguration)(((Tconfiguration)Activator.CreateInstance(typeof(Tconfiguration), null)).GetDefault());
                    foreach (var item in properties)
                    {
                        var itemConfiguration = item.GetValue(configuration) as TaskVirtualServiceConfiguration;
                        itemConfiguration.Enabled = itemTest.Name == item.Name;
                        var taskName = $"{serviceName}-{item.Name}";
                        if (taskNameSuffix != null)
                            taskName = $"{taskName}{taskNameSuffix}";
                        var currDate = DateTime.Now;
                        taskOperations.TryAdd(taskName, new CheckVirtualServiceRun() { TaskName = taskName, Enabled = itemConfiguration.Enabled, StartDate = currDate, UpdateDate = currDate });
                    }
                    //CleanUpDbTables(uow, "M_MDMCFG");
                    uow.MdmSettingV1Service.Create(new MdmSettingV1() { HostId = MdmConstants.AllHostsId, Param = configurationServiceName, Configuration = configuration.SerializeAsJson(uow.Context) });

                    //Mock Virtual service
                    var mock = MockUtils.CreateVirtualServiceMockOnlyForRunTestTask<T
                        , Tconfiguration>(uow, new CancellationTokenSource(), taskOperations);
                    var virtualService = mock.Object;

                    if (customMockSetup != null)
                        customMockSetup(mock, testContext);

                    await VirtualServicesTesterUtils.TestVirtualServiceRunAsync<T, Tconfiguration>(virtualService, taskOperations, forcedDisabledTaskSubNames)
                                .ConfigureAwait(false);
                }
            }
        }
        private Dictionary<string, string> LoadResourcesFromConfigTab2(string serviceName)
        {
            System.Reflection.Assembly assem = this.GetType().Assembly;
            var resourceName = assem.GetManifestResourceNames().Where(tt => tt.Contains("mConfigTab2") && tt.Contains(serviceName)).FirstOrDefault();
            System.IO.Stream fs = assem.GetManifestResourceStream(resourceName);
            using var rr = new System.Resources.ResourceReader(fs);

            var dict = rr.GetEnumerator();

            Dictionary<string, string> resx = new Dictionary<string, string>();
            while (dict.MoveNext())
                resx.Add(dict.Key.ToString(), dict.Value.ToString());

            rr.Close();
            return resx;
        }

        private Task GetVirtualServiceStarter(IQueueV1UnitOfWork uow, string virtualServiceClassName, string taskNameSuffix, string vsName, string operatorDescription)
        {
            switch (virtualServiceClassName)
            {
                case nameof(ZeccaQueueDCServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<ZeccaQueueDCServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                        {
                            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                            uow.SetDefaultOperatorDescription(operatorDescription);
                            uow.SetHesPluginKind(MdmHesPluginKind.Zecca);
                            uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                            mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                        },
                        taskNameSuffix,
                        vsName);
                case nameof(ZeccaQueueCOMServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<ZeccaQueueCOMServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                        {
                            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                            uow.SetDefaultOperatorDescription(operatorDescription);
                            uow.SetHesPluginKind(MdmHesPluginKind.Zecca);
                            uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                            mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                        },
                        taskNameSuffix,
                        vsName);
                case nameof(ZeccaQueueLPRServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<ZeccaQueueLPRServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                        {
                            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                            uow.SetDefaultOperatorDescription(operatorDescription);
                            uow.SetHesPluginKind(MdmHesPluginKind.Zecca);
                            uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                            mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                        },
                        taskNameSuffix,
                        vsName);
                case nameof(ZeccaQueueRROServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<ZeccaQueueRROServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                        {
                            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                            uow.SetDefaultOperatorDescription(operatorDescription);
                            uow.SetHesPluginKind(MdmHesPluginKind.Zecca);
                            uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                            mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                        },
                        taskNameSuffix,
                        vsName);
                case nameof(ZeccaQueueDefaultReceiverServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<ZeccaQueueDefaultReceiverServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                        {
                            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                            uow.SetDefaultOperatorDescription(operatorDescription);
                            uow.SetHesPluginKind(MdmHesPluginKind.Zecca);
                            uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                            mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                        },
                        taskNameSuffix,
                        vsName);
                case nameof(ZeccaQueueSender1VirtualService):
                    var zeccaForcedDisabledTaskSubNames = new List<string>()
                    {
                        QueueVirtualServiceConfiguration.MessageProcessingTaskBaseName
                    };
                    return GenericTestStartVirtualServiceAsync<ZeccaQueueSender1VirtualService, QueueVirtualServiceConfiguration>((mock, context) =>
                        {
                            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                            uow.SetDefaultOperatorDescription(operatorDescription);
                            uow.SetHesPluginKind(MdmHesPluginKind.Zecca);
                            uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                            mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                        },
                        taskNameSuffix,
                        vsName,
                        zeccaForcedDisabledTaskSubNames);
                case nameof(IBMQueueDCServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<IBMQueueDCServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                    {
                        var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                        uow.SetDefaultOperatorDescription(operatorDescription);
                        uow.SetHesPluginKind(MdmHesPluginKind.IBM);
                        uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.IBMHes);
                        mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                    },
                        taskNameSuffix,
                        vsName);
                case nameof(IBMQueueCOMServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<IBMQueueCOMServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                    {
                        var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                        uow.SetDefaultOperatorDescription(operatorDescription);
                        uow.SetHesPluginKind(MdmHesPluginKind.IBM);
                        uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.IBMHes);
                        mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                    },
                        taskNameSuffix,
                        vsName);
                case nameof(IBMQueueLPRServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<IBMQueueLPRServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                    {
                        var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                        uow.SetDefaultOperatorDescription(operatorDescription);
                        uow.SetHesPluginKind(MdmHesPluginKind.IBM);
                        uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.IBMHes);
                        mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                    },
                        taskNameSuffix,
                        vsName);
                case nameof(IBMQueueRROServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<IBMQueueRROServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                    {
                        var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                        uow.SetDefaultOperatorDescription(operatorDescription);
                        uow.SetHesPluginKind(MdmHesPluginKind.IBM);
                        uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.IBMHes);
                        mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                    },
                        taskNameSuffix,
                        vsName);
                case nameof(IBMQueueDefaultReceiverServer1Consumer1Service):
                    return GenericTestStartVirtualServiceAsync<IBMQueueDefaultReceiverServer1Consumer1Service, QueueVirtualServiceConfiguration>((mock, context) =>
                    {
                        var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                        uow.SetDefaultOperatorDescription(operatorDescription);
                        uow.SetHesPluginKind(MdmHesPluginKind.IBM);
                        uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.IBMHes);
                        mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                    },
                        taskNameSuffix,
                        vsName);
                case nameof(IBMQueueSender1VirtualService):
                    var ibmForcedDisabledTaskSubNames = new List<string>()
                    {
                        QueueVirtualServiceConfiguration.MessageProcessingTaskBaseName
                    };
                    return GenericTestStartVirtualServiceAsync<IBMQueueSender1VirtualService, QueueVirtualServiceConfiguration>((mock, context) =>
                    {
                        var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
                        uow.SetDefaultOperatorDescription(operatorDescription);
                        uow.SetHesPluginKind(MdmHesPluginKind.IBM);
                        uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.IBMHes);
                        mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
                    },
                        taskNameSuffix,
                        vsName,
                        ibmForcedDisabledTaskSubNames);
                default:
                    throw new Exception($"Unexpected virtual service name: {virtualServiceClassName}");
            }
        }
    }
}