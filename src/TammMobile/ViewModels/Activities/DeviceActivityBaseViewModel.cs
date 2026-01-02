using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Device;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.Tap;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;

namespace TammMobile.ViewModels.Activities
{
    public abstract class DeviceActivityBaseViewModel : TMViewModel<IDeviceUnitOfWork>, IDeviceActivityPerformerViewModel
    {
        private DeviceActivityCode? _activityCode;

        public DeviceActivityBaseViewModel(ITrnNavigationService navigationService,
                                            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                            DeviceActivityCode? activityCode)
            : base(navigationService, uowFactory)
        {
            PendingActivityInfo = new PendingActivityInProgressInfoViewModel(Navigation, uowFactory);

            //ConfigurationImportFileViewModel = new ConfigurationImportFileSelectorViewModel(Navigation);
            //ConfigurationImportFileViewModel.OnImportConfiguration += ConfigurationImportFileViewModel_OnImportConfiguration;

            _activityCode = activityCode;
            ExclusiveAccessQueryCancel = new ManualResetEvent(false);

            CreateCommands();

            IsProceedEnabled = true;
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            LoadActivity();

            //ConfigurationImportFileViewModel.Initialize(parameters);
        }

        //TMBL Device ActivityBase
        protected sealed override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);

                if (UIDeviceRules.IsPendingActivityCountdownSupported(Device.Model))
                {
                    await PendingActivityInfo.StartPendingCountdownIfNeeded(parameters);

                    await StartInvokeOnMainThreadAsync(() => RaisePropertyChanged(nameof(PendingActivityInfo)));
                }

                if (parameters.GetNavigationMode() != NavigationMode.Back)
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

        protected override async void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedFrom(parameters);

