using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices.Gas.Communication;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;

namespace TammMobile.ViewModels.Devices
{
    public class DeviceOperationsOutcomePageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public DeviceOperationsOutcomePageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            AuxiliaryCommand = new TrnTaskDelegateCommand(PerformAuxiliaryAction);
            DialogCanBeCanceled = true;
        }

        public override async void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnDialogOpened(parameters);

                Title = "DeviceOperationsOvercome".GetClientResource();
                OutcomeHeader = "Outcome".GetClientResource();

                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();
                MonitoringCommunicationData = new GasMonitoringCommunicationDataViewModel(Navigation, uowFactory);

                var deviceOperationsOutcomeNavigationParameters = new DeviceOperationsOutcomeNavigationParameters(parameters);
                Bind(deviceOperationsOutcomeNavigationParameters);
                Validate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected sealed override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);

                if (parameters.GetNavigationMode() != NavigationMode.Back)
                {
                    var deviceOperationsOutcomeNavigationParameters = new DeviceOperationsOutcomeNavigationParameters(parameters);
                    Bind(deviceOperationsOutcomeNavigationParameters);
                    Validate();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void Bind(DeviceOperationsOutcomeNavigationParameters devOperationsOutcomeNavigationParams)
        {
            ProceedEventArgs executionResult = devOperationsOutcomeNavigationParams.ExecutionResult;
            BindSequence(executionResult);

            if (executionResult.AuxiliaryAction is not null)
            {
                AuxiliaryCommandText = executionResult.AuxiliaryActionText;
                AuxiliaryCommandAction = executionResult.AuxiliaryAction;
                IsAuxiliaryCommandAvailable = true;
            }

            var device = executionResult.Activity.Device;
            var deviceModel = device.Model;
            var activityCode = executionResult.Activity.Code;

            if (activityCode == DeviceActivityCode.CommunicationTest)
            {
                var opeCommTest = executionResult.Activity.CurrentSequence.FirstOrDefault(x => x.IsStartCommunicationTest);
                if (opeCommTest is not null)
                {
                    IsResultDetailsMessageEnabled = UIDeviceRules.IsResultDetailMessageForCommunicationTestSupported(deviceModel, activityCode);
                    if (IsResultDetailsMessageEnabled)
                        ResultDetailsMessage = opeCommTest.ResultDescription;

                    var opeMonitorData = executionResult.Activity.CurrentSequence.FirstOrDefault(x => x.IsCommunicationTestResultDetail);
                    if (opeMonitorData is not null)
                    {
                        IsMonitoringCommunicationDataEnabled = UIDeviceRules.IsMonitoringCommunicationDataSupported(deviceModel, activityCode);
                        if (IsMonitoringCommunicationDataEnabled)
                            MonitoringCommunicationData.Bind(device);
                    }

                    HasDisplayInfoEnabled = UIDeviceRules.IsSacComTestDisplayInfoWatertechNbiot(deviceModel);
                    DisplayInfoMessage = "SacComTestDisplayInfoMessageWatertechNbiot".GetClientResource();
                }
            }
        }

        private void BindSequence(ProceedEventArgs executionResult)
        {
            PerformedOperations = executionResult.Activity.CurrentSequence.Where(x => !x.Skipped).ToList();
            IsDeviceOperationsPartVisible = PerformedOperations.Any();

            Sequence = executionResult.Activity.CurrentSequence;
            RaisePropertyChanged(nameof(Sequence));
            SetOutcomeMessage();
        }

        private void SetOutcomeMessage()
        {
            Outcome = string.Empty;

            //if (_hasOnlyCommunicationTestInSequence && _opeCommunicationTest is not null)
            //{
            //    outComeMessage = _opeCommunicationTest.ResultDescription;
            //}else

            if (!PerformedOperations.Any())
                Outcome = "WorkOrderNoPerformed".GetClientResource();
            else if (Sequence.SuccessfulOrUnapplicableOperations.Count == Sequence.TotalOperationsCount)
                Outcome = "WorkOrderPerformedSuccessfully".GetClientResource();
            else if (Sequence.FailedOperations.Count == Sequence.TotalOperationsCount)
                Outcome = "UnablePerfomEntireWorkOrder".GetClientResource();
            else if (Sequence.SuccessfulOrUnapplicableOperations.Count > 0 && Sequence.SuccessfulOrUnapplicableOperations.Count < Sequence.TotalOperationsCount)
                Outcome = "UnablePerfomPartOfWorkOrder".GetClientResource();
        }


        protected override async void ExecuteCancelCommand()
        {
            try
            {
                OnRequestClose(new ConfirmDeviceModelKindDialogParameters(ConfirmDeviceModelDialogResult.ConfirmContinue));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task PerformAuxiliaryAction()
        {
            try
            {
                OnRequestClose(null);
                AuxiliaryCommandAction();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public IDeviceSequence Sequence { get; private set; }

        private List<IDeviceOperation> _performedOperations;
        public List<IDeviceOperation> PerformedOperations
        {
            get => _performedOperations;
            set => SetProperty(ref _performedOperations, value);
        }

        private string _outcomeHeader;
        public string OutcomeHeader
        {
            get => _outcomeHeader;
            set => SetProperty(ref _outcomeHeader, value);
        }

        private string _outcome;
        public string Outcome
        {
            get => _outcome;
            set => SetProperty(ref _outcome, value);
        }

        public TrnTaskDelegateCommand AuxiliaryCommand { get; protected set; }

        public TrnTaskDelegateCommand CloseCommand { get; protected set; }

        private bool _isAuxiliaryCommandAvailable;
        public bool IsAuxiliaryCommandAvailable
        {
            get => _isAuxiliaryCommandAvailable;
            set => SetProperty(ref _isAuxiliaryCommandAvailable, value);
        }

        private string _auxiliaryCommandText;
        public string AuxiliaryCommandText
        {
            get => _auxiliaryCommandText;
            set => SetProperty(ref _auxiliaryCommandText, value);
        }

        private Action AuxiliaryCommandAction { get; set; }

        private bool _isDeviceOperationsPartVisible;
        public bool IsDeviceOperationsPartVisible
        {
            get => _isDeviceOperationsPartVisible;
            set => SetProperty(ref _isDeviceOperationsPartVisible, value);
        }

        private bool _isCommunicationTestPartVisible;
        public bool IsCommunicationTestPartVisible
        {
            get => _isCommunicationTestPartVisible;
            set => SetProperty(ref _isCommunicationTestPartVisible, value);
        }

        //public UnitsMonitoringCommunicationDataViewModel UnitsMonitoringCommunicationData { get; protected set; }

        private bool _isMonitoringCommunicationDataEnabled;
        public bool IsMonitoringCommunicationDataEnabled
        {
            get => _isMonitoringCommunicationDataEnabled;
            set => SetProperty(ref _isMonitoringCommunicationDataEnabled, value);
        }

        private GasMonitoringCommunicationDataViewModel _monitoringCommunicationData;
        public GasMonitoringCommunicationDataViewModel MonitoringCommunicationData
        {
            get => _monitoringCommunicationData;
            set
            {
                SetProperty(ref _monitoringCommunicationData, value);
                RaisePropertyChanged(nameof(MonitoringCommunicationData));
            }
        }

        private bool _isResultDetailsMessageEnabled;
        public bool IsResultDetailsMessageEnabled
        {
            get => _isResultDetailsMessageEnabled;
            set => SetProperty(ref _isResultDetailsMessageEnabled, value);
        }

        private string _resultDetailsMessage;
        public string ResultDetailsMessage
        {
            get => _resultDetailsMessage;
            set
            {
                SetProperty(ref _resultDetailsMessage, value);
                RaisePropertyChanged(nameof(ResultDetailsMessage));
            }
        }

        private bool _hasDisplayInfoEnabled;
        public bool HasDisplayInfoEnabled
        {
            get => _hasDisplayInfoEnabled;
            set => SetProperty(ref _hasDisplayInfoEnabled, value);
        }

        private string _displayInfoMessage;
        public string DisplayInfoMessage
        {
            get => _displayInfoMessage;
            set
            {
                SetProperty(ref _displayInfoMessage, value);
                RaisePropertyChanged(nameof(DisplayInfoMessage));
            }
        }
    }

    public class DeviceOperationsOutcomeNavigationParameters : TrnViewParameters
    {
        public DeviceOperationsOutcomeNavigationParameters(string pageName, ProceedEventArgs executionResult)
        {
            PageName = pageName;
            ExecutionResult = executionResult;
        }

        public DeviceOperationsOutcomeNavigationParameters(ITrnNavigationParameters parameters)
            : base(parameters)
        {
        }

        public ProceedEventArgs ExecutionResult
        {
            get => GetValue<ProceedEventArgs>(nameof(ExecutionResult));
            private set => Add(nameof(ExecutionResult), value);
        }
    }
}
