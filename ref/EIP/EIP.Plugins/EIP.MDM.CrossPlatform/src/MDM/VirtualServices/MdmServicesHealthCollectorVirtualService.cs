using System;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.MdmServicesHealthCollectorVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class MdmServicesHealthCollectorVirtualService : MdmVirtualService<IMdmUnitOfWork, MdmServicesHealthCollectorVirtualServiceConfiguration>
    {
        public MdmServicesHealthCollectorVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.HealthCollector), provider, logger)
        {
        }

        protected override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return new MdmV1UnitOfWork(context);
        }

        protected virtual IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            return context;
        }

        public virtual IMdmSettingV1UnitOfWork BuildMdmSettingV1UnitOfWork()
        {
            return DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(BuildContext());
        }


        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForHeathUpdate(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        private void StartTaskForHeathUpdate(MdmServicesHealthCollectorVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmServicesHealthCollectorVirtualServiceConfiguration.ServiceName, MdmServicesHealthCollectorVirtualServiceConfiguration.MonitoringVirtualServiceTaskName, BuildUnitOfWork(),
                 (maxItemsPerIteration, maxIterations) =>
                {
                    var health = new HealthVirtualServiceSingleton();
                    var healthToSend = health.GetHealths();

                    using (IMdmSettingV1UnitOfWork internaluow = BuildMdmSettingV1UnitOfWork())
                    {
                        foreach (var item in healthToSend)
                        {
                            if (!string.IsNullOrEmpty(item.Value.VirtualServiceName) && !string.IsNullOrEmpty(item.Value.TaskName))
                            {
                                internaluow.MdmSettingV1Service.SaveActiveVirtualServiceConfiguration(item.Value);
                            }
                        }
                    }
                    return System.Threading.Tasks.Task.CompletedTask;
                },
                configuration.MonitoringVirtualService);
        }
    }
}
