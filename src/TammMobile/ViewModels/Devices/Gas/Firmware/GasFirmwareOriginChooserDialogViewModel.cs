using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.Views.Devices.Gas.Firmware;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;
using Xamarin.Essentials;

namespace TammMobile.ViewModels.Devices.Gas.Firmware
{
    public class GasFirmwareOriginChooserDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasFirmwareOriginChooserDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            DialogCanBeCanceled = true;
            CreateCommands();
        }

        public override void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            base.OnDialogOpened(parameters);

            Title = "Search".GetClientResource();
        }

        private void CreateCommands()
        {
            ArchiveOriginCommand = new TrnTaskDelegateCommand(SelectFirmwareFromArchiveAsync);
            FileSystemOriginCommand = new TrnTaskDelegateCommand(SelectFirmwareFromFileSystemAsync);
        }

        private async Task SelectFirmwareFromArchiveAsync()
        {
            try
            {
                string pageName = nameof(GasFirmwareFromArchivePickerDialog);
                var resultDialog = await Navigation.ShowDialogAsync(pageName, new FirmwareFromArchivePickerDialogNavigationParameters(null, UnitOfWork));
                var fwFromArchivePickerDialogNavigationParameters = new FirmwareFromArchivePickerDialogNavigationParameters(resultDialog.Parameters);

                OnRequestClose(new FirmwareOriginChooserDialogNavigationParameters(fwFromArchivePickerDialogNavigationParameters.SelectedImagePathFileName, UnitOfWork));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task SelectFirmwareFromFileSystemAsync()
        {
            try
            {
                var file = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "General_FileSelection".GetClientResource(),
                });

                OnRequestClose(new FirmwareOriginChooserDialogNavigationParameters(file?.FullPath, UnitOfWork));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public TrnTaskDelegateCommand FileSystemOriginCommand { get; protected set; }
        public TrnTaskDelegateCommand ArchiveOriginCommand { get; protected set; }
    }

    public class FirmwareOriginChooserDialogNavigationParameters : TrnDialogParameters
    {
        public FirmwareOriginChooserDialogNavigationParameters(string selectedImagePathFileName, ITMUnitOfWork uow)
        {
            SelectedImagePathFileName = selectedImagePathFileName;
        }

        public FirmwareOriginChooserDialogNavigationParameters(IDialogParameters parameters)
            : base(parameters)
        {
        }

        public string SelectedImagePathFileName
        {
            get => GetValue<string>(nameof(SelectedImagePathFileName));
            private set => Add(nameof(SelectedImagePathFileName), value);
        }
    }

    public enum FirmwareOrigins
    {
        FileSystemOrigin,
        ArchiveOrigin
    }
}
