using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Core.BL.Export;
using TammMobile.Core.BL.Export.Csv;
using TammMobile.Core.BL.Export.Normalization;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Services.DataReadings
{
    public class SaveAndExportDeviceDataTask : TrnTask
    {
        private readonly ITMDevice _device;
        private readonly IDeviceValues _valuesForWriting;

        public SaveAndExportDeviceDataTask(ITMUnitOfWork uow, ITMDevice device, IDeviceValues valuesForWriting)
            : base(uow.Context.Application.Title, uow.Logger)
        {
            UnitOfWork = uow;
            _device = device;
            _valuesForWriting = valuesForWriting;
            CanCancel = false;
        }

        public ITMUnitOfWork UnitOfWork { get; protected set; }

        protected override async Task<TrnTaskOutcome<bool>> DoWorkAsync()
        {
            TrnTaskOutcome<bool> outcome;
            try
            {
                outcome = await SaveAndExportDeviceDataIfNeededAsync(_device, _valuesForWriting).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                outcome = new TrnTaskOutcome<bool>(ex);
            }

            return outcome;
        }

        // TMBL Export
        protected async Task<TrnTaskOutcome<bool>> SaveAndExportDeviceDataIfNeededAsync(ITMDevice device, IDeviceValues valuesForWriting)
        {
            const string HourlyTracesEntityName = "Hourly Traces";
            const string QuarterHourlyTracesEntityName = "Quarter Hourly Traces";
            const string BillingPeriodTotalizersEntityName = "Billing Period Totalizers";
            const string DailyTotalizersEntityName = "Daily Totalizers";
            const string MetrologicalEventsEntityName = "Metrological Events";
            const string NonMetrologicalEventsEntityName = "Non Metrological Events";
            const string AlarmEventsEntityName = "Alarm Events";
            const string EarthquakeEventsEntityName = "Earthquake Events";

            CanPerform("General_ProcessingData".GetClientResource());

            Action<int, string> logSaving = (itemsCount, entity) =>
            {
                UnitOfWork.Logger.WriteInfo($"Saved {itemsCount} {entity} to local storage");
            };

            Action<int, string, string> logExporting = (itemsCount, entity, destination) =>
            {
                UnitOfWork.Logger.WriteInfo($"Exported {itemsCount} {entity} to {destination}");
            };

            var user = UnitOfWork.Context.User;
            var softwareSettings = UnitOfWork.Context.Application.SoftwareOptions;

            bool mustSaveGmeData = device.Model.Kind.GetTrnCategory() == DeviceModelCategory.GME.ToString()
                         && softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingGmeDeviceData);

            bool mustSaveGasData = device.Model.Kind.GetTrnCategory() == DeviceModelCategory.Gas.ToString()
                        && softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingGasDeviceData);

            bool mustSaveEnelBTData = device.Model.Kind.GetTrnCategory() == DeviceModelCategory.BT.ToString()
                        && softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingEnelDeviceData);

            bool mustSaveWaterData = device.Model.Kind.GetTrnCategory() == DeviceModelCategory.Water.ToString()
                        && softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingH2ODeviceData);

            bool saveEvents = false;
            switch (device.Model.Service)
            {
                case MdmServiceKind.Electric:
                    saveEvents = mustSaveGmeData;
                    break;

                case MdmServiceKind.Gas:
                    saveEvents = mustSaveGasData;
                    break;

                case MdmServiceKind.Water:
                    saveEvents = mustSaveWaterData;
                    break;
            }

            if (valuesForWriting.IsQuarterHourlyTracesToBeDownloaded.Value
                && device.Historical.QuarterHourlyTracesSearchResult?.Data?.Count > 0)
            {
                var traceNormalizer = new DeviceTraceDataNormalizer();
                traceNormalizer.Use(UnitOfWork.Context);
                var traces = traceNormalizer.Normalize(device.Historical.QuarterHourlyTracesSearchResult?.Data);

                switch (device.Model.Service)
                {
                    case MdmServiceKind.Electric:
                        {
                            var exporter = new DeviceDataQuarterHourlyTraceCsvExporter(UnitOfWork.Context);
                            await exporter.ExportAsync(traces);
                            logExporting(traces.Count, QuarterHourlyTracesEntityName, exporter.ExportPathFileName);


                            if (mustSaveGmeData)
                            {
                                var dbItems = DeviceTracesRawDataRepositoryMappingHelper.Map(traces);

                                using (UnitOfWork.HoldConnection())
                                {
                                    var result = await UnitOfWork.DbService.CreateDeviceTracesRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                                    logSaving(result, QuarterHourlyTracesEntityName);
                                }
                            }
                        }
                        break;
                }
            }

            if (valuesForWriting.IsBillingPeriodTotalizersToBeDownloaded.Value
                && device.Historical.BillingPeriodTotalizersSearchResult?.Data?.Count > 0)
            {
                var totalizersNormalizer = new DeviceTotalizerDataNormalizer();
                totalizersNormalizer.Use(UnitOfWork.Context);

                var items = new List<DeviceMeasure>(device.Historical.BillingPeriodTotalizersSearchResult?.Data);

                if (device.ImportedActiveEnergyTotalizer.IsValid)
                {
                    var activeEnergyImportReading = device.ImportedActiveEnergyTotalizer.ToActiveEnergyImportReadingData();
                    items.Add(activeEnergyImportReading);
                }

                if (device.ExportedActiveEnergyTotalizer.IsValid)
                {
                    var activeEnergyExportReading = device.ExportedActiveEnergyTotalizer.ToActiveEnergyExportReadingData();
                    items.Add(activeEnergyExportReading);
                }

                if (device.ImportedReactiveInductiveEnergyTotalizer.IsValid)
                {
                    var reactiveEnergyQIReading = device.ImportedReactiveInductiveEnergyTotalizer.ToReactiveEnergyQIReadingData();
                    items.Add(reactiveEnergyQIReading);
                }

                if (device.ImportedReactiveCapacitiveEnergyTotalizer.IsValid)
                {
                    var reactiveEnergyQIIReading = device.ImportedReactiveCapacitiveEnergyTotalizer.ToReactiveEnergyQIIReadingData();
                    items.Add(reactiveEnergyQIIReading);
                }

                if (device.ExportedReactiveInductiveEnergyTotalizer.IsValid)
                {
                    var reactiveEnergyQIIIReading = device.ExportedReactiveInductiveEnergyTotalizer.ToReactiveEnergyQIIIReadingData();
                    items.Add(reactiveEnergyQIIIReading);
                }

                if (device.ExportedReactiveCapacitiveEnergyTotalizer.IsValid)
                {
                    var reactiveEnergyQIVReading = device.ExportedReactiveCapacitiveEnergyTotalizer.ToReactiveEnergyQIVReadingData();
                    items.Add(reactiveEnergyQIVReading);
                }

                var totalizers = totalizersNormalizer.Normalize(items);

                switch (device.Model.Service)
                {
                    case MdmServiceKind.Electric:
                        {
                            var exporter = new ElectricDeviceDataBillingPeriodTotalizerCsvExporter(UnitOfWork.Context);
                            await exporter.ExportAsync(totalizers);
                            logExporting(totalizers.Count, BillingPeriodTotalizersEntityName, exporter.ExportPathFileName);

                            if (mustSaveGmeData)
                            {
                                var dbItems = DeviceReadingsRawDataRepositoryMappingHelper.Map(totalizers);
                                using (UnitOfWork.HoldConnection())
                                {
                                    var result = await UnitOfWork.DbService.CreateDeviceReadingsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                                    logSaving(result, BillingPeriodTotalizersEntityName);
                                }
                            }
                        }
                        break;
                }
            }

            if (valuesForWriting.IsDailyTotalizersToBeDownloaded.Value && device.Historical.LastDailyTotalizersSearchResult?.Data?.Count > 0)
            {
                var items = new List<DeviceMeasure>(device.Historical.LastDailyTotalizersSearchResult?.Data);

                if (device.VB.IsValid)
                {
                    var vb = device.VB.ToVbReadingData();
                    items.Add(vb);
                }

                if (device.VE.IsValid)
                {
                    var ve = device.VE.ToVeReadingData();
                    items.Add(ve);
                }

                if (device.VM.IsValid)
                {
                    var vm = device.VM.ToVmReadingData();
                    items.Add(vm);
                }

                if (device.VME.IsValid)
                {
                    var vme = device.VME.ToVmeReadingData();
                    items.Add(vme);
                }

                //TMBL [DATI_ISOLA]: verificare se aggiungere istantanei Acqua

                switch (device.Model.Kind)
                {
                    case DeviceModelKind.FiorentiniSsmIcon250Lte:
                        {
                            var totalizerAndDiagnosticsNormalizer = new DeviceDailyTotalizerAndDiagnosticsDataNormalizerForSsmIcon250Lte();
                            totalizerAndDiagnosticsNormalizer.Use(UnitOfWork.Context);
                            var totalizerAndDiagnostics = totalizerAndDiagnosticsNormalizer.Normalize(items);
                            var totalizerExporter = new GasFiorentiniSsmIcon250LteTotalizersAndDiagnosticsCsvExporter(UnitOfWork.Context);
                            await totalizerExporter.ExportAsync(totalizerAndDiagnostics);

                            logExporting(totalizerAndDiagnostics.Count, DailyTotalizersEntityName, totalizerExporter.ExportPathFileName);

                            if (mustSaveGasData)
                            {
                                var dbItems = DeviceReadingsRawDataRepositoryMappingHelper.Map(totalizerAndDiagnostics);
                                using (UnitOfWork.HoldConnection())
                                {
                                    var result = await UnitOfWork.DbService.CreateDeviceReadingsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                                    logSaving(result, DailyTotalizersEntityName);
                                }
                            }

                            var statisticsNormalizer = new DeviceDailyStatisticsDataNormalizerForSsmIcon250Lte();
                            statisticsNormalizer.Use(UnitOfWork.Context);
                            var statistics = statisticsNormalizer.Normalize(device.Historical.DailyTotalizersSearchResult?.Data);
                            var statisticsExporter = new GasFiorentiniSsmIcon250LteDailyStatisticsCsvExporter(UnitOfWork.Context);
                            await statisticsExporter.ExportAsync(statistics);
                            logExporting(statistics.Count, "Daily Statistics", statisticsExporter.ExportPathFileName);
                        }
                        break;

                    default:
                        {
                            var totalizersNormalizer = new DeviceTotalizerDataNormalizer();
                            totalizersNormalizer.Use(UnitOfWork.Context);
                            var totalizers = totalizersNormalizer.Normalize(items);

                            switch (device.Model.Service)
                            {
                                case MdmServiceKind.Gas:
                                default:
                                    {
                                        var exporter = new GasDeviceDataDailyTotalizerCsvExporter(UnitOfWork.Context);
                                        await exporter.ExportAsync(totalizers);
                                        logExporting(totalizers.Count, DailyTotalizersEntityName, exporter.ExportPathFileName);

                                        if (mustSaveGasData)
                                        {
                                            var dbItems = DeviceReadingsRawDataRepositoryMappingHelper.Map(totalizers);
                                            using (UnitOfWork.HoldConnection())
                                            {
                                                var result = await UnitOfWork.DbService.CreateDeviceReadingsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                                                logSaving(result, DailyTotalizersEntityName);
                                            }
                                        }
                                    }
                                    break;

                                    //TMBL [DATI_ISOLA]: verificare se aggiungere totalizzatori Acqua
                            }
                        }
                        break;
                }
            }

            if (valuesForWriting.IsTotalizersReadingsToBeDownloaded.Value && device.Historical.LastDailyTotalizersSearchResult?.Data?.Count > 0)
            {
                var items = new List<DeviceMeasure>(device.Historical.LastDailyTotalizersSearchResult?.Data);

                var totalizersNormalizer = new DeviceTotalizerDataNormalizer();
                totalizersNormalizer.Use(UnitOfWork.Context);
                var totalizers = totalizersNormalizer.Normalize(items);

                var exporter = new GasDeviceDataDailyTotalizerCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(totalizers).ConfigureAwait(false);
                logExporting(totalizers.Count, DailyTotalizersEntityName, exporter.ExportPathFileName);

                if (mustSaveGasData)
                {
                    var dbItems = DeviceReadingsRawDataRepositoryMappingHelper.Map(totalizers);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceReadingsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, DailyTotalizersEntityName);
                    }
                }
            }

            if (valuesForWriting.IsNonMetrologicalEventsToBeDownloaded.Value
                && device.Historical.NonMetrologicalEventsSearchResult?.Data?.Count > 0)
            {
                var eventsNormalizer = new DeviceEventDataNormalizer();
                eventsNormalizer.Use(UnitOfWork.Context);
                var events = eventsNormalizer.Normalize(device.Historical.NonMetrologicalEventsSearchResult?.Data);
                var exporter = new DeviceDataNonMetrologicalEventsCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(events);

                logExporting(events.Count, NonMetrologicalEventsEntityName, exporter.ExportPathFileName);

                if (saveEvents)
                {
                    var dbItems = DeviceEventsRawDataRepositoryMappingHelper.Map(events, MdmDeviceEventQueue.NonMetrological);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceEventsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, NonMetrologicalEventsEntityName);
                    }
                }
            }

            if (valuesForWriting.IsMetrologicalEventsToBeDownloaded.Value
                && device.Historical.MetrologicalEventsSearchResult?.Data?.Count > 0)
            {
                var eventsNormalizer = new DeviceEventDataNormalizer();
                eventsNormalizer.Use(UnitOfWork.Context);
                var events = eventsNormalizer.Normalize(device.Historical.MetrologicalEventsSearchResult?.Data);
                var exporter = new DeviceDataMetrologicalEventsCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(events);

                logExporting(events.Count, MetrologicalEventsEntityName, exporter.ExportPathFileName);

                if (saveEvents)
                {
                    var dbItems = DeviceEventsRawDataRepositoryMappingHelper.Map(events, MdmDeviceEventQueue.Metrological);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceEventsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, MetrologicalEventsEntityName);
                    }
                }
            }

            if (valuesForWriting.IsAlarmEventsToBeDownloaded.Value
                && device.Historical.AlarmEventsSearchResult?.Data?.Count > 0)
            {
                var eventsNormalizer = new DeviceEventDataNormalizer();
                eventsNormalizer.Use(UnitOfWork.Context);
                var events = eventsNormalizer.Normalize(device.Historical.AlarmEventsSearchResult?.Data);
                var exporter = new DeviceDataAlarmEventsCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(events);

                logExporting(events.Count, AlarmEventsEntityName, exporter.ExportPathFileName);

                if (saveEvents)
                {
                    var dbItems = DeviceEventsRawDataRepositoryMappingHelper.Map(events, MdmDeviceEventQueue.Alarm);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceEventsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, AlarmEventsEntityName);
                    }
                }
            }

            if (valuesForWriting.IsEarthquakeEventsToBeDownloaded.Value
                && device.Historical.EarthquakeEventsSearchResult?.Data?.Count > 0)
            {
                var eventsNormalizer = new DeviceEventDataNormalizer();
                eventsNormalizer.Use(UnitOfWork.Context);
                var events = eventsNormalizer.Normalize(device.Historical.EarthquakeEventsSearchResult?.Data);
                var exporter = new DeviceDataEarthquakeEventsCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(events);

                logExporting(events.Count, EarthquakeEventsEntityName, exporter.ExportPathFileName);

                if (saveEvents)
                {
                    var dbItems = DeviceEventsRawDataRepositoryMappingHelper.Map(events, MdmDeviceEventQueue.Earthquake);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceEventsRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, EarthquakeEventsEntityName);
                    }
                }
            }

            if (valuesForWriting.IsTraceHourConvertedFlowToBeDownloaded.Value
                && device.Historical.HourlyQbTracesSearchResult?.Data?.Count > 0)
            {
                var traceNormalizer = new DeviceTraceDataNormalizer();
                traceNormalizer.Use(UnitOfWork.Context);
                var traces = traceNormalizer.Normalize(device.Historical.HourlyQbTracesSearchResult?.Data);

                switch (device.Model.Service)
                {
                    case MdmServiceKind.Gas:
                        {
                            var exporter = new DeviceDataHourlyTraceCsvExporter(UnitOfWork.Context);
                            await exporter.ExportAsync(traces);
                            logExporting(traces.Count, HourlyTracesEntityName, exporter.ExportPathFileName);

                            if (mustSaveGasData)
                            {
                                var dbItems = DeviceTracesRawDataRepositoryMappingHelper.Map(traces);
                                using (UnitOfWork.HoldConnection())
                                {
                                    var result = await UnitOfWork.DbService.CreateDeviceTracesRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                                    logSaving(result, HourlyTracesEntityName);
                                }
                            }
                        }
                        break;

                        //TMBL [DATI_ISOLA]: Aggiungere curve orarie per Acqua
                }
            }

            if (valuesForWriting.IsTraceHourNonConvertedFlowToBeDownloaded.Value
                && device.Historical.HourlyQmTracesSearchResult?.Data?.Count > 0)
            {
                var traceNormalizer = new DeviceTraceDataNormalizer();
                traceNormalizer.Use(UnitOfWork.Context);
                var traces = traceNormalizer.Normalize(device.Historical.HourlyQmTracesSearchResult?.Data);
                var exporter = new DeviceDataHourlyTraceCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(traces);

                logExporting(traces.Count, HourlyTracesEntityName, exporter.ExportPathFileName);

                if (mustSaveGasData)
                {
                    var dbItems = DeviceTracesRawDataRepositoryMappingHelper.Map(traces);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceTracesRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, HourlyTracesEntityName);
                    }
                }
            }

            if (valuesForWriting.IsTraceHourTemperatureToBeDownloaded.Value
                && device.Historical.HourlyTemperatureTracesSearchResult?.Data?.Count > 0)
            {
                var traceNormalizer = new DeviceTraceDataNormalizer();
                traceNormalizer.Use(UnitOfWork.Context);
                var traces = traceNormalizer.Normalize(device.Historical.HourlyTemperatureTracesSearchResult?.Data);
                var exporter = new DeviceDataHourlyTraceCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(traces);

                logExporting(traces.Count, HourlyTracesEntityName, exporter.ExportPathFileName);

                if (mustSaveGasData)
                {
                    var dbItems = DeviceTracesRawDataRepositoryMappingHelper.Map(traces);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceTracesRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, HourlyTracesEntityName);
                    }
                }
            }

            if (valuesForWriting.IsTraceHourPressureToBeDownloaded.Value
                && device.Historical.HourlyPressureTracesSearchResult?.Data?.Count > 0)
            {
                var traceNormalizer = new DeviceTraceDataNormalizer();
                traceNormalizer.Use(UnitOfWork.Context);
                var traces = traceNormalizer.Normalize(device.Historical.HourlyPressureTracesSearchResult?.Data);
                var exporter = new DeviceDataHourlyTraceCsvExporter(UnitOfWork.Context);
                await exporter.ExportAsync(traces);

                logExporting(traces.Count, HourlyTracesEntityName, exporter.ExportPathFileName);

                if (mustSaveGasData)
                {
                    var dbItems = DeviceTracesRawDataRepositoryMappingHelper.Map(traces);
                    using (UnitOfWork.HoldConnection())
                    {
                        var result = await UnitOfWork.DbService.CreateDeviceTracesRawDataAsync(dbItems, CancellationToken).ConfigureAwait(false);
                        logSaving(result, HourlyTracesEntityName);
                    }
                }
            }

            return new TrnTaskOutcome<bool>(true);
        }
    }
}