                if (UIDeviceRules.IsPendingActivityCountdownSupported(Device.Model))
                {
                    PendingActivityInfo.AddPendingActivityProgressParamsToNavigationParams(parameters);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void LoadActivity()
        {
            //Parent.HideActivityWarning();

            if (_activityCode is not null)
            {
                if (!Stage.ExistsActivity(_activityCode.Value))
                {
                    Activity = Stage.CreateTemporaryActivity(_activityCode.Value);
                }
                else
                {
                    Activity = Stage[_activityCode.Value];
                }

                if (Activity.StartDate is null)
                    Activity.StartDate = DateTime.Now;
            }
        }

        protected async virtual Task BindAsync()
        {
            try
            {
                //TMBL !!!! Events SelectedChangedRequest
                //SelectedChangedRequest.Invoke(new TMContextChangeEventArgs(UnitOfWork.Context));

                ManageRefreshNeed();

                //await ConfigurationImportFileViewModel.BindAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task DisconnectAsync()
        {
            using (var holder = await UnitOfWork.Context.Comm.Communicator.GetExclusiveAccessAsync(this, this))
            {
                await holder.Context.StopBackgroundWorksAsync();

                await DeviceDetector.ForgetIdentifiedDeviceAsync(holder, UnitOfWork.Context.Stage, Constants.DefaultCancelOverallTimeout);
            }
        }

        //TMBL Device Refresh
        public async Task OnNotifyDeviceRefreshContentRequest()
        {
            try
            {
                DeviceActivityBaseViewModel vmActivity = this;
                SequenceModelParam smpRead = vmActivity is not null
                                             ? vmActivity.SequenceModelParamForReading()
                                             : SequenceModelParam.SEQUENCE_DEFAULT;

                IDeviceIdentificationInfo identificationInfo = new DeviceIdentificationInfo(IdentifyReason.Refresh, UnitOfWork.Context.Stage.Device);

                var outcome = await DeviceTasksHelper.IdentifyAndReadDeviceAsync(identificationInfo, smpRead, this, UnitOfWork, Navigation, CancellationToken.None);

                await StartInvokeOnMainThreadAsync(async () =>
                {
                    if (outcome.IsSuccess)
                    {
                        await BindAsync();

                        Validate();
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public Task<ProceedOutcome> ProceedAsync()
        {
            return ProceedAsync(this);
        }

        //TMBL Device Proceed
        public async Task<ProceedOutcome> ProceedAsync(IDeviceActivityPerformerViewModel performer)
        {
            ProceedOutcome result = new ProceedOutcome();

            CancellationToken cancellationToken = CancellationToken.None;

            try
            {
                result.IsValid = Validate();
                if (result.IsValid)
                {
                    try
                    {
                        ProceedEventArgs eBeforeExecute = new ProceedEventArgs(performer.Activity);
                        performer.OnBeforeExecute(eBeforeExecute);

                        if (!eBeforeExecute.Cancel)
                        {
                            UnitOfWork.Logger.WriteInfo(b => b.Add("Performing activity {0} - Start").Add(performer.Activity.Description));

                            ProceedEventArgs eExecutionResult = new ProceedEventArgs(performer.Activity);

                            using (var holder = await UnitOfWork.Context.Comm.Communicator.GetExclusiveAccessAsync(this, this).ConfigureAwait(false))
                            {
                                await holder.Context.PauseBackgroundWorksAsync(Constants.DefaultCancelOverallTimeout, this).ConfigureAwait(false);
                                bool backgroundWorksResumed = false;

                                try
                                {
                                    TrnTaskOutcome<Exception> activityResult;
                                    ITMDevice contextDevice = UnitOfWork.Context.Stage.Device;

                                    bool isDeviceConnected = holder.Context.Adapter?.Device?.CommSessionData?.IsConnected ?? false;

                                    if (!eBeforeExecute.IsSkipIdentification || !isDeviceConnected)
                                    {
                                        IDeviceDetector detector = new DeviceDetector(nameof(ProceedAsync), Navigation, UnitOfWork);

                                        IDeviceIdentificationInfo detectInfo = new DeviceIdentificationInfo(IdentifyReason.Write, contextDevice);

                                        await detector.DetectAndValidateAsync(detectInfo, holder, holder.Context.Communicator);

                                        isDeviceConnected = holder.Context.Adapter?.Device?.CommSessionData?.IsConnected ?? false;
                                    }

                                    if (!isDeviceConnected)
                                    {
                                        await Navigation.ShowErrorAsync(Resources.Comm.Resources.NoDeviceDetected);
                                    }
                                    else
                                    {
                                        if (performer.Activity.StartDate is null)
                                            performer.Activity.StartDate = DateTime.Now;

                                        IDeviceTask tWrite = DeviceActivityTaskFactory.Create(performer.Activity, holder.Context.Adapter);
                                        tWrite.ProgressRequestConfirmation += OnProgressRequestConfirmation;

                                        performer.PrepareActivitySequenceForWriting();
                                        performer.OnSetupActivityForWriting();

                                        string doingTitle = performer.Activity.Code != DeviceActivityCode.DataReadings ? "WritingDevice" : "ReadingDevice";
                                        activityResult = await ExecuteAsync(ResourcesHelper.GetResourceString(doingTitle), tWrite, null);

                                        if (!backgroundWorksResumed)
                                        {
                                            backgroundWorksResumed = true;
                                            await holder.Context.StartOrResumeBackgroundWorksAsync().ConfigureAwait(false);
                                        }

                                        if (performer.Activity.Code != DeviceActivityCode.FirmwareUpdate)
                                        {
                                            if (!activityResult.Canceled || performer.InterestedToPartialResults())
                                            {
                                                if (performer.Activity.Code == DeviceActivityCode.DataReadings
                                                        || performer.Activity.Code == DeviceActivityCode.TotalizersReadings)
                                                {
                                                    await DeviceTasksHelper.ReconciliateDataSearchResultAsync(Navigation,
                                                                                                                UnitOfWork,
                                                                                                                contextDevice,
                                                                                                                performer.Activity.ValuesForWriting,
                                                                                                                cancellationToken)
                                                                                    .ConfigureAwait(false);
                                                }

                                                if (activityResult.Exception is null || performer.InterestedToPartialResults())
                                                {
                                                    UnitOfWork.Logger.WriteInfo(b => b.Add($"ProceedCore activity {Activity.Description}"));

                                                    performer.ReconciliateSequenceResult(performer.Activity.CurrentSequence.Id);

                                                    performer.ReconciliateOrganizer();

                                                    eExecutionResult.IsShowOutputToUser = !activityResult.Canceled;
                                                    await performer.OnExecutionResultAsync(eExecutionResult);

                                                    result.Executed = true;
                                                    result.AreAllCriticalOperationsSuccessfulOrUnapplicable = performer.Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable;

                                                    UnitOfWork.Logger.WriteInfo(b => b.Add($"Performing activity {performer.Activity.Description} - Notify Device Content Changed"));

                                                    await OnDeviceContentChangedAsync();
                                                }
                                                else if (!activityResult.Canceled)
                                                {
                                                    throw activityResult.Exception;
                                                }
                                            }
                                        }
                                        else if (activityResult is null || performer.InterestedToPartialResults())
                                        {
                                            UnitOfWork.Logger.WriteInfo(b => b.Add($"ProceedCore activity {Activity.Description}"));

                                            performer.ReconciliateSequenceResult(performer.Activity.CurrentSequence.Id);

                                            performer.ReconciliateOrganizer();

                                            eExecutionResult.IsShowOutputToUser = true;
                                            await performer.OnExecutionResultAsync(eExecutionResult);

                                            result.Executed = true;
                                            result.AreAllCriticalOperationsSuccessfulOrUnapplicable = performer.Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable;

                                            UnitOfWork.Logger.WriteInfo(b => b.Add($"Performing activity {performer.Activity.Description} - Notify Device Content Changed"));

                                            await OnDeviceContentChangedAsync();
                                        }
                                        else if (activityResult is not null && !activityResult.Canceled)
                                        {
                                            throw activityResult.Exception;
                                        }
                                    }
                                }
                                finally
                                {
                                    if (!backgroundWorksResumed)
                                    {
                                        backgroundWorksResumed = true;
                                        await holder.Context.StartOrResumeBackgroundWorksAsync().ConfigureAwait(false);
                                    }
                                }
                            }

                            if (eExecutionResult.IsShowOutputToUser)
                            {
                                await NotifyActivityResultsToUserAsync(eExecutionResult);
                            }
                        }
                    }
                    finally
                    {
                        performer.OnAfterExecute();
                        UnitOfWork.Logger.WriteInfo(b => b.Add($"Performing activity {performer.Activity.Description} ended"));
                    }
                }
                else
                    RaiseScrollToFirstElementInError();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
                return new ProceedOutcome(false);
            }

            return result;
        }

        public virtual void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            //Riccardo
            if (UnitOfWork.Context.Stage.Device.Model.ProtocolVersion == ProtocolVersion.DLMS_LLSCP_ACTARIS)
                e.IsSkipIdentification = true;
        }

        public virtual IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.Id, true);
            return sequence;
        }

        public virtual void OnSetupActivityForWriting()
        {
        }

        public virtual bool InterestedToPartialResults()
        {
            return false;
        }

        public virtual void OnProgressRequestConfirmation(object sender, TaskProgressRequestConfirmationEventArgs e)
        {
            e.CanContinue = true;
        }

        public virtual Task OnExecutionResultAsync(IDeviceActivityPerformEventArgs e)
        {
            return Task.CompletedTask;
        }

        public virtual void OnAfterExecute()
        {
        }

        public virtual bool Cancel()
        {
            throw new NotImplementedException();
        }

        public virtual void ReconciliateOrganizer()
        {
        }

        protected virtual void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
        }

        public virtual void ReconciliateSequenceResult(SequenceModelParam sequenceId)
        {
            Activity.ReconciliateSequenceResult(sequenceId);
        }

        public void RaiseScrollToFirstElementInError()
        {
        }

        private async Task NotifyActivityResultsToUserAsync(ProceedEventArgs eExecutionResult)
        {
            UnitOfWork.Logger.WriteInfo(b => b.Add($"Performing activity {eExecutionResult.Activity.Description} - Show results"));
            try
            {
                await Navigation.ShowDeviceOperationsOutcomePageAsync(eExecutionResult);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? visibilityAfterInterval)
        {
            return Navigation.ShowProgressAsync(task, UnitOfWork, visibilityAfterInterval);
        }

        public Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? overallTimeout, TimeSpan? visibilityAfterInterval)
        {
            return Navigation.ShowProgressAsync(task, UnitOfWork, visibilityAfterInterval);
        }

        private void LogIdentificationSuccess()
        {
            StringBuilder sb = new StringBuilder();

            ITMDevice device = UnitOfWork.Context.Stage.Device;

            sb.Append("Model:" + device.Model.Kind.ToString());

            if (!device.FirmwareVersion.Value.IsNullOrWhiteSpace())
                sb.Append(", Firmware:" + device.FirmwareVersion.Value);

            if (!device.MetrologicalFirmwareVersion.Value.IsNullOrWhiteSpace())
                sb.Append(", Metrological Firmware:" + device.MetrologicalFirmwareVersion.Value);

            if (!device.NonMetrologicalFirmwareVersion.Value.IsNullOrWhiteSpace())
                sb.Append(", Non Metrological Firmware:" + device.NonMetrologicalFirmwareVersion.Value);

            if (!device.SerialNumber.Value.IsNullOrWhiteSpace())
                sb.Append(", Serial Number:" + device.SerialNumber);

            if (!device.SupplyPointCode.Value.IsNullOrWhiteSpace())
                sb.Append(", SupplyPointCode:" + device.SupplyPointCode.Value);

            UnitOfWork.Logger.WriteInfo(b => b.Add($"IDENTIFICATION SUCCESS: {sb}"));
        }

        protected override void OnResultsChanged([CallerMemberName] string propertyName = null)
        {
            base.OnResultsChanged(propertyName);
        }

        public virtual SequenceModelParam SequenceModelParamForReading()
        {
            return SequenceModelParam.SEQUENCE_DEFAULT;
        }

        protected virtual void ManageRefreshNeed()
        {
            //nothing to do here
        }

        private void CreateCommands()
        {
            RefreshDeviceContentCommand = new TrnTaskDelegateCommand(OnNotifyDeviceRefreshContentRequest);
            ProceedCommand = new TrnTaskDelegateCommand(ProceedAsync).ObservesCanExecute(() => IsProceedEnabled);
        }

        public ITMStage Stage => UnitOfWork.Context.Stage;

        public ITMDevice Device => Stage.Device;

        public IDeviceActivity Activity { get; private set; }

        public bool MustRefreshContent { get; protected set; }

        public string ExclusiveAccessCaller => ToString();

        public TimeSpan? ExclusiveAccessTimeout => TimeSpan.MaxValue;

        public bool ExclusiveAccessSilently => false;

        public ManualResetEvent ExclusiveAccessQueryCancel { get; private set; }

        //public ConfigurationImportFileSelectorViewModel ConfigurationImportFileViewModel { get; protected set; }

        private bool _isProceedEnabled = true;
        public bool IsProceedEnabled
        {
            get => _isProceedEnabled;
            set => SetProperty(ref _isProceedEnabled, value);
        }

        public PendingActivityInProgressInfoViewModel PendingActivityInfo { get; protected set; }

        public TrnTaskDelegateCommand LoadConfigurationFromFileCommand { get; protected set; }
        public TrnTaskDelegateCommand RefreshDeviceContentCommand { get; protected set; }
        public TrnTaskDelegateCommand ProceedCommand { get; protected set; }
    }
}