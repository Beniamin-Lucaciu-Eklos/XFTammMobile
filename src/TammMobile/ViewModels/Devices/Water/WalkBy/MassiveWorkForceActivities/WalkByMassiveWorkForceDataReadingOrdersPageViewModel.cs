using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile;
using TammMobile.Core.Activities;
using TammMobile.Core.Data;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;

namespace TammMobile.ViewModels.Devices.Water.WalkBy.MassiveWorkForceActivities
{
    //TODO REFACTOR LOCALIZATION STRINGS 
    public class WalkByMassiveWorkForceDataReadingOrdersPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private MassiveWorkForceDataReadingManager _manager;

        public TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel> NavigateToOrderExecutionCommand { get; }
        public TrnTaskDelegateCommand UploadCommand { get; }
        public TrnTaskDelegateCommand DownloadCommand { get; }
        public TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel> CancelCampaignCommand { get; }
        public TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel> EditCampaignNotesCommand { get; }

        public TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel> ToggleItemSelectionCommand { get; }

        public WalkByMassiveWorkForceDataReadingOrdersPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            UploadCommand = new TrnTaskDelegateCommand(UploadAsync);
            DownloadCommand = new TrnTaskDelegateCommand(DownloadAsync);

            ToggleItemSelectionCommand = new TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel>(item => ToggleItemSelection(item));

            NavigateToOrderExecutionCommand = new TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel>
           (
               async x => await PerformOrderIfNeededAsync(x)
           );

            CancelCampaignCommand = new TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel>(campaign => CancelCampaignAsync(campaign));
            EditCampaignNotesCommand = new TrnTaskDelegateCommand<WalkByMassiveWorkForceDataReadingOrderViewModel>(campaign => EditCampaignNotesAsync(campaign));


        }

        //TMBL [CR] move this to a mocked manager
#if DEBUG_TEST_FEATURES
        void GenerateMockData()
        {
            IsBusy = true;
            Bogus.Randomizer.Seed = new Random(8675309);
            var testData = new Bogus.Faker<DbMassiveWorkForceDataReadingOrder>("it")
                .RuleFor(u => u.ExternalId, f => f.Random.AlphaNumeric(10))
                .RuleFor(u => u.ExternalCode, f => f.Lorem.Sentence())
                .RuleFor(u => u.WorkOrderData, f => f.Lorem.Sentence())
                .RuleFor(u => u.Status, f => f.PickRandom<MassiveWorkForceDataReadingOrderStatus>())
                .RuleFor(u => u.DueDate, f => f.Date.Future())
                .RuleFor(u => u.PercentageCompletionThreshold, f => f.Random.Int(0, 100));
            var orders = new List<WalkByMassiveWorkForceDataReadingOrderViewModel>();

            for (int i = 0; i < 100; i++)
                orders.Add(new WalkByMassiveWorkForceDataReadingOrderViewModel(testData.Generate()));

            Orders = orders;
            IsBusy = false;

        }
