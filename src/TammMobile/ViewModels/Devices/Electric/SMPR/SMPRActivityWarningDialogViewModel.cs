using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public class SMPRActivityWarningDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public SMPRActivityWarningDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            TryAgainCommand = new TrnTaskDelegateCommand(ExecuteTryAgainAsync);
            CompleteWithoutReadingCommand = new TrnTaskDelegateCommand(ExecuteCompleteWithoutReadingAsync);
            CancelCommand = new TrnTaskDelegateCommand(ExecuteCancelAsync);
        }

        public override void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            base.OnDialogOpened(parameters);

            Bind();
        }

        private void Bind()
        {
            Message = "GeneralMessageRemovalCannotBePerfomed".GetClientResource();
        }

        private string _message;
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public TrnTaskDelegateCommand TryAgainCommand { get; }

        public TrnTaskDelegateCommand CompleteWithoutReadingCommand { get; }

        public TrnTaskDelegateCommand CancelCommand { get; }

        private Task ExecuteTryAgainAsync()
        {
            return CloseAsync(ActivityWarningDialogResult.TryAgain);
        }

        private Task ExecuteCompleteWithoutReadingAsync()
        {
            return CloseAsync(ActivityWarningDialogResult.CompleteWithoutReading);
        }

        private Task ExecuteCancelAsync()
        {
            return CloseAsync(ActivityWarningDialogResult.Cancel);
        }

        public async Task CloseAsync(ActivityWarningDialogResult activityWarningDialogResult)
        {
            try
            {
                var dialogResult = new TrnDialogOutcome<ActivityWarningDialogResult>(activityWarningDialogResult);

                OnRequestClose(dialogResult);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }

    public enum ActivityWarningDialogResult
    {
        None,
        Cancel,
        TryAgain,
        CompleteWithoutReading,
    }
}
