using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasVolumesAlignmentForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        public GasVolumesAlignmentForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.VolumesAlignment)
        {
            CreateCommands();
        }

        private void CreateCommands()
        {
            ShowSigilloHWSwitchProgItronCorusViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgItronCorusDialogAsync);
            ShowSigilloHWSwitchProgTecnosystemPitagoraViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgTecnosystemPitagoraDialogAsync);
            ShowSigilloHWSwitchProgFiorentiniExplorerPlusForVmViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgFiorentiniExplorerPlusForVmDialogAsync);
            ShowSigilloHWSwitchProgFiorentiniExplorerMiniForVmViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgFiorentiniExplorerMiniForVmDialogAsync);
            ShowSigilloHWEcorViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWEcorDialogAsync);
            ShowSigilloHWSwitchProgDedImpFcViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgDedImpFcDialogAsync);
            ShowSigilloHWSwitchServizioCPLEcor3ViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchServizioCPLEcor3DialogAsync);
            ShowSigilloHWSwitchProgMetrixMX3000ViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgMetrixMX3000DialogAsync);
            ShowSigilloHWSwitchProgFastModusViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgFastModusDialogAsync);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "VolumesAlignmentPageTitle".GetClientResource();

                base.OnInitialize(parameters);

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForVolumeAlignmentVM(nameof(VolumeVm), () => VolumeVm, () => Device);
            Rules.AddValidationRulesForVolumeAlignmentVME(nameof(VolumeVme), () => VolumeVme, () => Device);

            //Rules.AddValidationRulesForVolumesAlignment(this);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {

                VolumeVm = (uint?)Device.VM.Value;
                VolumeVme = (uint?)Device.VME.Value;
            }

            Validate();
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.VM.Value = (double)VolumeVm;
            values.VME.Value = (double)VolumeVme;

        }

        protected async override Task OnDeviceContentChangedAsync()
        {
            try
            {
                await StartInvokeOnMainThreadAsync(BindAsync);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private uint? _volumeVm_S;
        public uint? VolumeVm
        {
            get => _volumeVm_S;
            set => SetProperty(ref _volumeVm_S, value);

        }

        private uint? _volumeVme_S;
        public uint? VolumeVme
        {
            get => _volumeVme_S;
            set => SetProperty(ref _volumeVme_S, value);
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgItronCorusViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgItronCorusDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgItronCorusDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }

        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgFiorentiniExplorerMiniForVmViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgFiorentiniExplorerMiniForVmDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgFiorentiniExplorerMiniForVmDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }

        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgItronCorusForVmeViewCommand { get; protected set; }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgFiorentiniExplorerPlusForVmViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgFiorentiniExplorerPlusForVmDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgFiorentiniExplorerPlusForVmDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgTecnosystemPitagoraViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgTecnosystemPitagoraDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgTecnosystemPitagoraDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWEcorViewCommand { get; protected set; }

        private async Task ShowSigilloHWEcorDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWEcorDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchServizioCPLEcor3ViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchServizioCPLEcor3DialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchServizioCPLEcor3DialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgMetrixMX3000ViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgMetrixMX3000DialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgMetrixMX3000DialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgFastModusViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgFastModusDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgFastModusDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgDedImpFcViewCommand { get; protected set; }
        private async Task ShowSigilloHWSwitchProgDedImpFcDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgDedImpFcDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}
