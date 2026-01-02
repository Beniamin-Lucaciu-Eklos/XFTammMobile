using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities
{
    public class SMPRWorkForceActivitiesAddViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public SMPRWorkForceActivitiesAddViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
         : base(navigationService, uowFactory)
        {
            CanBeCanceled = true;

            CreateAndPerformDWOActivityCommand = new TrnTaskDelegateCommand(CreateAndPerformDWOActivityAsync);
            CreateAndPerformDiagnosticResetCommand = new TrnTaskDelegateCommand(CreateAndPerformDiagnosticResetActivityAsync);
        }

        public bool CanBeCanceled { get; private set; }

        public TrnTaskDelegateCommand CreateAndPerformDWOActivityCommand { get; }

        public TrnTaskDelegateCommand CreateAndPerformDiagnosticResetCommand { get; }

        //TMBL WRKF Create DWO Activity
        private async Task CreateAndPerformDWOActivityAsync()
        {
            try
            {
                await CloseDialogAsync(WorkForceActivityCreationKind.EmergencyInstallation);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL WRKF Create DiagnosticReset
        private async Task CreateAndPerformDiagnosticResetActivityAsync()
        {
            try
            {
                await CloseDialogAsync(WorkForceActivityCreationKind.DiagnosticReset);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public Task CloseDialogAsync(WorkForceActivityCreationKind workForceActivityCreationKind)
        {
            return StartInvokeOnMainThreadAsync(() =>
            {
                var dialogResult = new TrnDialogOutcome<WorkForceActivityCreationKind>(workForceActivityCreationKind);

                OnRequestClose(dialogResult);
            });
        }
    }

    public enum WorkForceActivityCreationKind
    {
        EmergencyInstallation,
        DiagnosticReset
    }

    public class WorkForceActivityCreationViewParameters : TrnDialogParameters
    {
        public WorkForceActivityCreationViewParameters(WorkForceActivityCreationKind kind)
        {
            Kind = kind;
        }

        public WorkForceActivityCreationViewParameters(ITrnNavigationParameters parameters)
            : base(parameters)
        {
        }

        public WorkForceActivityCreationKind Kind
        {
            get => GetValue<WorkForceActivityCreationKind>(nameof(WorkForceActivityCreationKind));
            private set => Add(nameof(WorkForceActivityCreationKind), value);
        }
    }
}
