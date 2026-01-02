using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.Views;
using TammMobile.Views.Devices.DataArchive;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;

namespace TammMobile.ViewModels.Devices.DataArchive
{
    public class DataArchiveGroupedByModelAndSerialNumberAndKindPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public DataArchiveGroupedByModelAndSerialNumberAndKindPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
          : base(navigationService, uowFactory)
        {
            ArchiveDeleteCommand = new TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberAndKindItem>(DeleteSelectedtemAsync);
            ArchiveDataDetailCommand = new TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberAndKindItem>(NavigateToSelectedItem);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "DeviceArchive".GetClientResource();

                SelectedItem = parameters.TryGetValue<DataArchiveGroupedByModelAndSerialNumberItem>(ViewsConstants.PageContentKey);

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
            var operatorId = UnitOfWork.Context.User.OperatorId;

            CancellationToken cancellationToken = CancellationToken.None;

            using (UnitOfWork.HoldConnection())
            {
                var deviceEvents = await UnitOfWork.DbService.SearchDeviceEventsForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(operatorId, SelectedItem.ModelKind.Value, SelectedItem.SerialNumber, cancellationToken);

                var deviceTraces = await UnitOfWork.DbService.SearchDeviceTracesForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(operatorId, SelectedItem.ModelKind.Value, SelectedItem.SerialNumber, cancellationToken);

                var deviceReadings = await UnitOfWork.DbService.SearchDeviceReadingsForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(operatorId, SelectedItem.ModelKind.Value, SelectedItem.SerialNumber, cancellationToken);

                var meterArchiveEventItems = deviceEvents
                    .Select(x =>
                      new DataArchiveGroupedByModelAndSerialNumberAndKindItem
                      {
                          ModelKind = SelectedItem.ModelKind,
                          SerialNumber = SelectedItem.SerialNumber,
                          Count = x.Count,
                          SentItemsCount = x.SentItemsCount,
                          EventQueue = x.EventQueue,
                          GroupTitle = UnitOfWork.Resources.GetConstantResource(x.EventQueue.Value),
                          LastSearchTimestamp = x.LastSearchTimestamp,
                          IsDeviceEventsRawData = true,
                      }).ToList();

                var meterArchiveReadingItems = deviceReadings
                     .Select(x =>
                      new DataArchiveGroupedByModelAndSerialNumberAndKindItem
                      {
                          ModelKind = SelectedItem.ModelKind,
                          SerialNumber = SelectedItem.SerialNumber,
                          Count = x.Count,
                          SentItemsCount = x.SentItemsCount,
                          MeasureKind = x.MeasureKind,
                          MeasureRepresentation = x.MeasureRepresentation,
                          //TMBL [DATI_ISOLA] add resources for missing items of MeasureKind (gas and water)
                          GroupTitle = $"{UnitOfWork.Resources.GetConstantResource(x.MeasureRepresentation.Value)} {UnitOfWork.Resources.GetConstantResource(x.MeasureKind.Value)}",
                          LastSearchTimestamp = x.LastSearchTimestamp,
                          IsDeviceReadingsRawData = true,
                      }).ToList();

                var meterArchiveLoadProfileItems = deviceTraces
                    .Select(x =>
                     new DataArchiveGroupedByModelAndSerialNumberAndKindItem
                     {
                         ModelKind = SelectedItem.ModelKind,
                         SerialNumber = SelectedItem.SerialNumber,
                         Count = x.Count,
                         SentItemsCount = x.SentItemsCount,
                         MeasureKind = x.MeasureKind,
                         MeasureRepresentation = DeviceMeasureRepresentation.Delta,
                         GroupTitle = $"{UnitOfWork.Resources.GetConstantResource(DeviceMeasureRepresentation.Delta)} {UnitOfWork.Resources.GetConstantResource(x.MeasureKind.Value)}",
                         LastSearchTimestamp = x.LastSearchTimestamp,
                         IsDeviceTracesRawData = true,
                     }).ToList();

                var meterArchiveItems = new List<DataArchiveGroupedByModelAndSerialNumberAndKindItem>();
                meterArchiveItems.AddRange(meterArchiveReadingItems);
                meterArchiveItems.AddRange(meterArchiveLoadProfileItems);
                meterArchiveItems.AddRange(meterArchiveEventItems);

                DataItems = meterArchiveItems;
            }
        }

        private DataArchiveGroupedByModelAndSerialNumberItem _meterAchiveItem;
        public DataArchiveGroupedByModelAndSerialNumberItem SelectedItem
        {
            get => _meterAchiveItem;
            set
            {
                SetProperty(ref _meterAchiveItem, value);
                RaisePropertyChanged(nameof(SelectedItem));
            }
        }

        private List<DataArchiveGroupedByModelAndSerialNumberAndKindItem> _meterArchiveItems;
        public List<DataArchiveGroupedByModelAndSerialNumberAndKindItem> DataItems
        {
            get => _meterArchiveItems;
            set
            {
                SetProperty(ref _meterArchiveItems, value);
                RaisePropertyChanged(nameof(DataItems));
            }
        }

        public TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberAndKindItem> ArchiveDeleteCommand { get; }
        private async Task DeleteSelectedtemAsync(DataArchiveGroupedByModelAndSerialNumberAndKindItem meter)
        {
            var choice = await Navigation.ShowQuestionAsync("General_Attention".GetClientResource(), "MessageAskContinueWithDeleteDataArchiveItems".GetClientResource());

            if (choice == TrnMessageBoxResult.Yes)
            {
                CancellationToken cancellationToken = CancellationToken.None;
                IsBusy = true;
                try
                {
                    using (UnitOfWork.HoldConnection())
                    {
                        await UnitOfWork.TransactionalAsync(async inTransaction =>
                        {
                            var operatorId = UnitOfWork.Context.User.OperatorId;

                            if (meter.IsDeviceEventsRawData)
                            {
                                await UnitOfWork.DbService.DeleteDeviceEventsRawDataAsync(operatorId, meter.ModelKind.Value, meter.SerialNumber, meter.EventQueue, cancellationToken).ConfigureAwait(false);
                                return;
                            }

                            if (meter.IsDeviceReadingsRawData)
                            {
                                await UnitOfWork.DbService.DeleteDeviceReadingsRawDataAsync(operatorId, meter.ModelKind.Value, meter.SerialNumber, meter.MeasureKind, cancellationToken).ConfigureAwait(false);
                                return;
                            }

                            if (meter.IsDeviceTracesRawData)
                            {
                                await UnitOfWork.DbService.DeleteDeviceTracesRawDataAsync(operatorId, meter.ModelKind.Value, meter.SerialNumber, meter.MeasureKind, cancellationToken).ConfigureAwait(false);
                                return;
                            }
                        },
                    afterCommit =>
                    {
                        return BindAsync();
                    });
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(ex);
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        public TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberAndKindItem> ArchiveDataDetailCommand { get; }
        private async Task NavigateToSelectedItem(DataArchiveGroupedByModelAndSerialNumberAndKindItem meter)
        {
            try
            {
                var parameters = new TrnViewParameters
                {
                    { ViewsConstants.PageContentKey, meter }
                };
                await Navigation.NavigateAsync(nameof(DataArchiveModelAndSerialNumberAndKindPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }
}
