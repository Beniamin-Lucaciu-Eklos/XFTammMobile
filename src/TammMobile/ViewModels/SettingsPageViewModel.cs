using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm;
using TammMobile.Core.Data;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Tsm.Comm;

namespace TammMobile.ViewModels
{
    public class SettingsPageViewModel : TMViewModel<IConfigurationUnitOfWork>
    {
        public SettingsPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IConfigurationUnitOfWork> uowFactory)
           : base(navigationService, uowFactory)
        {
            RevokeCommand = new TrnTaskDelegateCommand(RevokeAsync);
            SynchronizeCommand = CreateCommandWithErrorValidation(SynchronizeAsync);
            ShowCommDeviceSelectionDialogCommand = new TrnTaskDelegateCommand(ShowCommDeviceSelectionDialogAsync);
        }

        protected override async void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                CanNavigateToSettingsPage = false;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);

                await BindAsync();

                Validate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected override async void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedFrom(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected override bool OnCanNavigate(ITrnNavigationParameters parameters)
        {
            return RequestGoBack() && base.OnCanNavigate(parameters);
        }

        public override bool RequestGoBack()
        {
            if (IsSynchronizationNeeded())
            {
                Navigation.ShowMessageAsync(UnitOfWork.Context.Application.Title, "General_MessageMissingSynchronization".GetClientResource());
                return false;
            }

            return base.RequestGoBack();
        }

        protected override void AddRules()
        {
            Rules.Add(new TMValidationMandatoryRule(nameof(EipMode), () => !EipMode.IsNullOrWhiteSpace()));
            Rules.Add(ValidationExtensions.CreateMismatchValidationRule(nameof(EipMode),
                                                                        () => EipMode != UnitOfWork.Context.Application.Options.EipMode,
                                                                        () => false));

            Rules.Add(new TMValidationMandatoryRule(nameof(WebServiceURL), () => ValidateWebServiceUrl()));
            Rules.Add(ValidationExtensions.CreateMismatchValidationRule(nameof(WebServiceURL),
                                                            () => WebServiceURL != UnitOfWork.Context.Application.Options.WebServerAddress,
                                                            () => false));

            Rules.Add(new TMValidationMandatoryRule(nameof(WfmId), () => !WfmId.IsNullOrWhiteSpace()));
            Rules.Add(ValidationExtensions.CreateMismatchValidationRule(nameof(WfmId),
                                                    () => WfmId != UnitOfWork.Context.Application.Options.WfmId,
                                                    () => false));
        }

        protected override async void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            try
            {
                base.OnPropertyChanged(args);

                await SaveDeviceIfNeededAsync(args.PropertyName, CancellationToken.None);
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex, b => b.Add($"PropertyName: {args.PropertyName}"));
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task BindAsync()
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;
                using (MaskChanges())
                {
                    var svcOptions = UnitOfWork.Context.Application.Options;

                    WebServiceURL = svcOptions.WebServerAddress;
                    WfmId = svcOptions.WfmId;

                    ICommDevice commDevice = null;
                    if (!svcOptions.SerializedCommDevice.IsNullOrWhiteSpace())
                    {
                        commDevice = CommHelper.TryDeserializeICommDevice(svcOptions.SerializedCommDevice);
                    }
                    BindCommDevice(commDevice);

                    EipMode = svcOptions.EipMode;

                    HandHeldId = svcOptions.HandHeldId;

                    await BindLicenseStatusAndExpirationAsync(cancellationToken);
                }
            }
            catch (Exception ex)
            {
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task ShowCommDeviceSelectionDialogAsync()
        {
            try
            {
                var dlgCommDeviceSelection = await Navigation.ShowCommDeviceSelectionDialogAsync();
                if (!dlgCommDeviceSelection.Outcome.IsNullOrWhiteSpace())
                {
                    var serializedCommDevice = dlgCommDeviceSelection.Outcome;
                    ICommDevice commDevice = CommHelper.TryDeserializeICommDevice(serializedCommDevice);

                    BindCommDevice(commDevice);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void BindCommDevice(ICommDevice commDevice = null)
        {
            SelectedCommDevice = commDevice is not null ? new TrnUIValue<ICommDevice>(commDevice, commDevice.Name) : null;
        }

        private async Task BindLicenseStatusAndExpirationAsync(CancellationToken cancellationToken)
        {
            var licenseSettings = await UnitOfWork.SearchAppSettingsAsync
            (new List<string> { DbAppSettingKind.LicenseStatus, DbAppSettingKind.LicenseExpirationDate }, cancellationToken);

            var licenseStatus = licenseSettings.FirstOrDefault(x => x.Id == DbAppSettingKind.LicenseStatus);

            if (licenseStatus is null || licenseStatus.Value == TammMobileLicenseStatus.Absent.ToString())
                LicenseStatus = TammMobileLicenseStatus.Absent;
            else if (licenseStatus.Value == TammMobileLicenseStatus.Active.ToString() && UnitOfWork.IsLicenseActivated)
                LicenseStatus = TammMobileLicenseStatus.Active;
            else if (licenseStatus.Value == TammMobileLicenseStatus.Disabled.ToString())
                LicenseStatus = TammMobileLicenseStatus.Disabled;
            else if (licenseStatus.Value == TammMobileLicenseStatus.Requested.ToString())
                LicenseStatus = TammMobileLicenseStatus.Requested;
            else if (licenseStatus.Value == TammMobileLicenseStatus.Expired.ToString())
                LicenseStatus = TammMobileLicenseStatus.Expired;

            var licenseExpiration = licenseSettings.FirstOrDefault(x => x.Id == DbAppSettingKind.LicenseExpirationDate);
            LicenseExpiration = licenseExpiration?.Value.TryUnPackDateTimeyyyyMMddHHmm();
        }

        private async Task SynchronizeAsync()
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                using (MaskNavigation())
                {
                    using (var uowLogin = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<ILoginUnitOfWork>>().Create().Value)
                    {
                        uowLogin.Name = UnitOfWork.Name;
                        uowLogin.Logout();
                    }

                    TrnTaskOutcome<bool> outcome;

                    using (UnitOfWork.HoldConnection())
                    {
                        await SaveConfigurationDataAsync(cancellationToken);
                    }

                    outcome = await UnitOfWork.SynchronizeWithMdmAsync(Navigation);

                    if (outcome?.IsSuccess ?? false)
                    {
                        await Navigation.ShowMessageAsync(Resources.Client.Resources.General_Synchronization,
                                                            "General_SynchronizationComplete".GetClientResource());
                        await Navigation.NavigateToLoginPageAsync();
                    }
                    else if ((!outcome?.Canceled ?? false) && outcome?.Exception is not null)
                    {
                        await Navigation.ShowErrorAsync(Resources.Client.Resources.General_Synchronization, outcome.Exception.Message);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task RevokeAsync()
        {
            try
            {
                var choice = await Navigation.ShowQuestionAsync(Resources.Client.Resources.General_Information,
                                                            Resources.Client.Resources.General_MessageAskContinueWithRevokingTSMActivation);
                if (choice == TrnMessageBoxResult.Yes)
                {
                    await UnitOfWork.RevokeLicenseAsync(new TammMobileLicenseV1 { Status = TammMobileLicenseStatus.Absent.Wrap() }, CancellationToken.None);

                    LicenseStatus = TammMobileLicenseStatus.Absent;
                    LicenseExpiration = null;

                    await Navigation.GoBackAsync();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task SaveConfigurationDataAsync(CancellationToken cancellationToken)
        {
            try
            {
                //TMBL [SHARING] update options

                var options = UnitOfWork.Context.Application.Options.GetOptions();

                options.WebServerAddress = _webServiceURL?.Trim();
                options.WfmId = _wfmId?.Trim();
                options.SerializedCommDevice = SerializeSelectedDeviceAsString();
                options.EipMode = _eipMode?.Trim();
                options.HandHeldId = HandHeldId;
                options.DeviceId = UnitOfWork.TsmService.GetDeviceId();

                await UnitOfWork.SaveAppSettingsAsync(options, cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task SaveDeviceIfNeededAsync(string propertyName, CancellationToken cancellationToken)
        {
            if (!MaskedChanges
                && propertyName == nameof(SelectedCommDevice)
                && SelectedCommDevice?.Value is not null)
            {
                //TMBL [SHARING] update options

                var settings = UnitOfWork.Context.Application.Options.GetOptions();

                settings.SerializedCommDevice = SerializeSelectedDeviceAsString();

                await UnitOfWork.SaveAppSettingsAsync(settings, cancellationToken);
            }
        }

        private string SerializeSelectedDeviceAsString()
        {
            return _selectedCommDevice?.Value is not null ? CommHelper.SerializeICommDevice(_selectedCommDevice.Value) : null;
        }

        private TMValidationResult ValidateWebServiceUrl()
        {
            return string.IsNullOrWhiteSpace(WebServiceURL) ||
                   !Uri.IsWellFormedUriString(WebServiceURL, UriKind.Absolute) ?
                new TMValidationResult(TrnValidationStatus.Mandatory, Resources.BL.Resources.General_MessageAMMServiceAddressMandatory) :
                new TMValidationResult(TrnValidationStatus.None, "");
        }

        private bool IsSynchronizationNeeded()
        {
            bool isNeeded = false;

            var options = UnitOfWork.Context.Application.Options;

            isNeeded |= options.WebServerAddress != _webServiceURL?.Trim();
            isNeeded |= options.WfmId != _wfmId?.Trim();
            isNeeded |= options.EipMode != _eipMode?.Trim();

            return isNeeded;
        }

        private string _webServiceURL;
        public string WebServiceURL
        {
            get => _webServiceURL;
            set => SetProperty(ref _webServiceURL, value);
        }

        private string _wfmId;
        public string WfmId
        {
            get => _wfmId;
            set => SetProperty(ref _wfmId, value);
        }

        private TrnUIValue<ICommDevice> _selectedCommDevice;
        public TrnUIValue<ICommDevice> SelectedCommDevice
        {
            get => _selectedCommDevice;
            set
            {
                SetProperty(ref _selectedCommDevice, value);
            }
        }

        private string _eipMode;
        public string EipMode
        {
            get => _eipMode;
            set => SetProperty(ref _eipMode, value);
        }

        private string _handHeldId;
        public string HandHeldId
        {
            get => _handHeldId;
            set => SetProperty(ref _handHeldId, value);
        }

        private TammMobileLicenseStatus _licenseStatus;
        public TammMobileLicenseStatus LicenseStatus
        {
            get => _licenseStatus;
            set => SetProperty(ref _licenseStatus, value);
        }

        private DateTime? _licenseExpiration;
        public DateTime? LicenseExpiration
        {
            get => _licenseExpiration;
            set => SetProperty(ref _licenseExpiration, value);
        }

        public string DeviceState { get; private set; }

        public TrnTaskDelegateCommand SynchronizeCommand { get; private set; }
        public TrnTaskDelegateCommand RevokeCommand { get; private set; }

        public TrnTaskDelegateCommand ShowCommDeviceSelectionDialogCommand { get; private set; }
    }
}