#endif

        private void ToggleItemSelection(WalkByMassiveWorkForceDataReadingOrderViewModel vm)
        {
            vm.IsSelected = !vm.IsSelected;

        }

        private List<WalkByMassiveWorkForceDataReadingOrderViewModel> _orders;
        public List<WalkByMassiveWorkForceDataReadingOrderViewModel> Orders
        {
            get => _orders;
            set => SetProperty(ref _orders, value);
        }

        private bool _isSearchBarVisible;
        public bool IsSearchBarVisible
        {
            get => _isSearchBarVisible;
            set => SetProperty(ref _isSearchBarVisible, value);
        }

        protected override void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            _ = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
                BeginInvokeOnMainThread(async () =>
                {
                    await BindAsync();
                    Validate();
                });
            });
        }

        protected override void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedFrom(parameters);
        }

        //TMBL Nav WorkForceOrder
        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                _manager = new MassiveWorkForceDataReadingManager(UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task BindAsync()
        {
            using (MaskChanges())
            {
                Title = "WorkForceActivitiesPageTitle".GetClientResource();

                IsSearchBarVisible = false;

                await LoadMassiveWorkForceDataReadingOrdersAsync(CancellationToken.None);
            }
        }

        private async Task LoadMassiveWorkForceDataReadingOrdersAsync(CancellationToken cancellationToken)
        {
            try
            {
                IsBusy = true;
                Orders = new List<WalkByMassiveWorkForceDataReadingOrderViewModel>();

                await _manager.LoadNotSynchronizedAsync(cancellationToken);
                var notSentActivities = _manager.Activities;

                IOrderedEnumerable<DbMassiveWorkForceDataReadingOrder> mwfOrdersWithoutDueDate = notSentActivities
                                                                                        .Where(x => x.DueDate is null)
                                                                                        .OrderBy(x => x.CreationDate)
                                                                                        .ThenBy(x => x.ExternalId);
                IOrderedEnumerable<DbMassiveWorkForceDataReadingOrder> mwfOrdersOrderByDueDate = notSentActivities
                                                                                        .Where(x => x.DueDate is not null)
                                                                                        .OrderBy(x => x.DueDate)
                                                                                        .ThenBy(x => x.ExternalId);

                var wfActivitiesOrdered = mwfOrdersOrderByDueDate?.Concat(mwfOrdersWithoutDueDate) ?? mwfOrdersWithoutDueDate;

                var ordersViewModels = wfActivitiesOrdered/*.Where(x=>x.Status== MassiveWorkForceDataReadingOrderStatus.New)*/.Select(x => new WalkByMassiveWorkForceDataReadingOrderViewModel(x)).ToList();

                Orders = ordersViewModels;

                foreach (var order in Orders)
                {
                    order.Activities = (await _manager.LoadOrderActivitiesAsync(order.Order.WorkOrder.Id, cancellationToken)).ToList();
                }

#if DEBUG_TEST_FEATURES
                //TMBL [CR] put under IsCommDemo
                if (Orders.Count == 0)
                    GenerateMockData();
#endif
                IsBusy = false;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        private async Task CancelCampaignAsync(WalkByMassiveWorkForceDataReadingOrderViewModel selectedCampaign)
        {
            using (MaskChanges())
            {
                try
                {

                    string message = "MessageMassiveWorkForceCancelConfirm".GetClientResource();
                    string title = "WalkByPageTitle".GetClientResource();
                    TrnMessageBoxResult result = await Navigation.ShowQuestionAsync(Title, message);
                    if (result == TrnMessageBoxResult.No)
                        return;


                    selectedCampaign.Order.Status = MassiveWorkForceDataReadingOrderStatus.Cancelled;

                    using (UnitOfWork.HoldConnection())
                    {
                        await UnitOfWork.DbService.UpdateMassiveWorkForceDataReadingOrderAsync(selectedCampaign.Order, CancellationToken.None);
                    }

                    selectedCampaign.RaiseActivityChanged();
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
                }
            }
        }

        private async Task EditCampaignNotesAsync(WalkByMassiveWorkForceDataReadingOrderViewModel vm)
        {
            using (MaskChanges())
            {
                try
                {
                    var currentActivityNoteInfo = new WorkForceActivityNoteInfo
                    {
                        NotesForOperator = vm.Order.NotesForOperator,
                        OperatorNotes = vm.Order.OperatorNotes,
                        ExternalId = vm.Order.ExternalId
                    };

                    var activityNoteDialogResult = await Navigation.ShowWorkForceActivityNoteDialogAsync(currentActivityNoteInfo);

                    var activityNoteInfo = activityNoteDialogResult.Outcome;
                    if (activityNoteInfo is not null)
                        await UpdateMassiveWorkForceDataReadingOrderIfNeededAsync(activityNoteInfo, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
                }
            }
        }

        private async Task UpdateMassiveWorkForceDataReadingOrderIfNeededAsync(IWorkForceActivityNoteInfo activityNoteInfo, CancellationToken cancellationToken)
        {
            try
            {
                if (!activityNoteInfo.ExternalId.IsNullOrWhiteSpace() && activityNoteInfo.SaveRequested)
                {
                    var wa = Orders.FirstOrDefault(x => x.Order.ExternalId == activityNoteInfo.ExternalId);
                    wa.Order.OperatorNotes = activityNoteInfo.OperatorNotes;
                    using (UnitOfWork.HoldConnection())
                    {
                        await UnitOfWork.DbService.UpdateMassiveWorkForceDataReadingOrderAsync(wa.Order, cancellationToken);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private async Task DownloadAsync()
        {
            try
            {
                var title = "General_WorkForceActivitiesDownload".GetClientResource();
                await Navigation.ShowProgressAsync(new TrnTask<TrnDataOutcomeStatus>(title, async task =>
                {
                    var outcome = await _manager.DownloadAsync(task.CancellationToken);

                    var sbMessage = new TrnStringBuilder();

                    switch (outcome.Status)
                    {
                        case TrnDataOutcomeStatus.PartialSuccess:
                            sbMessage.AddFormat("Message_AcquiredItemsMask".GetClientResource(), outcome.SuccessfulItems.Count)
                                        .AddLine()
                                        .AddFormat("Message_NotAcquiredItemsMask".GetClientResource(), outcome.FailedItems.Count);
                            break;

                        case TrnDataOutcomeStatus.Success:
                            sbMessage.AddFormat("Message_AcquiredItemsMask".GetClientResource(), outcome.SuccessfulItems.Count);
                            break;

                        default:
                            sbMessage.Add("Message_AcquiredZeroItems".GetClientResource());
                            break;
                    }

                    await BindAsync();
                    Validate();

                    TrnToastEvent.ResolveAndPublish(sbMessage);
                    return new TrnTaskOutcome<TrnDataOutcomeStatus>(outcome.Status);
                },
                UnitOfWork.Logger),
                UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }


        //TMBL WRKF Upload ViewModel
        private async Task UploadAsync()
        {
            try
            {
                var title = "General_WorkForceActivitiesUpload".GetClientResource();
                await Navigation.ShowProgressAsync(new TrnTask(title, async task =>
                {
                    var sbMessage = new TrnStringBuilder();

                    var outcome = await _manager.UploadAsync(task.CancellationToken);

                    if (outcome.Status != TrnDataOutcomeStatus.Error)
                    {
                        if (!outcome.IsEmpty)
                        {
                            if (outcome.SuccessfulItems.Count > 0)
                            {
                                sbMessage.Add(string.Format("Message_ProcessedItemsMask".GetClientResource(), outcome.SuccessfulItems.Count));
                            }

                            if (outcome.FailedItems.Count > 0)
                            {
                                sbMessage.If(x => x.Length > 0, x => x.AddLine());
                                sbMessage.Add(string.Format("Message_NotProcessedItemsMask".GetClientResource(), outcome.FailedItems.Count));
                                sbMessage.AddLine();
                                sbMessage.Add($"({outcome.FailedItems[0].Error.ErrorMessage})");
                            }
                        }
                        else
                        {
                            sbMessage.Add("Message_ProcessedZeroItems".GetClientResource());
                        }

                        await BindAsync();
                        Validate();

                        TrnToastEvent.ResolveAndPublish(sbMessage);

                        return new TrnTaskOutcome<bool>(true);
                    }
                    else
                    {
                        throw outcome.Exception;
                    }
                }, null, null, CancellationToken.None,
                UnitOfWork.Logger),
                UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task PerformOrderIfNeededAsync(WalkByMassiveWorkForceDataReadingOrderViewModel orderViewModel)
        {
            try
            {
                var order = orderViewModel.Order;
                if (order.Status == MassiveWorkForceDataReadingOrderStatus.Completed ||
                      order.Status == MassiveWorkForceDataReadingOrderStatus.Cancelled ||
                      order.Status == MassiveWorkForceDataReadingOrderStatus.Failed)
                    return;
                using (MaskNavigation())
                {
                    await Navigation.NavigateToWalkByMassiveWorkForceDataReadingOrderPageAsync(order);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

    }
}

