using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.AlarmsVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class AlarmsVirtualService : MdmVirtualService<IMdmUnitOfWork, AlarmsVirtualServiceConfiguration>
    {
        public AlarmsVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(VirtualServiceLogTags.Alarms, provider, logger)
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

        public virtual ICompanyV1UnitOfWork GetCompanyV1UnitOfWork()
        {
            return DependencyResolverV1.GetCompanyV1UnitOfWork(BuildContext());
        }

        public virtual IAlarmSettingsV1UnitOfWork GetAlarmSettingsV1UnitOfWork()
        {
            return DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(BuildContext());
        }

        public virtual IAlarmV1UnitOfWork GetAlarmV1UnitOfWork()
        {
            return DependencyResolverV1.GetAlarmV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug($"Starting {nameof(AlarmsVirtualService)}", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForElaborateAlarmTriggers(configuration);
                StartTaskForDeviceEventAlarmsProcessing(configuration);
                StartTaskForCommunicationAlarmsProcessing(configuration);
                StartTaskForReadingAlarmsProcessing(configuration);
                StartTaskForLoadProfileAlarmsProcessing(configuration);
                StartTaskForDeviceDataAlarmsProcessing(configuration);
                StartTaskForAlarmsCleanup(configuration);
                StartTaskForNeverCommunicatingDevice(configuration);
                StartTaskForCommunicationStability(configuration);
                StartTaskForMissingCommunications(configuration);

                Logger.WriteDebug($"Started {nameof(AlarmsVirtualService)}", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected virtual async Task ElaborateAlarmTriggersAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            await uow.ElaborateAlarmTriggersAsync(maxItemsPerIteration, maxIterations, token);
        }

        protected virtual async Task DeviceEventAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            await uow.DeviceEventAlarmsProcessAsync(maxItemsPerIteration, maxIterations, token);
        }

        protected virtual async Task CommunicationAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            await uow.CommunicationAlarmsProcessAsync(maxItemsPerIteration, maxIterations, token);
        }
        
        protected virtual async Task ReadingAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            await uow.ReadingAlarmsProcessAsync(maxItemsPerIteration, maxIterations, token);
        }

        protected virtual async Task LoadProfileAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            await uow.LoadProfileAlarmsProcessAsync(maxItemsPerIteration, maxIterations, token);
        }

        protected virtual async Task DeviceDataAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            await uow.DeviceDataAlarmsProcessAsync(maxItemsPerIteration, maxIterations, token);
        }

        protected virtual async Task DeviceEventAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await uow.AlarmV1Service.DeviceEventAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, thresholdDays, token);
        }

        protected virtual async Task CommunicationAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await uow.AlarmV1Service.CommunicationAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, thresholdDays, token);
        }

        protected virtual async Task ReadingAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await uow.AlarmV1Service.ReadingAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, thresholdDays, token);
        }

        protected virtual async Task LoadProfileAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await uow.AlarmV1Service.LoadProfileAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, thresholdDays, token);
        }

        protected virtual async Task DeviceDataAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await uow.AlarmV1Service.DeviceDataAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, thresholdDays, token);
        }

        protected virtual async Task ManuallySolvedAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await uow.AlarmV1Service.ManuallySolvedAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, thresholdDays, token);
        }

        protected virtual async Task NeverCommunicatingDeviceProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, CancellationToken token)
        {
            await uow.NeverCommunicatingDeviceProcessAsync(maxItemsPerIteration, token);
        }

        protected virtual async Task CommunicationStabilityProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, CancellationToken token)
        {
            await uow.CommunicationStabilityProcessAsync(maxItemsPerIteration, token);
        }

        protected virtual async Task MissingCommunicationsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, CancellationToken token)
        {
            await uow.MissingCommunicationsProcessAsync(maxItemsPerIteration, token);
        }

        private void StartTaskForElaborateAlarmTriggers(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.ElaborateAlarmTriggersTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await ElaborateAlarmTriggersAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ElaborateAlarmTriggers);
        }

        private void StartTaskForDeviceEventAlarmsProcessing(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.DeviceEventAlarmsProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await DeviceEventAlarmsProcessAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceEventAlarmsProcessing);
        }

        private void StartTaskForCommunicationAlarmsProcessing(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.CommunicationAlarmsProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await CommunicationAlarmsProcessAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.CommunicationAlarmsProcessing);
        }

        private void StartTaskForReadingAlarmsProcessing(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.ReadingAlarmsProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await ReadingAlarmsProcessAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ReadingAlarmsProcessing);
        }

        private void StartTaskForLoadProfileAlarmsProcessing(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.LoadProfileAlarmsProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await LoadProfileAlarmsProcessAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.LoadProfileAlarmsProcessing);
        }

        private void StartTaskForDeviceDataAlarmsProcessing(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.DeviceDataAlarmsProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await DeviceDataAlarmsProcessAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceDataAlarmsProcessing);
        }

        private void StartTaskForAlarmsCleanup(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.AlarmsCleanupTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var processedThresholdDays = configuration.AlarmsHistoryCleanupDays ?? AlarmsVirtualServiceConfiguration.DefaultAlarmsHistoryCleanupDays;
                    var manuallySolvedThresholdDays = configuration.ManuallySolvedCleanupDays ?? AlarmsVirtualServiceConfiguration.DefaultManuallySolvedCleanupDays;
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await DeviceEventAlarmsCleanupAsync(internaluow, maxItemsPerIteration, maxIterations, processedThresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);

                        await CommunicationAlarmsCleanupAsync(internaluow, maxItemsPerIteration, maxIterations, processedThresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);

                        await ReadingAlarmsCleanupAsync(internaluow, maxItemsPerIteration, maxIterations, processedThresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);

                        await LoadProfileAlarmsCleanupAsync(internaluow, maxItemsPerIteration, maxIterations, processedThresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);

                        await DeviceDataAlarmsCleanupAsync(internaluow, maxItemsPerIteration, maxIterations, processedThresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);

                        await ManuallySolvedAlarmsCleanupAsync(internaluow, maxItemsPerIteration, maxIterations, manuallySolvedThresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.AlarmsCleanup);
        }

        private void StartTaskForNeverCommunicatingDevice(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.NeverCommunicatingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await NeverCommunicatingDeviceProcessAsync(internaluow, maxItemsPerIteration, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.NeverCommunicating);
        }

        private void StartTaskForCommunicationStability(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.CommunicationStabilityTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await CommunicationStabilityProcessAsync(internaluow, maxItemsPerIteration, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.CommunicationStability);
        }

        private void StartTaskForMissingCommunications(AlarmsVirtualServiceConfiguration configuration)
        {
            CreateTask(AlarmsVirtualServiceConfiguration.ServiceName, AlarmsVirtualServiceConfiguration.MissingCommunicationsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IAlarmV1UnitOfWork internaluow = GetAlarmV1UnitOfWork())
                    {
                        await MissingCommunicationsProcessAsync(internaluow, maxItemsPerIteration, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.MissingCommunications);
        }
    }
}
