using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Devices.Values.Historical.Logbooks.Events;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.Views;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.DataArchive
{
    public class DataArchiveModelAndSerialNumberAndKindPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public DataArchiveModelAndSerialNumberAndKindPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
          : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                GroupedItem = parameters.TryGetValue<DataArchiveGroupedByModelAndSerialNumberAndKindItem>(ViewsConstants.PageContentKey);
                Title = GroupedItem.GroupTitle;

                base.OnInitialize(parameters);

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            try
            {
                using (MaskNavigation())
                {
                    await BindAsync();
                    Validate();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task BindAsync()
        {
            StatusBarMessage = string.Format("StatusMessageDataArchiveDetailMask".GetClientResource(),
            GroupedItem.Count, GroupedItem.LastSearchTimestamp);

            var operatorId = UnitOfWork.Context.User.OperatorId;

            List<MeterDataArchiveDetailItem> meterArchiveDetailItems = null;

            CancellationToken cancellationToken = CancellationToken.None;

            using (UnitOfWork.HoldConnection())
            {
                if (GroupedItem.IsDeviceEventsRawData)
                {
                    var deviceEvents = await UnitOfWork.DbService.SearchDeviceEventsRawDataAsync(
                        null,
                        new TrnStringFilter(operatorId),
                        new TrnStringFilter(GroupedItem.SerialNumber),
                        new TrnEnumFilter<DeviceModelKind>(GroupedItem.ModelKind.Value),
                        new TrnEnumFilter<MdmDeviceEventQueue>(GroupedItem.EventQueue),
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        cancellationToken);


                    meterArchiveDetailItems = MapDeviceEventsRawData(deviceEvents);
                }
                else if (GroupedItem.IsDeviceTracesRawData)
                {
                    var quarterHourTraces = await UnitOfWork.DbService.SearchDeviceTracesRawDataAsync(
                        null,
                        new TrnStringFilter(operatorId),
                        new TrnStringFilter(GroupedItem.SerialNumber),
                        new TrnEnumFilter<DeviceModelKind>(GroupedItem.ModelKind.Value),
                        new TrnEnumFilter<DeviceMeasureKind>(GroupedItem.MeasureKind),
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        cancellationToken);

                    meterArchiveDetailItems = MapDeviceLoadProfilesRawData(quarterHourTraces);
                }
                else if (GroupedItem.IsDeviceReadingsRawData)
                {
                    var deviceReadings = await UnitOfWork.DbService.SearchDeviceReadingsRawDataAsync(
                        null,
                        new TrnStringFilter(operatorId),
                        new TrnStringFilter(GroupedItem.SerialNumber),
                        new TrnEnumFilter<DeviceModelKind>(GroupedItem.ModelKind.Value),
                        new TrnEnumFilter<DeviceMeasureKind>(GroupedItem.MeasureKind),
                        new TrnEnumFilter<DeviceMeasureRepresentation>(GroupedItem.MeasureRepresentation),
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        cancellationToken);

                    meterArchiveDetailItems = MapDeviceReadingsRawData(deviceReadings);
                }

                GroupedItemData = meterArchiveDetailItems.OrderByDescending(x => x.Timestamp).ToList();
            }
        }

        private List<MeterDataArchiveDetailItem> MapDeviceEventsRawData(IEnumerable<DbDeviceEventRawData> deviceEvents)
        {
            return deviceEvents.Select(x => new MeterDataArchiveDetailItem
            {
                RawDataContentFormatted = UIEvent.BuildLocalizedEventDescription(x.ModelKind.GetHesProtocolCode(), x.ModelKind, x.DeviceEvent),
                SentDate = x.SentDate,
                Timestamp = x.Timestamp,
            }).ToList();
        }

        private List<MeterDataArchiveDetailItem> MapDeviceLoadProfilesRawData(IEnumerable<DbDeviceTraceRawData> traces)
        {
            Func<DbDeviceTraceRawData, string> formatDbTraces = rawData =>
            {
                TrnStringBuilder sb = new TrnStringBuilder().Separator(" | ");

                if (rawData.MeasureSamples is not null)
                {
                    foreach (var measureSample in rawData.MeasureSamples)
                    {
                        string value = $"{(measureSample.Value is not null && measureSample.Validity != DeviceMeasureValidity.Null ? measureSample.Value.Value.FormatAsUINumeric() : null)}";
                        sb.Add(value);
                    }
                }
                sb.AddLine().Separator(null).Add($"({ResourcesHelper.GetLocalizedDBDescription(rawData.UnitOfMeasure)})");
                return sb;
            };

            return traces.Select(x => new MeterDataArchiveDetailItem
            {
                RawDataContentFormatted = formatDbTraces(x),
                SentDate = x.SentDate,
                Timestamp = x.Timestamp,
            }).ToList();
        }

        private List<MeterDataArchiveDetailItem> MapDeviceReadingsRawData(IEnumerable<DbDeviceReadingRawData> deviceReadings)
        {
            Func<DbDeviceReadingRawData, string> formatDbReadingsData = reading =>
            {
                List<string> rowsData = new List<string>();

                if (reading.MeasureSamples is not null)
                {
                    foreach (var measureSample in reading.MeasureSamples)
                    {
                        string value = $"{(measureSample.Value is not null ? measureSample.Value.Value.FormatAsUINumeric() : null)}";
                        string tariff = (measureSample.Tariff == null || measureSample.Tariff == DeviceMeasureTariff.All)
                        ? ResourcesHelper.GetLocalizedDBDescription(DeviceMeasureTariff.All)
                        : measureSample.Tariff.Value.ToString();

                        var rowData = $"{value} {ResourcesHelper.GetLocalizedDBDescription(reading.UnitOfMeasure)} ({tariff})";
                        rowsData.Add(rowData);
                    }
                }
                return string.Join(Environment.NewLine, rowsData);
            };

            return deviceReadings.Select(x => new MeterDataArchiveDetailItem
            {
                RawDataContentFormatted = formatDbReadingsData(x),
                SentDate = x.SentDate,
                Timestamp = x.Timestamp,
            }).ToList();
        }

        private DataArchiveGroupedByModelAndSerialNumberAndKindItem _groupedItem;
        public DataArchiveGroupedByModelAndSerialNumberAndKindItem GroupedItem
        {
            get => _groupedItem;
            set
            {
                SetProperty(ref _groupedItem, value);
                RaisePropertyChanged(nameof(GroupedItem));
            }
        }

        private List<MeterDataArchiveDetailItem> _groupedItemData;
        public List<MeterDataArchiveDetailItem> GroupedItemData
        {
            get => _groupedItemData;
            set
            {
                SetProperty(ref _groupedItemData, value);
                RaisePropertyChanged(nameof(GroupedItemData));
            }
        }

        private string _statusBarMessage;
        public string StatusBarMessage
        {
            get => _statusBarMessage;
            set => SetProperty(ref _statusBarMessage, value);
        }
    }
}
