using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class SwMassiveOperationVirtualServiceTester : MdmNonParallelTester
    {
        [Fact]
        public void MdmSettingServiceTest_VirtualServiceParameters()
        {

            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var exampleIDCore = "coreExample";
                    string serviceKey = VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration.ServiceName;

                    SwMassiveOperationVirtualServiceUnitOfWork mcmUow = new SwMassiveOperationVirtualServiceUnitOfWork(TestContext);

                    VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration confAll = GenerateMockParams();
                    VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration confServer = GenerateMockParams();

                    MdmSettingV1 testMcdmUOW = new MdmSettingV1()
                    {
                        Configuration = confAll.SerializeAsJson(TestContext),
                        HostId = MdmConstants.AllHostsId,
                        Param = serviceKey
                    };
                    uow.MdmSettingV1Service.Create(testMcdmUOW);

                    testMcdmUOW = new MdmSettingV1()
                    {
                        Configuration = confServer.SerializeAsJson(TestContext),
                        HostId = exampleIDCore,
                        Param = serviceKey
                    };
                    uow.MdmSettingV1Service.Create(testMcdmUOW);

                    var configuration = uow.MdmSettingV1Service.GetConfigurationByHostIdOrDefault<VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration>(serviceKey, "fake");
                    mcmUow.SetConfiguration(configuration);

                    VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration configurationResult = mcmUow.GetConfiguration();

                    Assert.True(configurationResult.Equivalent(configuration));

                    configuration = uow.MdmSettingV1Service.GetConfigurationByHostIdOrDefault<VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration>(serviceKey, exampleIDCore);
                    mcmUow.SetConfiguration(configuration);

                    configurationResult = mcmUow.GetConfiguration();
                    Assert.True(configurationResult.Equivalent(configuration));

                    inTransaction.Cancel = true;
                });
            }
        }

        private static VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration GenerateMockParams()
        {
            VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration configuration = new VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration();
            configuration.ManagePendingRequests = new VirtualServicesKeys.TaskVirtualServiceConfiguration() { Delay = TrnRandom.Next(1, 99), Enabled = true, MaxItemsPerIteration = TrnRandom.Next(1, 99), MaxIterations = null };

            configuration.ProcessDataRequests = new VirtualServicesKeys.TaskVirtualServiceConfiguration() { Delay = TrnRandom.Next(1, 99), Enabled = true, MaxItemsPerIteration = TrnRandom.Next(1, 99), MaxIterations = TrnRandom.Next(1, 99) };

            return configuration;
        }
    }
}
