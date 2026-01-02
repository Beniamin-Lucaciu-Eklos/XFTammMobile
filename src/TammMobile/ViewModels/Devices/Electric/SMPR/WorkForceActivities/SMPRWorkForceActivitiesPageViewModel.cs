using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Mdm.WorkOrders;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities
{
    public class SMPRWorkForceActivitiesPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private WorkForceActivitiesManager _manager;

        public SMPRWorkForceActivitiesPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            ToggleSearchBarCommand = new TrnTaskDelegateCommand(ToggleSearchBar);

            SearchWorkForceActivitiesCommand = new TrnTaskDelegateCommand<string>(async searchWorkForceActivityTerm =>
            {
                try
                {
                    WorkForceActivities = _manager.Search(searchWorkForceActivityTerm)
                                                    .Select(x => new SMPRWorkForceActivityViewModel(x)).ToList();
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(ex);
                }
            });

            NavigateToActivityExecutionCommand = new TrnTaskDelegateCommand<DbWorkForceActivity>
            (
                async x => await PerformActivityIfNeededAsync(x, CancellationToken.None)
            );

            UploadCommand = new TrnTaskDelegateCommand(UploadAsync);
            DownloadCommand = new TrnTaskDelegateCommand(DownloadAsync);
            AddCommand = new TrnTaskDelegateCommand(ExecuteAddCommandAsync);

            ToggleItemSelectionCommand = new TrnTaskDelegateCommand<SMPRWorkForceActivityViewModel>(item => ToggleItemSelection(item));
            OpenActivityNoteCommand = new TrnTaskDelegateCommand<SMPRWorkForceActivityViewModel>(item => OpenActivityNoteAsync(item));

            WorkForceActivities = null;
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

                _manager = new WorkForceActivitiesManager(UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        //TMBL WRKF Activity Result
        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            await StartInvokeOnMainThreadAsync(() => OnNavigatedToAsync(parameters));
        }

        private async Task OnNavigatedToAsync(ITrnNavigationParameters parameters)
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                using (MaskNavigation())
                {
                    base.OnNavigatedTo(parameters);

                    if (parameters.ContainsKey(nameof(AppToAppOutcomingData)))
                    {
                        var outcoming = parameters.GetValue<AppToAppOutcomingData>(nameof(AppToAppOutcomingData));

                        var activity = outcoming.Activities.FirstOrDefault();

                        if (activity is not null)
                        {
                            var incoming = parameters.GetValue<AppToAppIncomingData>(nameof(AppToAppIncomingData));

                            if (incoming.Origin == WorkForceActivityOrigin.App)
                            {
                                if (outcoming.Result == AppToAppExecutionResult.Executed)
                                {
                                    if (activity.Result == (int)TammMobileActivityResult.Success)
                                    {
                                        var now = DateTime.Now;
                                        var incomingWorkOrder = incoming.WorkOrder.SerializeAsJson(UnitOfWork.Context);
                                        //TMBL WRKF DbWorkForceActivity
                                        var dbActivity = new DbWorkForceActivity
                                        {
                                            Id = DateTime.Now.PackDateTimeyyyyMMddHHmmss(),
                                            ExternalId = activity.WorkOrder.ExternalId,
                                            Code = activity.WorkOrder.Code,
                                            Origin = WorkForceActivityOrigin.App,
                                            CreationDate = now,
                                            DeviceSerialNumber = activity.DeviceData?.Parameters?.SerialNumber,
                                            OperatorId = UnitOfWork.Context.User.OperatorId,
                                            Status = WorkForceActivityStatus.Completed,
                                            SupplyPointCode = activity.DeviceData?.Parameters?.SupplyPointCode,
                                            WorkOrderData = incomingWorkOrder,
                                            OutcomeData = (new List<TammMobileActivityOutcomeV1> { activity }).SerializeAsJson(UnitOfWork.Context),
                                            SentDate = null,
                                            LinkedExternalId = null
                                        };

                                        using (UnitOfWork.HoldConnection())
                                        {
                                            int nextCounter = UnitOfWork.DbService.IncrementCounter(UnitOfWork.Context.Application.Options.AppActivityLastCounter);

                                            await UnitOfWork.TransactionalAsync(async inTransaction =>
                                            {
                                                await UnitOfWork.DbService.CreateDbWorkForceActivityAsync(dbActivity, cancellationToken);
                                                await UnitOfWork.DbService.SaveCounterAsync(nextCounter, cancellationToken);
                                            });
                                        }
                                    }
                                }
                            }
                            else
                            {
                                var wa = _manager.Activities.Where(w => w.ExternalId == activity.WorkOrder.ExternalId).FirstOrDefault();
                                if (wa is not null)
                                {
                                    wa.OutcomeData = (new List<TammMobileActivityOutcomeV1> { activity }).SerializeAsJson(UnitOfWork.Context);
                                    wa.OperatorNotes = parameters.GetValue<string>(nameof(DbWorkForceActivity.OperatorNotes));

                                    using (UnitOfWork.HoldConnection())
                                    {
                                        await UnitOfWork.TransactionalAsync(async inTransaction =>
                                        {
                                            if (parameters.ContainsKey(nameof(WorkForceActivityStatus.WithDrawal)))
                                            {
                                                wa.Status = WorkForceActivityStatus.WithDrawal;
                                            }
                                            else
                                            {
                                                if (outcoming.Result == AppToAppExecutionResult.Executed)
                                                {
                                                    if (activity.Result == (int)TammMobileActivityResult.NotExecuted)
                                                    {
                                                        wa.Status = WorkForceActivityStatus.Failed;
                                                    }
                                                    else if (activity.Result == (int)TammMobileActivityResult.Failed)
                                                    {
                                                        wa.Status = WorkForceActivityStatus.Failed;
                                                    }
                                                    else
                                                    {
                                                        wa.Status = WorkForceActivityStatus.Completed;
                                                    }
                                                }
                                                else if (outcoming.Result == AppToAppExecutionResult.Canceled)
                                                {
                                                    wa.Status = WorkForceActivityStatus.New;
                                                }
                                            }

                                            await UnitOfWork.DbService.UpdateWorkForceActivityAsync(wa, cancellationToken);
                                        });
                                    }
                                }
                            }
                        }

                        await BindAsync();
                        Validate();
                    }
                    else
                    {
                        await BindAsync();
                        Validate();
                    }
                }

#if DEBUG_TEST_FEATURES
                //TMBL Navigation WorkForce Debug Targets
                var targets = UnitOfWork.Context.Application.DebugOptions.Targets;
                if (targets.Enabled)
                {
                    if (targets.GetFlag(Core.Debugging.TMDebugTarget.WorkForceDemoInstallationWithTariffConfigurations))
                    {
                        //await CreateAndPerformDemoInstallationWithTariffConfigurationsActivityAsync();
                    }
                }
#endif
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task BindAsync()
        {
            using (MaskChanges())
            {
                Title = "WorkForceActivitiesPageTitle".GetClientResource();

                IsSearchBarVisible = false;

                await LoadActivitiesAsync(CancellationToken.None);
            }
        }

        private async Task LoadActivitiesAsync(CancellationToken cancellationToken)
        {
            IsBusy = true;
            WorkForceActivities = null;

            await _manager.LoadNotSynchronizedAsync(cancellationToken);
            var notSentActivities = _manager.Activities;

            IOrderedEnumerable<DbWorkForceActivity> wfActivitiesWithoutDueDate = notSentActivities
                                                                                    .Where(x => x.DueDate is null)
                                                                                    .OrderBy(x => x.CreationDate)
                                                                                    .ThenBy(x => x.ExternalId);
            IOrderedEnumerable<DbWorkForceActivity> wfActivitiesOrderByDueDate = notSentActivities
                                                                                    .Where(x => x.DueDate is not null)
                                                                                    .OrderBy(x => x.DueDate)
                                                                                    .ThenBy(x => x.ExternalId);

            var wfActivitiesOrdered = wfActivitiesOrderByDueDate?.Concat(wfActivitiesWithoutDueDate) ?? wfActivitiesWithoutDueDate;

            var activityViewModels = wfActivitiesOrdered.Select(x => new SMPRWorkForceActivityViewModel(x)).ToList();

            WorkForceActivities = activityViewModels;
            IsBusy = false;
        }

        //TMBL Device Activity Create DWO
        private async Task CreateAndPerformEmergencyInstallationActivityAsync(CancellationToken cancellationToken)
        {
            try
            {
                ITrnMobileUser currentUser = UnitOfWork.Context.User;

                TammMobileWorkOrderV1 mobWorkOrder = new TammMobileWorkOrderV1();
                TammMobileWorkOrderDeviceV1 mobAdditionalDevice = new TammMobileWorkOrderDeviceV1();
                TammMobileDeviceSecurityKeysV1 mobAdditionalDeviceSecurityKeys = new TammMobileDeviceSecurityKeysV1
                {
                    Token = UnitOfWork.Context.Application.SoftwareOptions.Find(currentUser.CompanyId, MdmSwSettingConstants.TammMobileParamCodeForDeviceSecurityKeyToken)?.Value,
                };

                using (UnitOfWork.HoldConnection())
                {
                    var userCompany = await UnitOfWork.DbService.LoadCompanyAsync(currentUser.CompanyId, cancellationToken);

                    mobWorkOrder.CompanyId = currentUser.CompanyId;

                    int nextCounter = UnitOfWork.DbService.IncrementCounter(UnitOfWork.Context.Application.Options.AppActivityLastCounter);
                    mobWorkOrder.ExternalId = UnitOfWork.DbService.BuildOnDemandExternalId(userCompany.InternalId, nextCounter);
                }

                mobWorkOrder.ExternalActivityCode = null;
                mobWorkOrder.Code = MdmWorkOrderCode.EmergencyInstallation;
                mobWorkOrder.Service = MdmServiceKind.Electric;

                mobAdditionalDevice.SecurityKeys = mobAdditionalDeviceSecurityKeys;
                mobWorkOrder.AdditionalDevice = mobAdditionalDevice;

                var incomingData = new AppToAppIncomingData(WorkForceActivityOrigin.App)
                {
                    ActivityCode = MdmCommandCode.Installation,
                    WorkOrder = mobWorkOrder,
                };

                var outcomingData = AppToApp.BuildOutcome(incomingData, UnitOfWork.Context);

                var activityPageParameters = ActivityPagesHelper.BuildActivityPageParameters(incomingData, outcomingData, UnitOfWork);

                string activityPageName = ActivityPagesHelper.GetWorkOrderActivityPage(incomingData.ActivityCode,
                                                                                        incomingData.WorkOrder);
                if (!activityPageName.IsNullOrWhiteSpace())
                {

                    await Navigation.NavigateToWorkForceActivityPageAsync(activityPageName, activityPageParameters);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL Device Activity Create DiagnosticReset
        private async Task CreateAndPerformDiagnosticResetActivityAsync(CancellationToken cancellationToken)
        {
            try
            {
                ITrnMobileUser currentUser = UnitOfWork.Context.User;

                TammMobileWorkOrderV1 mobWorkOrder = new TammMobileWorkOrderV1();
                TammMobileWorkOrderDeviceV1 mobDevice = new TammMobileWorkOrderDeviceV1();
                TammMobileDeviceSecurityKeysV1 mobDeviceSecurityKeys = new TammMobileDeviceSecurityKeysV1
                {
                    Token = UnitOfWork.Context.Application.SoftwareOptions
                                        .Find(currentUser.CompanyId, MdmSwSettingConstants.TammMobileParamCodeForDeviceSecurityKeyToken)?.Value,
                };

                using (UnitOfWork.HoldConnection())
                {
                    var userCompany = await UnitOfWork.DbService.LoadCompanyAsync(currentUser.CompanyId, cancellationToken);

                    mobWorkOrder.CompanyId = currentUser.CompanyId;

                    int nextCounter = UnitOfWork.DbService.IncrementCounter(UnitOfWork.Context.Application.Options.AppActivityLastCounter);
                    mobWorkOrder.ExternalId = UnitOfWork.DbService.BuildOnDemandExternalId(userCompany.InternalId, nextCounter);
                }

                mobWorkOrder.ExternalActivityCode = null;
                mobWorkOrder.Code = MdmWorkOrderCode.DeviceReprogramming;
                mobWorkOrder.ActivityCodes = new List<string>() { MdmCommandCode.DiagnosticsReset };
                mobWorkOrder.Service = MdmServiceKind.Electric;

                mobDevice.SecurityKeys = mobDeviceSecurityKeys;
                mobWorkOrder.Device = mobDevice;

                var incomingData = new AppToAppIncomingData(WorkForceActivityOrigin.App)
                {
                    ActivityCode = MdmCommandCode.DiagnosticsReset,
                    WorkOrder = mobWorkOrder,
                };

                var outcomingData = AppToApp.BuildOutcome(incomingData, UnitOfWork.Context);

                var activityPageParameters = ActivityPagesHelper.BuildActivityPageParameters(incomingData, outcomingData, UnitOfWork);

                string activityPageName = ActivityPagesHelper.GetWorkOrderActivityPage(incomingData.ActivityCode,
                                                                                        incomingData.WorkOrder);
                if (!activityPageName.IsNullOrWhiteSpace())
                {
                    await Navigation.NavigateToWorkForceActivityPageAsync(activityPageName, activityPageParameters);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL Device Activity Perform
        private async Task PerformActivityIfNeededAsync(DbWorkForceActivity wkForceActivity, CancellationToken cancellationToken)
        {
            try
            {
                using (MaskNavigation())
                {
                    if (wkForceActivity.Status != WorkForceActivityStatus.Completed)
                    {
                        DbWorkForceActivity activityToPerform = wkForceActivity;

                        AppToAppIncomingData incomingData;

                        using (UnitOfWork.HoldConnection())
                        {
                            if (!wkForceActivity.LinkedExternalId.IsNullOrWhiteSpace())
                            {
                                var linkedActivities = await UnitOfWork.DbService.SearchWorkForceActivitiesAsync(wkForceActivity.OperatorId, wkForceActivity.LinkedExternalId, cancellationToken);

                                if (linkedActivities.Count() == 1)
                                {
                                    var linkedActivity = linkedActivities.First();
                                    if (linkedActivity.Status == WorkForceActivityStatus.New)
                                    {
                                        //DEBUG CUSTOM MESSAGEBOX
                                        var answerResult = await Navigation.ShowMessageAsync(
                                                        "General_Attention".GetClientResource(),
                                                        string.Format("General_MsgWorkForceActivityChooseActivityDialogMask".GetClientResource(), linkedActivity.ExternalId),
                                                        TrnMessagBoxKind.YesNo,
                                                        "General_QuestionPerformRemoval".GetClientResource(),
                                                        "General_MsgContinueWithInstallation".GetClientResource());

                                        bool isRemovalToPerform = answerResult == TrnMessageBoxResult.No;
                                        if (isRemovalToPerform)
                                            activityToPerform = linkedActivity;
                                    }
                                }
                            }

                            incomingData = new AppToAppIncomingData(activityToPerform.Origin)
                            {
                                ActivityCode = activityToPerform.Code,
                                WorkOrder = activityToPerform.WorkOrder,
                            };

                            switch (activityToPerform.Code)
                            {
                                case MdmCommandCode.Removal:
                                    {
                                        if (activityToPerform.ExternalId.Contains("-"))
                                        {
                                            incomingData.MustAcquireReadingsWhenRemoving = true;
                                        }
                                    }
                                    break;

                                case MdmCommandCode.Installation:
                                    {
                                        if (!wkForceActivity.LinkedExternalId.IsNullOrWhiteSpace())
                                        {
                                            var linkedActivities = await UnitOfWork.DbService.SearchWorkForceActivitiesAsync(wkForceActivity.OperatorId, wkForceActivity.LinkedExternalId, cancellationToken);
                                            var removalActivity = linkedActivities.FirstOrDefault(x => x.Code == MdmWorkOrderCode.Removal);

                                            if (removalActivity is not null)
                                            {
                                                var activity = removalActivity.OutcomeActivities?.FirstOrDefault(x => x.ActivityCode == MdmCommandCode.Removal);
                                                if (activity is not null)
                                                {
                                                    incomingData.RemovedDeviceInfo = new TammMobileRemovedDeviceInfo();
                                                    incomingData.RemovedDeviceInfo.CurrentReadings = activity.DeviceData?.Data?.CurrentReadings;
                                                    incomingData.RemovedDeviceInfo.LastBillingReadings = activity.DeviceData?.Data?.LastBillingReadings;
                                                }
                                            }
                                        }
                                    }

                                    break;
                            }

                        }

                        var outcomingData = AppToApp.BuildOutcome(incomingData, UnitOfWork.Context);

                        var activityPageParameters = ActivityPagesHelper.BuildActivityPageParameters(incomingData, outcomingData, UnitOfWork);

                        string activityPageName = ActivityPagesHelper.GetWorkOrderActivityPage(incomingData.ActivityCode,
                                                                                                incomingData.WorkOrder);
                        if (!activityPageName.IsNullOrWhiteSpace())
                        {
                            await Navigation.NavigateAsync(activityPageName, activityPageParameters);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL WRKF Download ViewModel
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

        //TMBL Notes Open 
        private async Task OpenActivityNoteAsync(SMPRWorkForceActivityViewModel vm)
        {
            using (MaskChanges())
            {
                try
                {
                    var currentActivityNoteInfo = new WorkForceActivityNoteInfo
                    {
                        NotesForOperator = vm.Activity.NotesForOperator,
                        OperatorNotes = vm.Activity.OperatorNotes,
                        ExternalId = vm.Activity.ExternalId
                    };

                    var activityNoteDialogResult = await Navigation.ShowWorkForceActivityNoteDialogAsync(currentActivityNoteInfo);

                    var activityNoteInfo = activityNoteDialogResult.Outcome;
                    if (activityNoteInfo is not null)
                        await UpdateWorkForceActivityIfNeededAsync(activityNoteInfo, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
                }
            }
        }

        //TMBL Notes Update
        private async Task UpdateWorkForceActivityIfNeededAsync(IWorkForceActivityNoteInfo activityNoteInfo, CancellationToken cancellationToken)
        {
            try
            {
                if (!activityNoteInfo.ExternalId.IsNullOrWhiteSpace() && activityNoteInfo.SaveRequested)
                {
                    var wa = WorkForceActivities.FirstOrDefault(x => x.Activity.ExternalId == activityNoteInfo.ExternalId);
                    wa.Activity.OperatorNotes = activityNoteInfo.OperatorNotes;
                    using (UnitOfWork.HoldConnection())
                    {
                        await UnitOfWork.DbService.UpdateWorkForceActivityAsync(wa.Activity, cancellationToken);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private Task ToggleSearchBar()
        {
            IsSearchBarVisible = !IsSearchBarVisible;
            return Task.CompletedTask;
        }

        private void ToggleItemSelection(SMPRWorkForceActivityViewModel vm)
        {
            vm.IsSelected = !vm.IsSelected;
        }

        private async Task ExecuteAddCommandAsync()
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                using (MaskNavigation())
                {
                    var workForceActivitiesAddDialogOutcome = await Navigation.ShowWorkForceActivitiesAddMenuAsync();
                    if (workForceActivitiesAddDialogOutcome.Outcome == WorkForceActivityCreationKind.EmergencyInstallation)
                    {
                        await CreateAndPerformEmergencyInstallationActivityAsync(cancellationToken);
                    }
                    else if (workForceActivitiesAddDialogOutcome.Outcome == WorkForceActivityCreationKind.DiagnosticReset)
                    {
                        await CreateAndPerformDiagnosticResetActivityAsync(cancellationToken);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private List<SMPRWorkForceActivityViewModel> _workForceActivities;
        public List<SMPRWorkForceActivityViewModel> WorkForceActivities
        {
            get => _workForceActivities;
            set => SetProperty(ref _workForceActivities, value);
        }

        private bool _isSearchBarVisible;
        public bool IsSearchBarVisible
        {
            get => _isSearchBarVisible;
            set => SetProperty(ref _isSearchBarVisible, value);
        }

        public TrnTaskDelegateCommand ToggleSearchBarCommand { get; }

        public TrnTaskDelegateCommand<string> SearchWorkForceActivitiesCommand { get; }

        public TrnTaskDelegateCommand<DbWorkForceActivity> NavigateToActivityExecutionCommand { get; }

        public TrnTaskDelegateCommand UploadCommand { get; }
        public TrnTaskDelegateCommand AddCommand { get; }

        public TrnTaskDelegateCommand DownloadCommand { get; }
        public TrnTaskDelegateCommand<SMPRWorkForceActivityViewModel> ToggleItemSelectionCommand { get; }

        public TrnTaskDelegateCommand<SMPRWorkForceActivityViewModel> OpenActivityNoteCommand { get; }
        public TrnTaskDelegateCommand ShowActivityWarningPopupCommand { get; }
    }
}