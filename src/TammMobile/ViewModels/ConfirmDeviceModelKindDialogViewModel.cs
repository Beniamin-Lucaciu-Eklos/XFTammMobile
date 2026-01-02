using System;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace TammMobile.ViewModels
{
    public class ConfirmDeviceModelKindDialogViewModel : TMViewModel<ITMUnitOfWork>
    {
        public ConfirmDeviceModelKindDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<ITMUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            ConfirmCommand = new TrnTaskDelegateCommand(ConfirmAsync);
            DialogCanBeCanceled = true;
        }

        public override void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            base.OnDialogOpened(parameters);

            Title = "General_ModelConfirmation".GetClientResource();

            var confirmDeviceModelDialogNavParams = new ConfirmDeviceModelKindDialogParameters(parameters);

            SelectedDeviceModelKind = new TrnUIValue<DeviceModelKind>(confirmDeviceModelDialogNavParams.SelectedDeviceModelKind, confirmDeviceModelDialogNavParams.SelectedDeviceModelKind.GetLocalizedDescription());
            DetectedDeviceModelKind = new TrnUIValue<DeviceModelKind>(confirmDeviceModelDialogNavParams.DetectedDeviceModelKind, confirmDeviceModelDialogNavParams.DetectedDeviceModelKind.GetLocalizedDescription());
            DetectedDeviceSerialNumber = new TrnUIValue<string>(confirmDeviceModelDialogNavParams.DetectedDeviceSerialNumber, confirmDeviceModelDialogNavParams.DetectedDeviceSerialNumber);
        }

        private async Task ConfirmAsync()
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

        protected override async void ExecuteCancelCommand()
        {
            try
            {
                OnRequestClose(new ConfirmDeviceModelKindDialogParameters(ConfirmDeviceModelDialogResult.Cancel));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private TrnUIValue<DeviceModelKind> _selectedDeviceModelKind;
        public TrnUIValue<DeviceModelKind> SelectedDeviceModelKind
        {
            get => _selectedDeviceModelKind;
            set => SetProperty(ref _selectedDeviceModelKind, value);
        }

        private TrnUIValue<DeviceModelKind> _detectedDeviceModelKind;
        public TrnUIValue<DeviceModelKind> DetectedDeviceModelKind
        {
            get => _detectedDeviceModelKind;
            set => SetProperty(ref _detectedDeviceModelKind, value);
        }

        private TrnUIValue<string> _detectedDeviceSerialNumber;
        public TrnUIValue<string> DetectedDeviceSerialNumber
        {
            get => _detectedDeviceSerialNumber;
            set => SetProperty(ref _detectedDeviceSerialNumber, value);
        }

        public TrnTaskDelegateCommand ConfirmCommand { get; }
        public TrnTaskDelegateCommand CancelCommand { get; }
    }

    public enum ConfirmDeviceModelDialogResult
    {
        Cancel,
        ConfirmContinue
    }

    public class ConfirmDeviceModelKindDialogParameters : TrnDialogParameters
    {
        public ConfirmDeviceModelKindDialogParameters(DeviceModelKind selectedDeviceModelKind, DeviceModelKind detectedDeviceModelKind, string detectedDeviceSerialNumber, ITMUnitOfWork uow)
        {
            SelectedDeviceModelKind = selectedDeviceModelKind;
            DetectedDeviceModelKind = detectedDeviceModelKind;
            DetectedDeviceSerialNumber = detectedDeviceSerialNumber;
        }

        public ConfirmDeviceModelKindDialogParameters(ConfirmDeviceModelDialogResult result)
        {
            Result = result;
        }

        public ConfirmDeviceModelKindDialogParameters(IDialogParameters parameters)
            : base(parameters)
        {
        }

        public DeviceModelKind SelectedDeviceModelKind
        {
            get => GetValue<DeviceModelKind>(nameof(SelectedDeviceModelKind));
            private set => Add(nameof(SelectedDeviceModelKind), value);
        }

        public DeviceModelKind DetectedDeviceModelKind
        {
            get => GetValue<DeviceModelKind>(nameof(DetectedDeviceModelKind));
            private set => Add(nameof(DetectedDeviceModelKind), value);
        }

        public string DetectedDeviceSerialNumber
        {
            get => GetValue<string>(nameof(DetectedDeviceSerialNumber));
            private set => Add(nameof(DetectedDeviceSerialNumber), value);
        }

        public ConfirmDeviceModelDialogResult Result
        {
            get => GetValue<ConfirmDeviceModelDialogResult>(nameof(Result));
            private set => Add(nameof(Result), value);
        }
    }
}