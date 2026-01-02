using System;
using System.Threading;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{

    [VirtualService(VirtualServicesKeys.McdmIntegrationVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class McdmIntegrationVirtualService : MdmVirtualService<IMdmUnitOfWork, McdmIntegrationVirtualServiceConfiguration>
    {
        public McdmIntegrationVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(VirtualServiceLogTags.CdmIntegration, provider, logger)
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

        public virtual IQuarterHourLoadProfileV1UnitOfWork BuildQuarterHourLoadProfileV1UnitOfWork()
        {
            return DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(BuildContext());
        }

        public virtual ISupplyPointDataV1UnitOfWork BuildSupplyPointDataV1UnitOfWork()
        {
            return DependencyResolverV1.GetSupplyPointDataV1UnitOfWork(BuildContext());
        }

        public virtual IReadingV1UnitOfWork BuildReadingsV1UnitOfWork()
        {
            return DependencyResolverV1.GetReadingsV1UnitOfWork(BuildContext());
        }
        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();
                if (configuration == null) return; //Cannot null, only for sonarqube

                CreateTask(McdmIntegrationVirtualServiceConfiguration.ServiceName, McdmIntegrationVirtualServiceConfiguration.SendQuarterlyHourLoadProfilesTaskName, BuildUnitOfWork(),
                    async (maxItemsPerIteration, maxIterations) =>
                    {
                        using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                        {
                            await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        }
                    },
                    configuration.SendQuarterlyHourLoadProfiles);

                CreateTask(McdmIntegrationVirtualServiceConfiguration.ServiceName, McdmIntegrationVirtualServiceConfiguration.SendSupplyPointChangeTaskName, BuildUnitOfWork(),
                    async (maxItemsPerIteration, maxIterations) =>
                    {
                        using (ISupplyPointDataV1UnitOfWork internaluow = BuildSupplyPointDataV1UnitOfWork())
                        {
                            await internaluow.SupplyPointDataV1Service.SendToMCDMAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        }
                    },
                    configuration.SendSupplyPointChange);

                CreateTask(McdmIntegrationVirtualServiceConfiguration.ServiceName, McdmIntegrationVirtualServiceConfiguration.SendToValidationAndReconstructionModuleTaskName, BuildUnitOfWork(),
                    async (maxItemsPerIteration, maxIterations) =>
                    {
                        using (IReadingV1UnitOfWork internaluow = BuildReadingsV1UnitOfWork())
                        {
                            await internaluow.ReadingV1Service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        }
                    },
                    configuration.SendToValidationAndReconstructionModule);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }
    }
}