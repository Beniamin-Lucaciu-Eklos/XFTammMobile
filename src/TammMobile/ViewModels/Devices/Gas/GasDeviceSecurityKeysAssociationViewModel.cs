using System;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasDeviceSecurityKeysAssociationViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private DeviceActivityBaseViewModel _context;
        public GasDeviceSecurityKeysAssociationViewModel(ITrnNavigationService navigationService,
                                                            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                                            DeviceActivityBaseViewModel context)
            : base(navigationService, uowFactory)
        {
            _context = context;
            Initialize();
        }

        private void Initialize()
        {
            ImportDeviceSecurityKeysFromFileCommand = new TrnTaskDelegateCommand(ImportDeviceSecurityKeysCommandFromFileAsync);
        }

        public void SetupValidation(string propertyName, TrnValidationRuleCollection rules)
        {
            AddRules();

            rules.Add(new TrnValidationRule(propertyName, () => Rules?[0]?.Apply()));
        }

        protected override void AddRules()
        {
            base.AddRules();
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

                        if (!keys.InstallerKey.IsNullOrWhiteSpace() || !keys.ManagementKey.IsNullOrWhiteSpace())
                        {
                            Bind(keys, file.FullPath);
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

        public void Bind(TammMobileDeviceSecurityKeysV1 deviceSecurityKeys, string keysFilePath)
        {
            if (!deviceSecurityKeys.InstallerKey.IsNullOrWhiteSpace())
            {
                InstallerKey = deviceSecurityKeys.InstallerKey;
            }

            if (!deviceSecurityKeys.ManagementKey.IsNullOrWhiteSpace())
            {
                ManagementKey = deviceSecurityKeys.ManagementKey;
            }

            DeviceSecurityKeysFilePath = keysFilePath;

            Validate();
        }

        public void OnSetupActivityForWriting(IDeviceValues valuesForWriting)
        {
            var deviceKeys = new TammMobileDeviceSecurityKeysV1
            {
                InstallerKey = InstallerKey,
                ManagementKey = ManagementKey
            };
            valuesForWriting.Keys.Acquire(DeviceSecurityKeys.Create(deviceKeys, DeviceSecurityKeysSourceKind.Imported));
        }

        private string _deviceSecurityKeysFilePath;
        public string DeviceSecurityKeysFilePath
        {
            get => _deviceSecurityKeysFilePath;
            set => SetProperty(ref _deviceSecurityKeysFilePath, value);
        }

        private string managementKey;
        public string ManagementKey
        {
            get => managementKey;
            set => SetProperty(ref managementKey, value);
        }

        private string _installerKey;
        public string InstallerKey
        {
            get => _installerKey;
            set => SetProperty(ref _installerKey, value);
        }

        public TrnTaskDelegateCommand ImportDeviceSecurityKeysFromFileCommand { get; protected set; }
    }
}
