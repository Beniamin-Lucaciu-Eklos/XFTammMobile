using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.MeasurementsVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class MeasurementsVirtualService : MdmVirtualService<IMdmUnitOfWork, MeasurementsVirtualServiceConfiguration>
    {
        public MeasurementsVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(VirtualServiceLogTags.Measurements, provider, logger)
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

        public virtual IReadingV1UnitOfWork BuildReadingV1UnitOfWork()
        {
            return DependencyResolverV1.GetReadingsV1UnitOfWork(BuildContext());
        }

        public virtual IReadingV1UnitOfWork BuildReadingV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            return DependencyResolverV1.GetReadingsV1UnitOfWork(uowParent);
        }

        public virtual IQuarterHourLoadProfileV1UnitOfWork BuildQuarterHourLoadProfileV1UnitOfWork()
        {
            return DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                //StartSuncronousTaskForReadings 
                StartTaskForReadingsImport(configuration);
                if (configuration.ReadingSequentialProcessing?.Enabled ?? false)
                {
                    StartTaskForReadingSequentialProcessing(configuration);
                }
                else
                {
                    StartTaskForPerformPrevalidationReadingElaborated(configuration);
                    StartTaskForPerformImportReadingElaborated(configuration);
                    StartTaskForPerformExportReadingElaborated(configuration);
                    StartTaskForFinalizeProcessedReadingItems(configuration);
                    StartTaskForDeleteProcessedReadingItems(configuration);
                }
                StartTaskForCleanupReadingElaboratedHistory(configuration);

                StartTaskForInsertQuarterHourLoadProfilesIntoProcessingTable(configuration);
                if (configuration.LoadProfileSequentialProcessing?.Enabled ?? false)
                {
                    StartTaskForLoadProfileSequentialProcessing(configuration);
                }
                else
                {
                    StartTaskForQuarterHourLoadProfilesPrevalidation(configuration);
                    StartTaskForImportQuarterHourLoadProfileElaborated(configuration);
                    StartTaskForExportQuarterHourLoadProfileElaborated(configuration);
                    StartTaskForFinalizeProcessedQuarterHourLoadProfileItems(configuration);
                    StartTaskForDeleteProcessedQuarterHourLoadProfileItems(configuration);
                }
                StartTaskForCleanupQuarterHourLoadProfileHistory(configuration);

                StartTaskForRejectedDataVerification(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        private void StartTaskForReadingsImport(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.ReadingsImportTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    await ReadingsImportAsync(maxItemsPerIteration, maxIterations).ConfigureAwait(false);
                },
                configuration.ReadingsImport);
        }

        private async Task ReadingsImportAsync(int maxItemsPerIteration, int maxIterations)
        {
            using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
            {
                await internaluow.ReadingV1Service.ImportNewItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
            }

        }

        private void StartTaskForReadingSequentialProcessing(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.ReadingSequentialProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ReadingSequentialProcessing);
        }

        private void StartTaskForPerformPrevalidationReadingElaborated(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.PerformPrevalidationReadingElaboratedTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.PerformPrevalidationReadingElaborated);
        }
        private void StartTaskForPerformImportReadingElaborated(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.PerformImportReadingElaboratedTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.PerformImportReadingElaborated);
        }
        private void StartTaskForPerformExportReadingElaborated(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.PerformExportReadingElaboratedTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.PerformExportReadingElaborated);
        }
        private void StartTaskForFinalizeProcessedReadingItems(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.PerformFinalizeReadingProcessedItemsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.PerformFinalizeReadingProcessedItems);
        }
        private void StartTaskForDeleteProcessedReadingItems(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.PerformDeleteReadingProcessedItemsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.PerformDeleteReadingProcessedItems);
        }

        private void StartTaskForCleanupReadingElaboratedHistory(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.PerfomCleanupReadingHistoryItemsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.ReadingHistoryCleanupDays ?? MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays;
                    using (IReadingV1UnitOfWork internaluow = BuildReadingV1UnitOfWork())
                    {
                        await internaluow.ReadingV1Service.WorkFlowElaboratedManager_PerfomCleanupReadingHistoryItemsAsync(maxItemsPerIteration, maxIterations, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.PerfomCleanupReadingHistoryItems);
        }


        private void StartTaskForInsertQuarterHourLoadProfilesIntoProcessingTable(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.InsertIntoQuarterHourLoadProfilesProcessingTableTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.InsertIntoQuarterHourLoadProfilesProcessingTable);
        }

        private void StartTaskForLoadProfileSequentialProcessing(MeasurementsVirtualServiceConfiguration configuration)
        {
            var cutoff = configuration?.QuarterHourLoadProfilesCutOff ?? MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport;
            uint monthsBackward = configuration?.DataExportSendQuarterHourLoadProfileToErpMonthsBackward ?? MeasurementsVirtualServiceConfiguration.DefaultMonthsBackward;

            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.LoadProfileSequentialProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformPrevalidationBaseAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(maxItemsPerIteration, maxIterations, cutoff, monthsBackward, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.LoadProfileSequentialProcessing);
        }

        private void StartTaskForQuarterHourLoadProfilesPrevalidation(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.QuarterHourLoadProfilesPrevalidationTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformPrevalidationBaseAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.QuarterHourLoadProfilesPrevalidation);
        }
        private void StartTaskForImportQuarterHourLoadProfileElaborated(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.ImportQuarterHourLoadProfileElaboratedTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ImportQuarterHourLoadProfileElaborated);
        }
        private void StartTaskForExportQuarterHourLoadProfileElaborated(MeasurementsVirtualServiceConfiguration configuration)
        {
            var cutoff = configuration?.QuarterHourLoadProfilesCutOff ?? MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport;
            uint monthsBackward = configuration?.DataExportSendQuarterHourLoadProfileToErpMonthsBackward ?? MeasurementsVirtualServiceConfiguration.DefaultMonthsBackward;
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.ExportQuarterHourLoadProfileElaboratedTaskName, BuildUnitOfWork(),

                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(maxItemsPerIteration, maxIterations, cutoff, monthsBackward, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                }, configuration.ExportQuarterHourLoadProfileElaborated);
        }
        private void StartTaskForFinalizeProcessedQuarterHourLoadProfileItems(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.FinalizeQuarterHourLoadProfileProcessedItemsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.FinalizeQuarterHourLoadProfileProcessedItems);
        }
        private void StartTaskForDeleteProcessedQuarterHourLoadProfileItems(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.DeleteQuarterHourLoadProfileProcessedItemsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeleteQuarterHourLoadProfileProcessedItems);
        }
        private void StartTaskForCleanupQuarterHourLoadProfileHistory(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.CleanupQuarterHourLoadProfileHistoryTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.QuarterHourLoadProfileCleanupDays ?? MeasurementsVirtualServiceConfiguration.DefaultQuarterHourLoadProfileHistoryCleanupDays;
                    using (IQuarterHourLoadProfileV1UnitOfWork internaluow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    {
                        await internaluow.QuarterHourLoadProfileV1Service.WorkFlowElaboratedManager_CleanupQuarterHourLoadProfileHistoryAsync(maxItemsPerIteration, maxIterations, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.CleanupQuarterHourLoadProfileHistory);
        }

        private void StartTaskForRejectedDataVerification(MeasurementsVirtualServiceConfiguration configuration)
        {
            CreateTask(MeasurementsVirtualServiceConfiguration.ServiceName, MeasurementsVirtualServiceConfiguration.RejectedDataVerificationTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IQuarterHourLoadProfileV1UnitOfWork loadProfileUow = BuildQuarterHourLoadProfileV1UnitOfWork())
                    using (IReadingV1UnitOfWork readingUow = BuildReadingV1UnitOfWork(loadProfileUow))
                    {
                        await loadProfileUow.QuarterHourLoadProfileV1Service.VerifyRejectedForImportAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        await readingUow.ReadingV1Service.VerifyRejectedForImportAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.RejectedDataVerification);
        }
    }
}

