using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using TammMobile;
using TammMobile.Core.Activities;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.Tap;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices.Gas.Firmware;
using TammMobile.Views.Devices.Gas.Firmware;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasFirmwareUpdateForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        private const int _kdlMaxLength = 32;
        private const int _hasTagMaxLength = 16;
        private const int _keyCMaxLength = 32;
        private const int _keyTMaxLength = 32;


        private List<PreProtectedInfo> _preProtectedMessages;

        //private readonly MdmServiceKind _service;
        //private readonly DeviceSecurityKeysV1WfmFilters _deviceSecurityKeysFilter;
        //private readonly TammMobileDeviceSecurityKeysRequestV1 _deviceSecurityKeysRequest;
        //private IMdmWebApiRepository _repoMdmWebApi;

        public GasFirmwareUpdateForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.FirmwareUpdate)
        {
            ImagePickerCommand = new TrnTaskDelegateCommand(AskUserForImageFileAsync);

            DownloadPreProtectedCommand = new TrnTaskDelegateCommand(() => TrnToastEvent.ResolveAndPublish(nameof(DownloadPreProtectedCommand)))
                                    .ObservesCanExecute(() => IsDownloadPreProtectedEnabled);

            DownloadKeyCCommand = new TrnTaskDelegateCommand(() => DownloadKeyCAsync());
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "FirmwareUpdatePageTitle".GetClientResource();
                base.OnInitialize(parameters);

                _preProtectedMessages = new List<PreProtectedInfo>();
                LoadDemographicsData();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
            List<DeviceAssociationKind> associationKinds = new List<DeviceAssociationKind>();

            if (Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_IM)
                || Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_IM_FOR_FIORENTINI_SSM_ICON250_LTE))
                associationKinds.Add(DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate);

            if (Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_MG))
                associationKinds.Add(DeviceAssociationKind.ManagementForFirmwareUpdate);

            Modalities = ItemsSourceHelper.UIDeviceAssociationKinds(associationKinds);

            IsUpgradeModalityEnabled = associationKinds.Count >= 1;

            //if (WorkOrder.Device.Model.Supports(UIModelParam.FW_UPDATE_TRANSFER_MODE))
            //{
            //    Func<FirmwareOperations, string> getFirmwareOperationLocalizedDescription = firmwareOption =>
            //                            ClientResources.GetLocalizedDBDescription<FirmwareOperations>(firmwareOption);

            //    IEnumerable<KVStringPair> operations = DBEnum<FirmwareOperations>.GetConstants().Select(x => new KVStringPair(x.ToString(), getFirmwareOperationLocalizedDescription(x)));
            //    Operations = new KvpStringObservableCollection(operations);
            //}
        }

        protected override void AddRules()
        {
            base.AddRules();

            //this.AddValidationForSelectedOperation(SelectedOperation, Operations);

            Rules.AddValidationRulesForSelectedDeviceAssociationKindModality(nameof(SelectedModality), () => SelectedModality, () => Device, () => Modalities?.Count == 0);

            Rules.AddValidationRulesForImageFileName(nameof(ImageFileName), () => ImageFileName);

            Rules.AddValidationRulesForFirmwareVersion(nameof(FirmwareVersion), () => FirmwareVersion, () => Device);

            Rules.AddValidationRulesForKDL(nameof(KDL), () => KDL, () => IsManagementSelectedModality, KDLMaxLength);

            Rules.AddValidationRulesForHashTag(nameof(HashTag), () => HashTag, () => IsManagementSelectedModality, HashTagMaxLength);

            Rules.AddValidationRulesForKeyC(nameof(KeyC), () => KeyC, () => IsManagementSelectedModality, () => Device, KeyCMaxLength);

            Rules.AddValidationRulesForKeyT(nameof(KeyT), () => KeyT, () => IsInstallerMaintainerSelectedModalityForSsmIcon250Lte, KeyTMaxLength);

            Rules.AddValidationRulesForPreProtectedStatus(nameof(PreProtectedStatus), () => SelectedModality,
                                                                                      () => IsManagementSelectedModality || IsInstallerMaintainerSelectedModalityForSsmIcon250Lte,
                                                                                      () => _preProtectedMessages);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                var activityDB = Activity?.DB;

                PreProtectedStatus = null;
                ImageFileName = activityDB?.FileName?.Value;
                FirmwareVersion = activityDB?.VF;
                _imagePathFileName = activityDB?.FileName?.Value;

                KeyC = UnitOfWork.Context.Stage.Device.Keys.KeyC;

#if DEBUG_TEST_FEATURES
                if (!UnitOfWork.Context.Application.DebugOptions.IsPreBindFirmware)
                {
                    SelectedModality = Modalities.FirstOrDefault(x => x.Value == DeviceAssociationKind.InstallerMaintainer);

                    KDL = activityDB?.FirmwareKDL?.Value;           //TODO: ??
                    HashTag = activityDB?.FirmwareHashTag?.Value;   //TODO: ??
                    //KeyC = Device.Keys?.KEYC;

                    await BindImageFileAsync(null, CancellationToken.None);
                }
                else
                {
                    KDL = activityDB?.FirmwareKDL?.Value;           //TODO: ??
                    HashTag = activityDB.FirmwareHashTag?.Value;    //TODO: ??
                    //KeyC = activityDB?.KeyC?.Value;
                    //BindImageFile(@"C:\Temp\Firmware\FW_APP_PT_V9302_B9_MHW2016_MFT00000208_CHW2360.bin");
                }
#endif
                BindPreProtected(null);

                //if (Operations is not null && Operations.Count > 0)
                //    SelectedOperation.SetValue(Operations.First(x => x.Key == FirmwareOperations.FullUpgrade.ToString()));
            }

            Validate();
        }

        private async Task BindImageFileAsync(string pathFileName, CancellationToken cancellationToken)
        {
            if (!pathFileName.IsNullOrEmpty())
            {

                _imagePathFileName = pathFileName;
                ImageFileName = Path.GetFileName(pathFileName);

                DbFirmwareVersion firmareVersion;

                using (UnitOfWork.HoldConnection())
                {
                    var fwVersions = await UnitOfWork.DbService.SearchFirmwareVersionsAsync(UnitOfWork.Context.User.Id, null, null, null, null, ImageFileName, cancellationToken);
                    firmareVersion = fwVersions.FirstOrDefault();
                }

                if (firmareVersion is not null)
                {
                    FirmwareVersion = firmareVersion.VF;
                    firmareVersion.ImagePathFileName = pathFileName;
                    if (!firmareVersion.FID.IsNullOrEmpty() && firmareVersion.FID.Length == 48)
                    {
                        KDL = firmareVersion.FID?.Substring(0, 32);
                        HashTag = firmareVersion.FID.Substring(32);
                    }
                }
                else
                {
                    FirmwareVersion = "UnknownVersion".GetClientResource();
                }
            }
            else
            {
                FirmwareVersion = null;
            }
        }

        private async Task ManageDonwloadedPreProtectedAsync(List<PreProtectedInfo> messages)
        {
            try
            {
                BindPreProtected(messages);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void BindPreProtected(List<PreProtectedInfo> messages)
        {
            int messagesCount = messages is not null ? messages.Count : 0;
            _preProtectedMessages.Clear();
            if (messagesCount > 0)
                _preProtectedMessages.AddRange(messages);
            string preProtectedStatusMaskFormat = "AcquireMessagesMask".GetClientResource();
            string preProtectedStatusDescription = string.Format(preProtectedStatusMaskFormat, messagesCount);
            PreProtectedStatus = preProtectedStatusDescription;
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.FileName.IsValid)
            {
                ImageFileName = activityDB.FileName.Value;
                _imagePathFileName = activityDB.FileName.Value;
            }

            if (activityDB.FirmwareKDL.IsValid)
                KDL = activityDB.FirmwareKDL.Value;
            if (activityDB.FirmwareHashTag.IsValid)
                HashTag = activityDB.FirmwareHashTag.Value;
            if (activityDB.KeyC.IsValid)
                KeyC = activityDB.KeyC.Value;
        }

        private async Task AskUserForImageFileAsync()
        {
            try
            {
                string pageName = nameof(GasFirmwareOriginChooserDialog);
                var parameters = new TrnDialogParameters();
                var result = await Navigation.ShowDialogAsync(pageName, parameters);

                FirmwareOriginChooserDialogNavigationParameters fwOriginChooseDialogParameters = new FirmwareOriginChooserDialogNavigationParameters(result.Parameters);
                await BindImageFileAsync(fwOriginChooseDialogParameters.SelectedImagePathFileName, CancellationToken.None);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task DownloadKeyCAsync()
        {
            var device = UnitOfWork.Context.Stage.Device;

            var keysFilter = device.GetSecurityKeyFilters();

            ITammMobileActivityInfoV1 activityInfo = MdmWebApiMappingHelper.BuildTammMobileActivityInfoV1
            (
                device.SerialNumber.Value, null, device.Model, UnitOfWork.Context.Stage.RequestSource, null, null, null, null
            );

            var result = await UnitOfWork.DownloadDeviceSecurityKeysAsync(MdmServiceKind.Gas, keysFilter, activityInfo, Navigation);

            if (result.IsSuccess)
            {
                UnitOfWork.Logger.WriteInfo(b => b.Add("Key C (Management) acquired from Server"));
                IDeviceSecurityKeys downloadedKeysFromServer = DeviceSecurityKeys.Create(result.Outcome, DeviceSecurityKeysSourceKind.Downloaded);
                UnitOfWork.Context.Stage.Device.Keys.KeyC = downloadedKeysFromServer.KeyC;
                KeyC = downloadedKeysFromServer.KeyC;
            }
            else
            {
                UnitOfWork.Logger.WriteInfo(b => b.Add($"No keys acquired from Server with token:{result.Outcome?.Token}, managementKey:{result.Outcome?.ManagementKey}, " +
                    $"InstallerKey:{result.Outcome?.InstallerKey}, password:{result.Outcome?.Password}"));
                await Navigation.ShowErrorAsync("General_Error".GetClientResource(), "NoDeviceSecurityKeyReceived".GetClientResource());
            }
        }

        protected override async void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            try
            {
                base.OnPropertyChanged(args);

                if (args.PropertyName == nameof(SelectedModality))
                    SelectedModalityValueChanged();
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex, b => b.Add($"PropertyName: {args.PropertyName}"));
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void SelectedModalityValueChanged()
        {
            IsManagementSelectedModality = SelectedModality?.Value == DeviceAssociationKind.ManagementForFirmwareUpdate;
            IsInstallerMaintainerSelectedModality = SelectedModality?.Value == DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate;

            IsInstallerMaintainerSelectedModalityForSsmIcon250Lte = Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_IM_FOR_FIORENTINI_SSM_ICON250_LTE)
                                                                    && IsInstallerMaintainerSelectedModality;

            IsKDLEnabled = Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_MG)
                           || Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_IM_FOR_FIORENTINI_SSM_ICON250_LTE);
        }

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            e.IsSkipIdentification = false;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            if (SelectedModality?.Value is not null)
                values.FirmwareUpdateModality.SetValue(SelectedModality.Value.Value);

            values.FirmwareInitiatePreProtectedMessages.SetValue(_preProtectedMessages);

            values.FirmwareImagePathFileName.SetValue(_imagePathFileName);

            //if (SelectedOperation is not null && SelectedOperation.Value is not null)
            //    values.FirmwareOperation.SetValue((FirmwareOperations)Enum.Parse(typeof(FirmwareOperations), SelectedOperation.Value.Key));

            values.FirmwareVersion.SetValue(FirmwareVersion);

            if (KDL is not null)
            {
                byte[] kdl = KDL.ParseHexStringAsByteArray();
                values.FirmwareImageKDL.SetValue(kdl);
            }

            if (HashTag is not null)
            {
                byte[] hashTag = HashTag.ParseHexStringAsByteArray();
                values.FirmwareImageHashTag.SetValue(hashTag);
            }

            if (KeyC is not null)
                values.FirmwareKeyC.SetValue(KeyC.ParseHexStringAsByteArray());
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

        public override async void OnProgressRequestConfirmation(object sender, TaskProgressRequestConfirmationEventArgs e)
        {
            base.OnProgressRequestConfirmation(sender, e);

            string title = "TitleFirmwareActivateConfirm".GetClientResource();
            string message = "MessageFirmwareActivateConfirm".GetClientResource();
            e.CanContinue = await Navigation.ShowMessageAsync(title, message) == Terranova.CrossPlatform.Mobile.Core.ViewModels.TrnMessageBoxResult.OK;
        }

        private bool _isUpgradeModalityEnabled;
        public bool IsUpgradeModalityEnabled
        {
            get => _isUpgradeModalityEnabled;
            set
            {
                SetProperty(ref _isUpgradeModalityEnabled, value);
                RaisePropertyChanged(nameof(KDL));
            }
        }

        private bool _isManagementSelectedModality;
        public bool IsManagementSelectedModality
        {
            get => _isManagementSelectedModality;
            set
            {
                SetProperty(ref _isManagementSelectedModality, value);
                RaisePropertyChanged(nameof(KDL));
                RaisePropertyChanged(nameof(HashTag));
                RaisePropertyChanged(nameof(KeyC));
                RaisePropertyChanged(nameof(IsDownloadKeyCEnabled));
            }
        }

        private bool _isInstallerMaintainerSelectedModality;
        public bool IsInstallerMaintainerSelectedModality
        {
            get => _isInstallerMaintainerSelectedModality;
            set
            {
                SetProperty(ref _isInstallerMaintainerSelectedModality, value);
                RaisePropertyChanged(nameof(PreProtectedStatus));
                RaisePropertyChanged(nameof(IsDownloadPreProtectedEnabled));
            }
        }

        private bool _isInstallerMaintainerSelectedModalityForSsmIcon250Lte;
        public bool IsInstallerMaintainerSelectedModalityForSsmIcon250Lte
        {
            get => _isInstallerMaintainerSelectedModalityForSsmIcon250Lte;
            set
            {
                SetProperty(ref _isInstallerMaintainerSelectedModalityForSsmIcon250Lte, value);
                RaisePropertyChanged(nameof(KDL));
                RaisePropertyChanged(nameof(HashTag));
                RaisePropertyChanged(nameof(KeyT));
            }
        }

        private TrnUIObservableCollection<DeviceAssociationKind?> _modalities;
        public TrnUIObservableCollection<DeviceAssociationKind?> Modalities
        {
            get => _modalities;
            set => SetProperty(ref _modalities, value);
        }

        private TrnUIValue<DeviceAssociationKind?> _selectedModality;
        public TrnUIValue<DeviceAssociationKind?> SelectedModality
        {
            get => _selectedModality;
            set => SetProperty(ref _selectedModality, value);
        }

        private string _imagePathFileName;
        private string _imageFileName;
        public string ImageFileName
        {
            get => _imageFileName;
            set
            {
                SetProperty(ref _imageFileName, value);
                RaisePropertyChanged(nameof(IsDownloadPreProtectedEnabled));
            }
        }

        private string _firmwareVersion;
        public string FirmwareVersion
        {
            get => _firmwareVersion;
            set => SetProperty(ref _firmwareVersion, value);
        }

        private bool _isKDLEnabled;
        public bool IsKDLEnabled
        {
            get => _isKDLEnabled;
            set => SetProperty(ref _isKDLEnabled, value);
        }

        private string _kdl;
        public string KDL
        {
            get => _kdl;
            set => SetProperty(ref _kdl, value);
        }

        public int KDLMaxLength { get { return _kdlMaxLength; } }

        private string _hashTag;
        public string HashTag
        {
            get => _hashTag;
            set => SetProperty(ref _hashTag, value);
        }

        public int HashTagMaxLength { get { return _hasTagMaxLength; } }

        private string _keyC;
        public string KeyC
        {
            get => _keyC;
            set => SetProperty(ref _keyC, value);
        }

        public int KeyCMaxLength { get { return _keyCMaxLength; } }

        private string _keyT;
        public string KeyT
        {
            get => _keyT;
            set => SetProperty(ref _keyT, value);
        }

        public int KeyTMaxLength { get { return _keyTMaxLength; } }

        private string _preProtectedStatus;
        public string PreProtectedStatus
        {
            get => _preProtectedStatus;
            set => SetProperty(ref _preProtectedStatus, value);
        }

        public bool IsDownloadPreProtectedEnabled { get => !(IsInstallerMaintainerSelectedModality && ImageFileName.IsNullOrWhiteSpace()); }
        public bool IsDownloadKeyCEnabled { get => IsManagementSelectedModality; }

        public TrnTaskDelegateCommand ImagePickerCommand { get; }
        public TrnTaskDelegateCommand DownloadPreProtectedCommand { get; }
        public TrnTaskDelegateCommand DownloadKeyCCommand { get; }
    }
}
