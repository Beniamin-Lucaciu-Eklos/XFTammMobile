using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.ViewModels.Devices
{
    public class DeviceConnectorCardViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private readonly IDeviceSecurityKeys _keys;
        public event EventHandler OnCanConnectWithDeviceChanged;

        public DeviceConnectorCardViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            _keys = DeviceSecurityKeys.Create();

            CreateCommands();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.Add(new TMValidationMandatoryRule(nameof(SelectedModel),
                        () => SelectedModel is not null && SelectedModel?.Value?.Kind != DeviceModelKind.Undefined, "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(DevicePassword),
            () => !MustEditDevicePassword || !DevicePassword.IsNullOrWhiteSpace(), "General_MessageSelectionMandatory".GetClientResource()));

            //Rules.Add(new TMValidationErrorRule(nameof(DevicePassword),
            //            () => !MustEditDevicePassword 
            //                    ||
            //                    (
            //                      !DevicePassword.IsNullOrWhiteSpace()
            //                     && 
            //                     (SelectedModel?.Value?.MinimumPasswordLegth > 0
            //                        && DevicePassword?.Length < SelectedModel?.Value?.MinimumPasswordLegth)), "DeviceConnectorPasswordTooShort".GetClientResource()));

            //Rules.Add(new TMValidationErrorRule(nameof(DevicePassword),
            //            () => !MustEditDevicePassword
            //                    ||
            //                    (
            //                     !DevicePassword.IsNullOrWhiteSpace()
            //                     &&
            //                     (SelectedModel?.Value?.MaximumPasswordLegth > 0
            //                        && DevicePassword?.Length > SelectedModel?.Value?.MaximumPasswordLegth)), "DeviceConnectorPasswordTooLong".GetClientResource()));
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            ModelDataSource = new TrnUIObservableCollection<IDeviceModel>();
            BaudRates = new TrnUIObservableCollection<uint?>();
        }

#if DEBUG_TEST_FEATURES
        public void BindDebugPreselectedModel()
        {
            var debugSettings = UnitOfWork.Context.Application.DebugOptions;
            if (debugSettings.PreselectedModelKind is not null)
            {
                var preselectedModel = ModelDataSource.FirstOrDefault(m => m.Value?.Kind == debugSettings.PreselectedModelKind);
                if (preselectedModel is not null)
                {
                    SelectedModel = preselectedModel;
                }
            }

            if (!debugSettings.PreselectedSerialNumber.IsNullOrWhiteSpace())
            {
                SerialNumber = debugSettings.PreselectedSerialNumber;
            }

            if (debugSettings.PreselectedDeviceKeys is not null)
            {
                var keys = DeviceSecurityKeys.Create(debugSettings.PreselectedDeviceKeys, DeviceSecurityKeysSourceKind.Imported);
                BindKeys(keys, SelectedModel?.Value, isAcquireValidKeysOnly: true);
            }

            //TMBL Navigation Device Connector Debug Target
            if (debugSettings.Targets.GetFlag(Core.Debugging.TMDebugTarget.IdentifyDevice))
            {
                StartInvokeOnMainThreadAsync(CloseAsync);
            }
        }
