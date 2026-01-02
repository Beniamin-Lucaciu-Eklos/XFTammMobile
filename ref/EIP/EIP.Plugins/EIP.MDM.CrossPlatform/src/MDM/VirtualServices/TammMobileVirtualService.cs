using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.TammMobileVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class TammMobileVirtualService : MdmVirtualService<IMdmUnitOfWork, TammMobileVirtualServiceConfiguration>
    {

        public TammMobileVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.TammMobile), provider, logger)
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

        public virtual ITammMobileV1UnitOfWork BuildTammMobileV1UnitOfWork()
        {
            return DependencyResolverV1.GetTammMobileV1UnitOfWork(BuildContext());
        }

        public virtual IMassiveWorkForceDataReadingOrderV1UnitOfWork BuildMassiveWorkForceDataReadingOrderV1UnitOfWork()
        {
            return DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForLicenseManagement(configuration);
                StartTaskForWorkForceOrdersManagement(configuration);
                StartTaskForWorkForceDataReadingOrdersManagement(configuration);
                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected virtual async Task LicenseManagerAsync(ITammMobileV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await uow.TammMobileLicenseService.LicenseManagerAsync(maxItemsPerIteration, maxIterations, cancellationToken).ConfigureAwait(false);
        }

        protected virtual async Task WorkForceOrdersWorkFlowManagerAsync(ITammMobileV1UnitOfWork uow, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            await uow.WorkOrderService.WorkForceOrdersWorkFlowManagerAsync(maxItemsPerIteration, cancellationToken).ConfigureAwait(false);
        }

        private void StartTaskForLicenseManagement(TammMobileVirtualServiceConfiguration configuration)
        {
            CreateTask(TammMobileVirtualServiceConfiguration.ServiceName, TammMobileVirtualServiceConfiguration.LicenseManagementTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (ITammMobileV1UnitOfWork internaluow = BuildTammMobileV1UnitOfWork())
                    {
                        await LicenseManagerAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.LicenseManagement);
        }

        private void StartTaskForWorkForceOrdersManagement(TammMobileVirtualServiceConfiguration configuration)
        {
            CreateTask(TammMobileVirtualServiceConfiguration.ServiceName, TammMobileVirtualServiceConfiguration.WorkForceOrderWorkflowManagementTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (ITammMobileV1UnitOfWork internaluow = BuildTammMobileV1UnitOfWork())
                    {
                        await WorkForceOrdersWorkFlowManagerAsync(internaluow, maxItemsPerIteration, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkForceOrderWorkflowManagement);
        }

        private void StartTaskForWorkForceDataReadingOrdersManagement(TammMobileVirtualServiceConfiguration configuration)
        {
            CreateTask(TammMobileVirtualServiceConfiguration.ServiceName, TammMobileVirtualServiceConfiguration.WorkForceDataReadingOrderWorkflowManagementTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMassiveWorkForceDataReadingOrderV1UnitOfWork internaluow = BuildMassiveWorkForceDataReadingOrderV1UnitOfWork())
                    {
                        await internaluow.WorkForceDataReadingOrderV1Service.ElaborateOutcomeWorkForceDataReadingOrderAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        await internaluow.WorkForceDataReadingOrderV1Service.FinalizeMassiveWorkForceDataReadingAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkForceDataReadingOrderWorkflowManagement);
        }
    }
}