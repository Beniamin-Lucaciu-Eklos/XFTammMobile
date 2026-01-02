using System;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMEDeviceCommunicationTestResultDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GMEDeviceCommunicationTestResultDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "DeviceOperationsOvercome".GetClientResource();
                DialogCanBeCanceled = true;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public override void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            base.OnDialogOpened(parameters);

            Outcome = parameters.GetValue<DeviceCommunicationTestDetailOutcome>(nameof(Outcome));

            ResultStatus = Outcome.Status;

            Bind();
        }

        private void Bind()
        {
            IsCompleted = ResultStatus == MdmDeviceCommunicationTestStatus.Completed;

            string fallbackOperationDescription = ResultStatus == MdmDeviceCommunicationTestStatus.Pending
                ? "OperationTimeout".GetClientResource()
                : "OperationFailed".GetClientResource();
            ResultDescription = IsCompleted
                ? "OperationCompletedSuccessfully".GetClientResource()
                : fallbackOperationDescription;

            if (!IsCompleted
                && UnitOfWork.Context.Stage.Device.Model.Kind == DeviceModelKind.LandisGyrZmdDlms)
            {
                ResultDescription = "LandisGYRZMDCommunicationStatusErrorOrTimeoutMessage".GetClientResource();
            }
            var operationFailedDescription = (ResultStatus == MdmDeviceCommunicationTestStatus.Failed
                && Outcome.FailReason is not null)
                ? ResourcesHelper.GetLocalizedDBDescription(Outcome.FailReason.Value)
                : fallbackOperationDescription;
            OutcomeDetails = operationFailedDescription;
        }

        protected override async void ExecuteCancelCommand()
        {
            try
            {
                OnRequestClose(new TrnDialogParameters());
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }


        public DeviceCommunicationTestDetailOutcome Outcome { get; protected set; }

        private MdmDeviceCommunicationTestStatus? _resultStatus;
        public MdmDeviceCommunicationTestStatus? ResultStatus
        {
            get => _resultStatus;
            set
            {
                SetProperty(ref _resultStatus, value);
                RaisePropertyChanged(nameof(ResultStatus));
            }
        }

        private string _resultDescription;
        public string ResultDescription
        {
            get => _resultDescription;
            set
            {
                SetProperty(ref _resultDescription, value);
                RaisePropertyChanged(nameof(ResultDescription));
            }
        }

        private string _outcomeDetails;
        public string OutcomeDetails
        {
            get => _outcomeDetails;
            set
            {
                SetProperty(ref _outcomeDetails, value);
                RaisePropertyChanged(nameof(OutcomeDetails));
            }
        }

        private bool _isCompleted;
        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                SetProperty(ref _isCompleted, value);
                RaisePropertyChanged(nameof(IsCompleted));
            }
        }
    }
}
