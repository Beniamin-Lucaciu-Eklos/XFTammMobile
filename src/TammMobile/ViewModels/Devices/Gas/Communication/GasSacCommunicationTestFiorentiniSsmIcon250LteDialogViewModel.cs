using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.Communication
{
    public class GasSacCommunicationTestFiorentiniSsmIcon250LteDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasSacCommunicationTestFiorentiniSsmIcon250LteDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            CheckCommunicationTestResultCommand = new TrnTaskDelegateCommand(ExecuteCheckCommunicationTestResul);

            Bind();
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "CommunicationTest".GetClientResource();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected void Initialize()
        {
        }

        public TrnTaskDelegateCommand CheckCommunicationTestResultCommand { get; protected set; }

        protected void CreateCommands()
        {
            CheckCommunicationTestResultCommand = new TrnTaskDelegateCommand(ExecuteCheckCommunicationTestResul);
        }

        protected void Bind()
        {
            Message = "SacCommunicationTestDescription".GetClientResource();
        }

        private string _message;
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        private async Task ExecuteCheckCommunicationTestResul()
        {
            try
            {
                bool isValid = Validate();
                if (isValid)
                {
                    OnRequestClose(new TrnDialogParameters());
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
