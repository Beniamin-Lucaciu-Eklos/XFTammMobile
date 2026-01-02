using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities
{
    public class SMPRWorkForceActivityNoteDialogViewModel : TMViewModel<IDeviceUnitOfWork>, IWorkForceActivityNoteInfo
    {
        public SMPRWorkForceActivityNoteDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            Title = "WorkForceActivityNotePageTitle".GetClientResource();

            DialogCanBeCanceled = true;

            SaveCommand = new TrnTaskDelegateCommand(SaveAsync);
        }

        protected override void AddRules()
        {
        }

        protected override void ExecuteCancelCommand()
        {
            _ = CloseAsync(false);
        }

        //TMBL Notes Return from edit page
        private Task SaveAsync()
        {
            return CloseAsync(true);
        }

        public async Task CloseAsync(bool saveRequest)
        {
            try
            {
                IWorkForceActivityNoteInfo activityNoteInfo = Clone();
                activityNoteInfo.SaveRequested = saveRequest;

                var dialogResult = new TrnDialogOutcome<IWorkForceActivityNoteInfo>(activityNoteInfo);

                OnRequestClose(dialogResult);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private string _notesForOperator;
        public string NotesForOperator
        {
            get => _notesForOperator;
            set => SetProperty(ref _notesForOperator, value);
        }

        private string _operatorNotes;
        public string OperatorNotes
        {
            get => _operatorNotes;
            set => SetProperty(ref _operatorNotes, value);
        }

        public TrnTaskDelegateCommand SaveCommand { get; protected set; }

        public string ExternalId { get; set; }

        public bool SaveRequested { get; set; }

        public async override void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnDialogOpened(parameters);

                IWorkForceActivityNoteInfo activityNoteInfo = parameters.TryGetValue<IWorkForceActivityNoteInfo>(nameof(IWorkForceActivityNoteInfo));

                await BindAsync(activityNoteInfo);

                Validate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task BindAsync(IWorkForceActivityNoteInfo activityNoteInfo)
        {
            try
            {
                Acquire(activityNoteInfo);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public IWorkForceActivityNoteInfo Acquire(IWorkForceActivityNoteInfo other)
        {
            if (other is not null && other != this)
            {
                NotesForOperator = other.NotesForOperator;
                OperatorNotes = other.OperatorNotes;
                ExternalId = other.ExternalId;
                SaveRequested = other.SaveRequested;
            }

            return this;
        }

        public IWorkForceActivityNoteInfo Clone()
        {
            return new WorkForceActivityNoteInfo().Acquire(this);
        }
    }
}