#endif

        public async Task BindAsync(IDeviceIdentificationInfo identificationInfo)
        {
            try
            {
                bool isAppToAppModelMandatory = UnitOfWork.Context.Application.IsAppToApp;

                if (!isAppToAppModelMandatory)
                {
                    LoadModels(DeviceModelKind.Undefined);
                }

                RaisePropertyChanged(nameof(SelectedModel));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void LoadModels(DeviceModelKind mandatoryModel)
        {
            string companyId = UnitOfWork.Context.User.CompanyId;
            var softwareSettings = UnitOfWork.Context.Application.SoftwareOptions;
            var swFeatures = UnitOfWork.Context.User.SwFeatureCodes;

            IEnumerable<IDeviceModel> allowedModels;

#if !DEBUG_TEST_FEATURES
            allowedModels = KnownDeviceModels.Instance.GetAuthorizedModels(companyId, softwareSettings, swFeatures);
#else
            if (UnitOfWork.Context.Application.DebugOptions.HasUserAllSwFeaturesProfile)
                allowedModels = KnownDeviceModels.Instance.GetKnownDeviceModels()
                        .Where(x => x.Kind != DeviceModelKind.Undefined).ToList();
            else
                allowedModels = KnownDeviceModels.Instance.GetAuthorizedModels(companyId, softwareSettings, swFeatures);
#endif
            string categoryFilter = null;

            switch (UnitOfWork.Context.Stage.Kind)
            {
                case TMStageKind.GasStandalone:
                    categoryFilter = DeviceModelCategory.Gas.ToString();
                    break;

                case TMStageKind.ElectricBTStandalone:
                    categoryFilter = DeviceModelCategory.BT.ToString();
                    break;

                case TMStageKind.GMEStandalone:
                    categoryFilter = DeviceModelCategory.GME.ToString();
                    break;

                case TMStageKind.WaterConfigurator:
                    categoryFilter = DeviceModelCategory.Water.ToString();
                    break;

                default:
                    break;
            }

            if (categoryFilter is not null)
            {
                allowedModels = allowedModels.Where(x => x.Kind.GetTrnCategory() == categoryFilter);
            }

            if (mandatoryModel != DeviceModelKind.Undefined)
                allowedModels = allowedModels.Where(x => x.Kind == mandatoryModel);

            allowedModels = allowedModels.Where(x => x.ModelVersion == DeviceModelVersionKind.Undefined)
                                            .OrderBy(x => x.Description);

            ModelDataSource.ClearAndAddRange(allowedModels, x => UnitOfWork.Resources.GetConstantResource(x.Kind));
        }

        //TMBL [Keys] OnPropertyChanged
        protected override async void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);

            if (MaskedChanges)
                return;

            try
            {
                if (args.PropertyName == nameof(SelectedModel))
                {
                    await OnSelectedModelChangedAsync();
                }
                else if (args.PropertyName == nameof(MustDownloadKeys))
                {
                    await OnSelectedModelChangedAsync();
                    Validate();
                }

                CanConnectWithDevice = IsValid();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL [Keys] Selected Model Changed
        private Task OnSelectedModelChangedAsync()
        {
            using (MaskChanges())
            {
                IDeviceModel model = SelectedModel?.Value;

                if (model is not null)
                {
                    BindKeys(DeviceSecurityKeys.Create(model), model, isAcquireValidKeysOnly: false);
                    IsMaintenanceOnProgrammedDevice = model.Supports(TammDeviceFieldModelParam.ENEL);

                    BindBaudRates(model);

                    string importDeviceSecurityKeysFromFileSwFeatureToCheck = null;
                    switch (model.Service)
                    {
                        case MdmServiceKind.Electric:
                            {
                                if (model.Kind.GetTrnCategory() == DeviceModelCategory.GME.ToString())
                                    importDeviceSecurityKeysFromFileSwFeatureToCheck = TMSwFeatureCodes.StandAloneGMEMeter_Button_ImportDeviceSecurityKeysFromFile_XAJ0;
                            }
                            break;
                        case MdmServiceKind.Gas:
                            {
                                importDeviceSecurityKeysFromFileSwFeatureToCheck = TMSwFeatureCodes.StandAloneGasMeter_Button_ImportDeviceSecurityKeysFromFile_XAH0;
                            }
                            break;
                        case MdmServiceKind.Water:
                            {
                                importDeviceSecurityKeysFromFileSwFeatureToCheck = TMSwFeatureCodes.ConfiguratorWaterMeter_Button_ImportDeviceSecurityKeysFromFile_XAI0;
                            }
                            break;
                    }

                    var context = UnitOfWork.Context;
                    IsImportDeviceSecurityKeysFromFileSupported = importDeviceSecurityKeysFromFileSwFeatureToCheck.IsNullOrEmpty() || SoftwareFeaturesHelper.IsAuthorizedForUser(context, importDeviceSecurityKeysFromFileSwFeatureToCheck);

                    var opticalInfo = context.Application.SoftwareOptions.GetOpticalPortInformation(context.User.CompanyId, model.Kind);
                    IsOpticalPortVisible = !opticalInfo.IsNullOrWhiteSpace();
                    MessageOpticalPortForModel = opticalInfo;
                }
                else
                {
                    BindKeys(DeviceSecurityKeys.Create(), null, isAcquireValidKeysOnly: false);
                    IsMaintenanceOnProgrammedDevice = false;
                    IsBaudRatesVisible = false;
                    IsImportDeviceSecurityKeysFromFileSupported = false;
                    IsOpticalPortVisible = false;
                    MessageOpticalPortForModel = null;
                }
            }

            return Task.CompletedTask;
        }

        private void BindBaudRates(IDeviceModel model)
        {
            SelectedBaudRate = null;

            BaudRates.ClearAndAddRange(model.CommParameters.BaudRates
                                            .Select(x => (uint?)x), x => x.Value.ToString(CultureInfo.InvariantCulture)
                                        );
            SelectedBaudRate = BaudRates[0];

            IsBaudRatesVisible = BaudRates.Count > 1;
        }

#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
        private void BindKeys(IDeviceSecurityKeys keys, IDeviceModel? model, bool isAcquireValidKeysOnly)
#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
        {
            Action resetKeys = () =>
            {
                CanImportDeviceSecurityKeys = false;
                MustEditDevicePassword = false;
                DevicePassword = null;
                HasKeys = false;
                CanEditSerialNumber = false;
            };

            if (model?.Supports(TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION) ?? false)
            {
                MustUseKeys = true;

                if (MustDownloadKeys)
                {
                    resetKeys();

                    CanEditSerialNumber = model.Supports(UIModelParam.SN_EDITING_IN_MODEL_SELECTION);
                }
                else
                {
                    if (isAcquireValidKeysOnly)
                        _keys.AcquireValidKeysOnly(keys);
                    else
                        _keys.Acquire(keys);

                    CanImportDeviceSecurityKeys = true;

                    MustEditDevicePassword = UIDeviceRules.IsDevicePasswordSupported(model);

                    DevicePassword = MustEditDevicePassword ? _keys.User0Password : null;

                    HasKeys = _keys.HasKeys(model.SecurityKeysKindMandatoryItems);
                    CanEditSerialNumber = false;
                }
            }
            else if (model?.UseDefaultSecurityKeysOnly ?? false)
            {
                resetKeys();

                if (isAcquireValidKeysOnly)
                    _ = _keys.AcquireValidKeysOnly(keys);
                else
                    _ = _keys.Acquire(keys);

                MustUseKeys = false;

                MustDownloadKeys = false;
            }
            else
            {
                MustUseKeys = false;
                resetKeys();
            }
        }

        private async Task ImportDeviceSecurityKeysCommandFromFileAsync()
        {
            try
            {
                var serializer = new Newtonsoft.Json.JsonSerializer();

                var file = await Xamarin.Essentials.FilePicker.PickAsync();
                if (file is not null)
                {
                    using (var stream = await file.OpenReadAsync())
                    using (var sr = new System.IO.StreamReader(stream))
                    using (var jsonTextReader = new Newtonsoft.Json.JsonTextReader(sr))
                    {
                        var keys = serializer.Deserialize<TammMobileDeviceSecurityKeysV1>(jsonTextReader);
                        var importedDeviceSecurityKeys = DeviceSecurityKeys.Create(keys, DeviceSecurityKeysSourceKind.Imported);

                        if (importedDeviceSecurityKeys.HasKeys(SelectedModel.Value.SecurityKeysKindMandatoryItems))
                        {
                            BindKeys(importedDeviceSecurityKeys, SelectedModel.Value, isAcquireValidKeysOnly: true);
                            await Navigation.ShowMessageAsync(null, "DeviceSecurityKeysAcquired".GetClientResource());
                        }
                        else
                        {
                            UnitOfWork.Logger.WriteInfo(b => b.Add($"No keys acquired from file {file.FullPath}"));
                            await Navigation.ShowErrorAsync("General_Error".GetClientResource(), "NoDeviceSecurityKeyReceived".GetClientResource());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL [Keys] Select Model CloseAsync
        public async Task CloseAsync()
        {
            try
            {
                if (!Validate())
                    return;

                var device = new TMDevice($"{nameof(DeviceConnectorCardViewModel)}.{nameof(CloseAsync)}", SelectedModel.Value, UnitOfWork.Logger);

                device.SerialNumber.Value = SerialNumber;

                device.Keys.Acquire(_keys);
                if (MustEditDevicePassword)
                    device.Keys.User0Password = DevicePassword;

                var identificationInfo = new DeviceIdentificationInfo(IdentifyReason.Detect, device);
                identificationInfo.MustDownloadKeys = MustDownloadKeys;

                if (SelectedBaudRate.Value is not null)
                {
                    identificationInfo.SelectedBaudRate = SelectedBaudRate.Value.Value;
                }

                var dialogResult = new TrnDialogOutcome<IDeviceIdentificationInfo>(identificationInfo);

                OnRequestClose(dialogResult);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private TrnUIValue<IDeviceModel> _selectedModel;
        public TrnUIValue<IDeviceModel> SelectedModel
        {
            get => _selectedModel;
            set => SetProperty(ref _selectedModel, value);
        }

        private bool _isSelectedModelEditable = true;
        public bool IsSelectedModelEditable
        {
            get => _isSelectedModelEditable;
            set => SetProperty(ref _isSelectedModelEditable, value);
        }

        private TrnUIObservableCollection<IDeviceModel> _modelDataSource;
        public TrnUIObservableCollection<IDeviceModel> ModelDataSource
        {
            get => _modelDataSource;
            set => SetProperty(ref _modelDataSource, value);
        }

        private TrnUIObservableCollection<uint?> _baudRates;
        public TrnUIObservableCollection<uint?> BaudRates
        {
            get => _baudRates;
            set => SetProperty(ref _baudRates, value);
        }

        private TrnUIValue<uint?> _selectedBaudRate;
        public TrnUIValue<uint?> SelectedBaudRate
        {
            get => _selectedBaudRate;
            set => SetProperty(ref _selectedBaudRate, value);
        }

        private bool _isBaudRatesVisible;
        public bool IsBaudRatesVisible
        {
            get => _isBaudRatesVisible;
            set => SetProperty(ref _isBaudRatesVisible, value);
        }

        private string _serialNumber;
        public string SerialNumber
        {
            get => _serialNumber;
            set => SetProperty(ref _serialNumber, value);
        }

        private bool _canEditSerialNumber;
        public bool CanEditSerialNumber
        {
            get => _canEditSerialNumber;
            set => SetProperty(ref _canEditSerialNumber, value);
        }

        private bool _isMaintenanceOnProgrammedDevice;
        public bool IsMaintenanceOnProgrammedDevice
        {
            get => _isMaintenanceOnProgrammedDevice;
            set => SetProperty(ref _isMaintenanceOnProgrammedDevice, value);
        }

        private bool _canEditMaintenanceOnProgrammedDevice;
        public bool CanEditMaintenanceOnProgrammedDevice
        {
            get => _canEditMaintenanceOnProgrammedDevice;
            set => SetProperty(ref _canEditMaintenanceOnProgrammedDevice, value);
        }

        private bool _mustUseKeys;
        public bool MustUseKeys
        {
            get => _mustUseKeys;
            set => SetProperty(ref _mustUseKeys, value);
        }

        private bool _mustDownloadKeys;
        public bool MustDownloadKeys
        {
            get => _mustDownloadKeys;
            set => SetProperty(ref _mustDownloadKeys, value);
        }

        private bool _canImportDeviceSecurityKeys;
        public bool CanImportDeviceSecurityKeys
        {
            get => _canImportDeviceSecurityKeys;
            set => SetProperty(ref _canImportDeviceSecurityKeys, value);
        }

        private bool _isImportDeviceSecurityKeysFromFileSupported;
        public bool IsImportDeviceSecurityKeysFromFileSupported
        {
            get => _isImportDeviceSecurityKeysFromFileSupported;
            set => SetProperty(ref _isImportDeviceSecurityKeysFromFileSupported, value);
        }

        private string _devicePassword;
        public string DevicePassword
        {
            get => _devicePassword;
            set => SetProperty(ref _devicePassword, value);
        }

        private bool _mustEditDevicePassword;
        public bool MustEditDevicePassword
        {
            get => _mustEditDevicePassword;
            set => SetProperty(ref _mustEditDevicePassword, value);
        }

        private bool _hasKeys;
        public bool HasKeys
        {
            get => _hasKeys;
            set => SetProperty(ref _hasKeys, value);
        }

        private bool _canConnectWithDevice;
        public bool CanConnectWithDevice
        {
            get => _canConnectWithDevice;
            set
            {
                SetProperty(ref _canConnectWithDevice, value);
                RaiseOnCanConnectWithDeviceChanged();
            }
        }

        private void RaiseOnCanConnectWithDeviceChanged()
        {
            OnCanConnectWithDeviceChanged?.Invoke(this, EventArgs.Empty);
        }

        private string _messageOpticalPortForModel;
        public string MessageOpticalPortForModel
        {
            get => _messageOpticalPortForModel;
            set => SetProperty(ref _messageOpticalPortForModel, value);
        }

        private bool _isOpticalPortVisible;
        public bool IsOpticalPortVisible
        {
            get => _isOpticalPortVisible;
            set => SetProperty(ref _isOpticalPortVisible, value);
        }

        private void CreateCommands()
        {
            ImportDeviceSecurityKeysFromFileCommand = new TrnTaskDelegateCommand(ImportDeviceSecurityKeysCommandFromFileAsync)
                                                        .ObservesCanExecute(() => CanImportDeviceSecurityKeys);
            IdentifyDeviceCommand = new TrnTaskDelegateCommand(CloseAsync)
                                        .ObservesCanExecute(() => CanConnectWithDevice);
        }

        public TrnTaskDelegateCommand ImportDeviceSecurityKeysFromFileCommand { get; protected set; }

        public TrnTaskDelegateCommand IdentifyDeviceCommand { get; protected set; }
    }
}
