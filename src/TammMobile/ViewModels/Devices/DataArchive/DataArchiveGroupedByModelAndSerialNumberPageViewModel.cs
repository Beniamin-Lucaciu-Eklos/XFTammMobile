using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data.Model;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Events;
using TammMobile.Resources;
using TammMobile.Views;
using TammMobile.Views.Devices.DataArchive;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.DataArchive
{
    public class DataArchiveGroupedByModelAndSerialNumberPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public DataArchiveGroupedByModelAndSerialNumberPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            ArchiveDeleteCommand = new TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberItem>(DeleteSelectedItemAsync);

            ArchiveDetailCommand = new TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberItem>(NavigateToSelectedItem);

            SynchronizeCommand = new TrnTaskDelegateCommand(SynchronizeAsync);

            //TMBL [DataArchive]
            TMContentEvent.ResolveAndSubscribeAsync(async payload =>
            {
                if (payload.TargetContent == TMContentEvent.DataArchiveTargetContent && payload.RefreshRequested)
                {
                    await BindAsync();
                }
            });
        }

        private async Task DeleteSelectedItemAsync(DataArchiveGroupedByModelAndSerialNumberItem meter)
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
                            await UnitOfWork.DbService.DeleteDeviceEventsRawDataAsync(operatorId, meter.ModelKind.Value, meter.SerialNumber, null, cancellationToken);
                            await UnitOfWork.DbService.DeleteDeviceReadingsRawDataAsync(operatorId, meter.ModelKind.Value, meter.SerialNumber, null, cancellationToken);
                            await UnitOfWork.DbService.DeleteDeviceTracesRawDataAsync(operatorId, meter.ModelKind.Value, meter.SerialNumber, null, cancellationToken);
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

        private async Task NavigateToSelectedItem(DataArchiveGroupedByModelAndSerialNumberItem meter)
        {
            try
            {
                var parameters = new TrnViewParameters();
                parameters.Add(ViewsConstants.PageContentKey, meter);
                await Navigation.NavigateAsync(nameof(DataArchiveGroupedByModelAndSerialNumberAndKindPage), parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected override async void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "MenuDataArchive".GetClientResource();

                base.OnInitialize(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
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
                var dbEvents = await UnitOfWork.DbService.SearchDeviceEventsForDataArchiveGroupedByModelAndSerialNumberAsync(operatorId, cancellationToken);

                var dbTraces = await UnitOfWork.DbService.SearchDeviceTracesForDataArchiveGroupedByModelAndSerialNumberAsync(operatorId, cancellationToken);

                var dbReadings = await UnitOfWork.DbService.SearchDeviceReadingsForDataArchiveGroupedByModelAndSerialNumberAsync(operatorId, cancellationToken);

                var meterArchiveItems = new List<DbDataArchiveGroupedByModelAndSerialNumberItem>();
                meterArchiveItems.AddRange(dbEvents);
                meterArchiveItems.AddRange(dbTraces);
                meterArchiveItems.AddRange(dbReadings);

                var groupedMeterAchiveItems = meterArchiveItems
                                                .GroupBy(x => new { x.ModelKind, x.SerialNumber })
                                                .Select(g => new DataArchiveGroupedByModelAndSerialNumberItem
                                                {
                                                    ModelKind = new TrnUIEnumValue<DeviceModelKind>(g.Key.ModelKind, UnitOfWork.Resources),
                                                    SerialNumber = g.Key.SerialNumber,
                                                    Count = g.Sum(x => x.Count),
                                                    SentItemsCount = g.Sum(x => x.SentItemsCount)
                                                })
                                                .ToList();

                MeterArchiveItems = groupedMeterAchiveItems;
            }
        }

        private List<DataArchiveGroupedByModelAndSerialNumberItem> _meterArchiveItems;
        public List<DataArchiveGroupedByModelAndSerialNumberItem> MeterArchiveItems
        {
            get => _meterArchiveItems;
            set
            {
                SetProperty(ref _meterArchiveItems, value);
                RaisePropertyChanged(nameof(MeterArchiveItems));
            }
        }

        public TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberItem> ArchiveDetailCommand { get; }

        public TrnTaskDelegateCommand<DataArchiveGroupedByModelAndSerialNumberItem> ArchiveDeleteCommand { get; }

        public TrnTaskDelegateCommand SynchronizeCommand { get; private set; }

        private async Task SynchronizeAsync()
        {
            try
            {
                using (MaskNavigation())
                {
                    TrnTaskOutcome<bool> outcome = await UnitOfWork.SynchronizeDataArchiveWithMdmAsync(Navigation);

                    if (outcome?.IsSuccess ?? false)
                    {
                        await Navigation.ShowMessageAsync(Resources.Client.Resources.General_Synchronization,
                            "General_SynchronizationFinished".GetClientResource());
                    }
                    else if ((!outcome?.Canceled ?? false) && outcome?.Exception is not null)
                    {
                        await Navigation.ShowErrorAsync(Resources.Client.Resources.General_Synchronization, outcome.Exception.Message);
                    }
                }

                //TMBL [DataArchive]
                TMContentEvent.ResolveAndPublish
                (
                    new TMContentEventPayload
                    {
                        TargetContent = TMContentEvent.DataArchiveTargetContent,
                        RefreshRequested = true
                    }
                );
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }
}
