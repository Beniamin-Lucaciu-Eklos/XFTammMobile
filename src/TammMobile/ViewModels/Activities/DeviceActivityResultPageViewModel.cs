using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Activities
{
    public class TMDeviceActivityResultPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public TMDeviceActivityResultPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            NavigateToActivityExecutionCommand = new TrnTaskDelegateCommand<DeviceOperationResultInfo>(param => NavigateToActivityExecution(param));
            UploadCommand = new TrnTaskDelegateCommand(UploadAsync);
            DownloadCommand = new TrnTaskDelegateCommand(DownloadAsync);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "DeviceActivityResultPageTitle".GetClientResource();

                base.OnInitialize(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);

                Bind();
                Validate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void Bind()
        {

        }

        private void NavigateToActivityExecution(DeviceOperationResultInfo param)
        {
            if (param.OperationResult != DeviceOperationResult.Successful)
                TrnToastEvent.ResolveAndPublish($"Simulate navigating to activity execution in case of {param.OperationResult}");
        }

        private Task UploadAsync()
        {
            try
            {
                TrnToastEvent.ResolveAndPublish("ExecuteUploadCommand");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return Task.FromException(ex);
            }
        }

        private Task DownloadAsync()
        {
            try
            {
                TrnToastEvent.ResolveAndPublish("ExecuteDownloadCommand");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return Task.FromException(ex);
            }
        }

        private ObservableCollection<DeviceOperationResultInfo> _operationResultInfoes;
        public ObservableCollection<DeviceOperationResultInfo> OperationResultInfoes
        {
            get => _operationResultInfoes;
            set => SetProperty(ref _operationResultInfoes, value);
        }

        public TrnTaskDelegateCommand<DeviceOperationResultInfo> NavigateToActivityExecutionCommand { get; }

        public TrnTaskDelegateCommand UploadCommand { get; }

        public TrnTaskDelegateCommand DownloadCommand { get; }
    }
}
