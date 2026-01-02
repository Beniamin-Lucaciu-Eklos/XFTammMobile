using System;
using System.Threading;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.TerranovaRetiAMMVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class TerranovaRetiAMMVirtualService : MdmVirtualService<IMdmUnitOfWork, TerranovaRetiAMMVirtualServiceConfiguration>
    {
        public TerranovaRetiAMMVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.TerranovaRetiAMM), provider, logger)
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

        public virtual IDeviceEventV1UnitOfWork BuildDeviceEventUnitOfWork()
        {
            return DependencyResolverV1.GetDeviceEventV1UnitOfWork(BuildContext());
        }

        public virtual IReadingV1UnitOfWork BuildReadingV1UnitOfWork()
        {
            return DependencyResolverV1.GetReadingsV1UnitOfWork(BuildContext());
        }

        public virtual IHourlyLoadProfileV1UnitOfWork BuildHourlyLoadProfileUnitOfWork()
        {
            return DependencyResolverV1.GetHourlyLoadProfileV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForSendingDeviceEvents(configuration);

                StartTaskForSendingReadings(configuration);

                StartTaskForSendingLoadProfiles(configuration);

                StartTaskForCleanupUnknownHistoricalDeviceEventsExported(configuration);

                StartTaskForCleanupUnknownHistoricalReadingsExported(configuration);

                StartTaskForCleanupUnknownHistoricalHourlyLoadProfilesExported(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        private void StartTaskForSendingDeviceEvents(TerranovaRetiAMMVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaRetiAMMVirtualServiceConfiguration.ServiceName, TerranovaRetiAMMVirtualServiceConfiguration.SendingDeviceEventsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceEventV1UnitOfWork internaluow = BuildDeviceEventUnitOfWork())
                    {
                        await internaluow.DeviceEventV1Service.WorkFlowManager_SendUnknownDeviceEventsExportedToTammAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.SendingDeviceEvents);
        }

        private void StartTaskForCleanupUnknownHistoricalDeviceEventsExported(TerranovaRetiAMMVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaRetiAMMVirtualServiceConfiguration.ServiceName, TerranovaRetiAMMVirtualServiceConfiguration.HistoricalSendingDeviceEventsCleanUpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.HistoricalSendingDeviceEventsCleanUpDays ?? TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays;
                     
                    using (IDeviceEventV1UnitOfWork internaluow = BuildDeviceEventUnitOfWork())
                    {
                        await internaluow.DeviceEventV1Service.WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalDeviceEventsExportedItemsAsync(maxItemsPerIteration, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.HistoricalSendingDeviceEventsCleanUp);
        }

        private void StartTaskForSendingReadings(TerranovaRetiAMMVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaRetiAMMVirtualServiceConfiguration.ServiceName, TerranovaRetiAMMVirtualServiceConfiguration.SendingReadingsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowManager_SendUnknownReadingsExportedToTammAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.SendingReadings);
        }

        private void StartTaskForCleanupUnknownHistoricalReadingsExported(TerranovaRetiAMMVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaRetiAMMVirtualServiceConfiguration.ServiceName, TerranovaRetiAMMVirtualServiceConfiguration.HistoricalSendingReadingsCleanUpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.HistoricalSendingReadingsCleanUpDays ?? TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays;

                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalReadingsExportedItemsAsync(maxItemsPerIteration, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.HistoricalSendingReadingsCleanUp);
        }

        private void StartTaskForSendingLoadProfiles(TerranovaRetiAMMVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaRetiAMMVirtualServiceConfiguration.ServiceName, TerranovaRetiAMMVirtualServiceConfiguration.SendingHourlyLoadProfilesTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IHourlyLoadProfileV1UnitOfWork internaluow = BuildHourlyLoadProfileUnitOfWork())
                    {
                        await internaluow.HourlyLoadProfileV1Service.WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.SendingHourlyLoadProfiles);
        }

        private void StartTaskForCleanupUnknownHistoricalHourlyLoadProfilesExported(TerranovaRetiAMMVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaRetiAMMVirtualServiceConfiguration.ServiceName, TerranovaRetiAMMVirtualServiceConfiguration.HistoricalSendingHourlyLoadProfilesCleanUpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.HistoricalSendingHourlyLoadProfilesCleanUpDays ?? TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays;

                    using (IHourlyLoadProfileV1UnitOfWork internaluow = BuildHourlyLoadProfileUnitOfWork())
                    {
                        await internaluow.HourlyLoadProfileV1Service.WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalHourlyLoadProfilesExportedItemsAsync(maxItemsPerIteration, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.HistoricalSendingHourlyLoadProfilesCleanUp);
        }
    }
}
