using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Events;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.DataArchive
{
    public class DataArchiveSummaryViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public DataArchiveSummaryViewModel(ITrnNavigationService navigationService,
                                            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                            Func<Task> navigateToDataArchive)
          : base(navigationService, uowFactory)
        {
            DataArchiveCommand = new TrnTaskDelegateCommand(navigateToDataArchive);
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

        public async Task BindAsync()
        {
            try
            {
                var dbService = UnitOfWork.DbService;
                var operatorId = UnitOfWork.Context.User.OperatorId;

                CancellationToken cancellationToken = CancellationToken.None;

                using (UnitOfWork.HoldConnection())
                {
                    int eventsCount = await dbService.GetDeviceEventsCountAsync(operatorId, null, cancellationToken);
                    int eventsToSendCount = await dbService.GetDeviceEventsCountAsync(operatorId, true, cancellationToken);

                    int tracesCount = await dbService.GetDeviceTracesCountAsync(operatorId, null, cancellationToken);
                    int tracesToSendCount = await dbService.GetDeviceTracesCountAsync(operatorId, true, cancellationToken);

                    int readingsCount = await dbService.GetDeviceReadingsCountAsync(operatorId, null, cancellationToken);
                    int readingsToSendCount = await dbService.GetDeviceReadingsCountAsync(operatorId, true, cancellationToken);

                    TotalItems = eventsCount + tracesCount + readingsCount;
                    TotalToSendItems = eventsToSendCount + tracesToSendCount + readingsToSendCount;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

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

        public bool IsDataArchiveVisible { get => Enabled && TotalItems > 0; }

        public bool IsSynchronizeVisible { get => Enabled && TotalToSendItems > 0; }

        private bool _enabled;
        public bool Enabled
        {
            get => _enabled;
            set
            {
                if (SetProperty(ref _enabled, value))
                {
                    RaisePropertyChanged(nameof(IsDataArchiveVisible));
                    RaisePropertyChanged(nameof(IsSynchronizeVisible));
                }
            }
        }

        private long _totalItems;
        public long TotalItems
        {
            get => _totalItems;
            set
            {
                if (SetProperty(ref _totalItems, value))
                {
                    RaisePropertyChanged(nameof(IsDataArchiveVisible));
                }
            }
        }

        private long _totalToSendItems;
        public long TotalToSendItems
        {
            get => _totalToSendItems;
            set
            {
                if (SetProperty(ref _totalToSendItems, value))
                {
                    RaisePropertyChanged(nameof(IsSynchronizeVisible));
                }
            }
        }

        public TrnTaskDelegateCommand DataArchiveCommand { get; protected set; }

        public TrnTaskDelegateCommand SynchronizeCommand { get; private set; }
    }
}
