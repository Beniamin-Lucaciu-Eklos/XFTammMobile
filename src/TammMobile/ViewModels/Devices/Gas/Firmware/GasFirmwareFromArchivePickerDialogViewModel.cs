using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace TammMobile.ViewModels.Devices.Gas.Firmware
{
    public class GasFirmwareFromArchivePickerDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasFirmwareFromArchivePickerDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            CreateCommands();
            DialogCanBeCanceled = true;
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "FirmwareArchive".GetClientResource();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public override async void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnDialogOpened(parameters);

                await BindAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task BindAsync()
        {
            CancellationToken cancellationToken = CancellationToken.None;

            using (UnitOfWork.HoldConnection())
            {
                IEnumerable<DbFirmwareVersion> dsFirmwareVersions = await UnitOfWork.DbService.SearchFirmwareVersionsAsync(UnitOfWork.Context.User.Id, UnitOfWork.Context.Stage.Device.Model.Kind, null, null, null, null, cancellationToken);

                dsFirmwareVersions = Enumerable.Range(0, 5).Select(x => new DbFirmwareVersion { Id = x, IsFirmwareImageDownloaded = x % 2 == 0, VF = $"Sample Version of {x}" });
                FirmwareVersions = dsFirmwareVersions;
            }

            await StartInvokeOnMainThreadAsync(() =>
            {
                RaisePropertyChanged(nameof(FirmwareVersions));

                StatusBarMessage = $"{FirmwareVersions?.Count()} {"ElementiLetti".GetClientResource()}";
                RaisePropertyChanged(nameof(StatusBarMessage));
            });
        }

        public IEnumerable<DbFirmwareVersion> FirmwareVersions { get; set; }

        public string StatusBarMessage { get; set; }

        private void CreateCommands()
        {
            SelectFirmwareVersionCommand = new TrnTaskDelegateCommand<DbFirmwareVersion>(SelectFirmwareVersionAsync);
        }

        private async Task SelectFirmwareVersionAsync(DbFirmwareVersion selectedFirmwareVersion)
        {
            try
            {
                if (selectedFirmwareVersion is not null)
                {
                    //bool firmwareImageChosen = true;
                    //if (!selectedFirmwareVersion.IsFirmwareImageDownloaded)
                    //{
                    //    DeviceFirmwareDownloadFromServerCommand cmdFirmwareDownload = new DeviceFirmwareDownloadFromServerCommand
                    //        (_workOrder.Device.Model.Name, selectedFirmwareVersion.ImageFileName, () => true);

                    //    cmdFirmwareDownload.CommandCompleted += fv => firmwareImageChosen = fv is not null;

                    //    cmdFirmwareDownload.Execute();
                    //}

                    //if (firmwareImageChosen)
                    //    OnRequestClose(RETIAMM.MVVM.Views.CloseViewResult.OK);
                }
                else
                    await Navigation.ShowMessageAsync(UnitOfWork.Context.Application.Title, "General_MessageSelectionMandatory".GetClientResource());
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public TrnTaskDelegateCommand<DbFirmwareVersion> SelectFirmwareVersionCommand { get; protected set; }
    }

    public class FirmwareFromArchivePickerDialogNavigationParameters : TrnDialogParameters
    {
        public FirmwareFromArchivePickerDialogNavigationParameters(string selectedImagePathFileName, ITMUnitOfWork uow)
        {
            SelectedImagePathFileName = selectedImagePathFileName;
        }

        public FirmwareFromArchivePickerDialogNavigationParameters(IDialogParameters parameters)
            : base(parameters)
        {
        }

        public string SelectedImagePathFileName
        {
            get => GetValue<string>(nameof(SelectedImagePathFileName));
            private set => Add(nameof(SelectedImagePathFileName), value);
        }
    }
}
