using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Mdm;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices.Electric.SMPR.Tariff;
using TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public abstract partial class SMPRActivityBaseViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        protected const int PODMinLength = 14;
        protected const int PODMaxLength = 16;
        private bool _initialCanGoBack;
        private readonly Lazy<ISMPRLauncherService> _svcSMPRLauncher;
        protected AppToAppIncomingData _incomingData;
        protected AppToAppOutcomingData _outcomingData;

        protected SMPRActivityBaseViewModel(ITrnNavigationService navigationService,
                                            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                            Lazy<ISMPRLauncherService> svcSMPRLauncher)
            : base(navigationService, uowFactory)
        {
            _svcSMPRLauncher = svcSMPRLauncher;
            WeekTariffConfiguration = new SMPRWeekTariffConfigurationViewModel(Navigation, uowFactory);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                _initialCanGoBack = UnitOfWork.Context.CanGoBack;
                UnitOfWork.Context.CanGoBack = !UnitOfWork.Context.Application.IsAppToApp;

                DeviceSecurityKeys = new TammMobileDeviceSecurityKeysV1();
                IsDeviceSecurityKeysEnabled = true;

                DisconnectableSupplyItems = new List<TrnUIEnumValue<TMDisconnectableSupply>>();
                DisconnectableSupplyItems.Add(new TrnUIEnumValue<TMDisconnectableSupply>(TMDisconnectableSupply.Allowed, UnitOfWork.Resources));
                DisconnectableSupplyItems.Add(new TrnUIEnumValue<TMDisconnectableSupply>(TMDisconnectableSupply.NotAllowed, UnitOfWork.Resources));

                SupplyTypes = new List<TrnUIEnumValue<DeviceElectricSupplyKind>>();
                SupplyTypes.Add(new TrnUIEnumValue<DeviceElectricSupplyKind>(DeviceElectricSupplyKind.Bidirectional, UnitOfWork.Resources));
                SupplyTypes.Add(new TrnUIEnumValue<DeviceElectricSupplyKind>(DeviceElectricSupplyKind.Unidirectional, UnitOfWork.Resources));

                Languages = new List<TrnUIEnumValue<MdmDeviceLanguage>>();

                SMPRConstants.AllowedLanguages.Each(x =>
                    Languages.Add(new TrnUIEnumValue<MdmDeviceLanguage>(x, UnitOfWork.Resources))
                );

                SampleFrequencies = new List<uint?> { 15, 30, 60 };

                SupplyStatuses = new List<TrnUIEnumValue<MdmSupplyStatus>>();
                SupplyStatuses.Add(new TrnUIEnumValue<MdmSupplyStatus>(MdmSupplyStatus.Activated, UnitOfWork.Resources));
                SupplyStatuses.Add(new TrnUIEnumValue<MdmSupplyStatus>(MdmSupplyStatus.Disconnected, UnitOfWork.Resources));

                BillingPeriodicities = new List<uint?> { 1, 2, 3, 4, 6, 12 };

                NetworkConnectionKinds = new List<TrnUIEnumValue<MdmNetworkConnectionKind>>();
                NetworkConnectionKinds.Add(new TrnUIEnumValue<MdmNetworkConnectionKind>(MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork, UnitOfWork.Resources));
                NetworkConnectionKinds.Add(new TrnUIEnumValue<MdmNetworkConnectionKind>(MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged, UnitOfWork.Resources));
                NetworkConnectionKinds.Add(new TrnUIEnumValue<MdmNetworkConnectionKind>(MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged, UnitOfWork.Resources));
                NetworkConnectionKinds.Add(new TrnUIEnumValue<MdmNetworkConnectionKind>(MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork, UnitOfWork.Resources));

                Tsens = new List<uint?> { 0, 1, 64, 128, 255 };

                WeekTariffConfiguration.Initialize(parameters);

                CompleteWorkOrderCommand = new TrnTaskDelegateCommand(CompleteWorkOrderAsync);
                ImportDeviceSecurityKeysCommandFromFile = new TrnTaskDelegateCommand(ImportDeviceSecurityKeysFromFileAsync)
                    .ObservesCanExecute(() => IsDeviceSecurityKeysEnabled);
                DownloadDeviceSecurityKeysCommand = new TrnTaskDelegateCommand(DownloadDeviceSecurityKeysAsync)
                    .ObservesCanExecute(() => IsDeviceSecurityKeysEnabled);
                ProceedCommand = new TrnTaskDelegateCommand(ProceedAsync);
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

            Rules.Add(new TMValidationMandatoryRule(nameof(SelectedModel),
                        () => SelectedModel is not null
                                && SelectedModel?.Value != DeviceModelKind.Undefined, "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(SerialNumber),
                        () => !IsMandatoryButNullSerialNumber(), "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(SerialNumber),
                        IsValidSerialNumber, "General_InsertedDataInvalid".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(SerialNumber),
                        () =>
                        {
                            return SerialNumber.IsNullOrWhiteSpace() || !IsSerialNumberMismatchingSelectedModel();
                        }, "Devices_SerialNumberModelMismatch".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(IsDeviceSecurityKeysEnabled), () => HasDeviceSecurityKeys));

            Rules.Add(new TMValidationMandatoryRule(nameof(POD),
                        () => !(IsPODSupported && POD.IsNullOrWhiteSpace()), "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(POD),
                        () =>
                        {
                            if (!IsPODSupported || POD.IsNullOrWhiteSpace())
                                return true;
                            else
                                return POD.Length >= PODMinLength && POD.Length <= PODMaxLength;
                        }, "General_InsertedDataInvalid".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(AvailablePowerkWT1),
                        () => !(IsAvailablePowerkWT1Supported && AvailablePowerkWT1 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(AvailablePowerkWT2),
                        () => !(IsAvailablePowerkWT2Supported && AvailablePowerkWT2 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(AvailablePowerkWT3),
                        () => !(IsAvailablePowerkWT3Supported && AvailablePowerkWT3 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(AvailablePowerkWT4),
                        () => !(IsAvailablePowerkWT4Supported && AvailablePowerkWT4 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(AvailablePowerkWT5),
                        () => !(IsAvailablePowerkWT5Supported && AvailablePowerkWT5 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(AvailablePowerkWT6),
                        () => !(IsAvailablePowerkWT6Supported && AvailablePowerkWT6 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(ContractualPowerkWT1),
                        () => !(IsContractualPowerkWT1Supported && ContractualPowerkWT1 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(ContractualPowerkWT2),
                        () => !(IsContractualPowerkWT2Supported && ContractualPowerkWT2 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(ContractualPowerkWT3),
                        () => !(IsContractualPowerkWT3Supported && ContractualPowerkWT3 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(ContractualPowerkWT4),
                        () => !(IsContractualPowerkWT4Supported && ContractualPowerkWT4 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(ContractualPowerkWT5),
                        () => !(IsContractualPowerkWT5Supported && ContractualPowerkWT5 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(ContractualPowerkWT6),
                        () => !(IsContractualPowerkWT6Supported && ContractualPowerkWT6 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(PowerReductionFactor),
                        () => !(IsPowerReductionFactorSupported && PowerReductionFactor is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(DisconnectableSupply),
                        () => !(IsDisconnectableSupplySupported && DisconnectableSupply is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(KAPI),
                        () => !(IsKapiKasiSupported && KAPI is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(KASI),
                        () => !(IsKapiKasiSupported && KASI is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(SampleFrequency),
                () => !(IsSampleFrequencySupported && SampleFrequency is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(SupplyStatus),
                () => !(IsSupplyStatusSupported && SupplyStatus is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(BillingStartDate),
                () => !(IsBillingStartDateSupported && BillingStartDate is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(BillingPeriodicity),
                () => !(IsBillingPeriodicitySupported && BillingPeriodicity is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(CalendarCode),
                () => !(IsCalendarCodeSupported && CalendarCode.IsNullOrWhiteSpace())));

            Rules.Add(new TMValidationMandatoryRule(nameof(PegiCode),
                () => !(IsPegiCodeSupported && PegiCode.IsNullOrWhiteSpace())));

            Rules.Add(new TMValidationMandatoryRule(nameof(TariffCode),
                () => !(IsTariffCodeSupported && TariffCode.IsNullOrWhiteSpace())));

            Rules.Add(new TMValidationMandatoryRule(nameof(SelectedLanguage),
                () => !(IsSelectedLanguageSupported && SelectedLanguage.IsNullOrWhiteSpace())));
        }

        protected sealed override void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);

                if (parameters.ContainsKey(nameof(AppToAppIncomingData)))
                {
                    _incomingData = parameters.GetValue<AppToAppIncomingData>(nameof(AppToAppIncomingData));
                }

                if (parameters.ContainsKey(nameof(AppToAppOutcomingData)))
                {
                    _outcomingData = parameters.GetValue<AppToAppOutcomingData>(nameof(AppToAppOutcomingData));
                }

                if (parameters.GetNavigationMode() != NavigationMode.Back)
                {
                    Bind();
                    Validate();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                Navigation.ShowErrorAsync(ex);
            }
        }

        protected sealed override void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedFrom(parameters);

            UnitOfWork.Context.CanGoBack = _initialCanGoBack;
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            try
            {
                base.OnPropertyChanged(args);

                if (!MaskedChanges)
                {
                    if (args.PropertyName == nameof(SelectedModel))
                        OnSelectedModelPropertyChanged();
                    else if (args.PropertyName == nameof(SerialNumber))
                        OnSerialNumberPropertyChanged();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        private void OnSelectedModelPropertyChanged()
        {
            BindActivityParameters();
            Validate();
        }

        private void OnSerialNumberPropertyChanged()
        {
            TammMobileDeviceSecurityKeysV1 keys = null;

            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                if (DeviceSecurityKeys is not null)
                {
                    keys = new TammMobileDeviceSecurityKeysV1
                    {
                        Token = DeviceSecurityKeys.Token
                    };
                }
            }

            BindDeviceSecurityKeys(keys);

            var modelName = EnelHelper.GetDeviceModelKindFromSerialNumber(SerialNumber, MustGroupDeviceModels());

            SelectedModel = FindBoundModel(modelName);

            EnableDownloadAndImportDeviceSecurityKeys(SelectedModel?.Value);

            Validate();
        }

        private bool MustGroupDeviceModels()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                bool isInstallation = _incomingData.WorkOrder.Code == MdmWorkOrderCode.Installation
                                        || ((_incomingData.WorkOrder.Code == MdmWorkOrderCode.Substitution
                                               || _incomingData.WorkOrder.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                                               || _incomingData.WorkOrder.Code == MdmWorkOrderCode.Shifting)
                                            && _incomingData.ActivityCode == MdmCommandCode.Installation);
                return isInstallation;
            }
            else
            {
                return false;
            }
        }

        private bool IsMandatoryButNullSerialNumber()
        {
            try
            {
                if (IsSerialNumberNeeded())
                    return SerialNumber.IsNullOrWhiteSpace();
                else
                    return false;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return true;
            }
        }

        protected abstract bool IsSerialNumberNeeded();

        private bool IsValidSerialNumber()
        {
            try
            {
                bool validateSerialNumber()
                {
                    bool isValid = SerialNumber?.Length == EnelHelper.SerialNumberLength;
                    if (isValid)
                    {
                        var modelName = EnelHelper.GetDeviceModelKindFromSerialNumber(SerialNumber, MustGroupDeviceModels());
                        isValid = modelName != DeviceModelKind.Undefined;
                    }
                    return isValid;
                }

                bool isValidSerialNumber;

                if (!IsSerialNumberNeeded())
                {
                    if (SerialNumber.IsNullOrWhiteSpace())
                        isValidSerialNumber = true;
                    else
                        isValidSerialNumber = validateSerialNumber();
                }
                else
                    isValidSerialNumber = validateSerialNumber();

                return isValidSerialNumber;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return false;
            }
        }

        private bool IsSerialNumberMismatchingSelectedModel()
        {
            var modelName = EnelHelper.GetDeviceModelKindFromSerialNumber(SerialNumber, MustGroupDeviceModels());
            bool isMatch = modelName == DeviceModelKind.Undefined || modelName == SelectedModel?.Value;
            return !isMatch;
        }

        protected abstract bool IsDeviceSecurityKeysNeeded();

        protected abstract bool IsKapiKasiNeeded();

        protected abstract bool IsDisconnectableSupplyNeeded();

        protected abstract bool IsPODNeeded();

        protected abstract bool IsAlternativeSupplyPointCodeNeeded();

        protected abstract bool IsAvailableAndContractualPowersNeeded();

        protected abstract bool IsReductionFactorNeeded();

        protected abstract bool IsTariffCodeNeeded();

        protected abstract bool IsTariffConfigurationsNeeded();

        protected abstract bool IsSupplyTypeNeeded();

        protected abstract bool IsLanguageNeeded();

        protected abstract bool IsTraderPropertiesNeeded();

        protected abstract bool IsMainSecondGenerationPropertiesNeeded();

        protected abstract bool IsRemovalReadingsNeeded();

        protected abstract bool IsNetworkConnectionKindNeeded();

        protected void FillRequestWithIdentity(ISMPRRequest request)
        {
            var device = UnitOfWork.Context.Stage.Device;

            request.SMPRToken = DeviceSecurityKeys.Token;
            request.MeterCode = device.CECode;
            request.MeterSerialNumber = device.CESerialNumber;

            request.K1 = DeviceSecurityKeys.K1;
            request.K2 = DeviceSecurityKeys.K2.IfNullOrEmpty(() => DeviceSecurityKeys.InstallerKey);

            var context = UnitOfWork.Context;
            var swMeterProgrammerId = context.Application.SoftwareOptions
                                        .Find(context.User.CompanyId, MdmSwSettingConstants.TammMobileParamCodeForMeterProgrammerId);
            request.MeterProgrammerId = swMeterProgrammerId?.Value;
        }

        protected virtual void FillRequestWithProgrammingParameters(ISMPRRequest request)
        {
            if (IsPODSupported)
            {
                request.Pod = POD;
            }

            if (IsAlternativeSupplyPointCodeSupported)
            {
                request.AlternativeSupplyPointCode = AlternativeSupplyPointCode;
            }

            if (IsKapiKasiSupported)
            {
                request.Kapi = KAPI;
                request.Kasi = KASI;
            }

            if (IsAvailableAndContractualPowersNeeded())
            {
                request.AvailablePowerT1 = AvailablePowerkWT1.ConvertKiloWattToWatt() ?? 0;
                request.AvailablePowerT2 = AvailablePowerkWT2.ConvertKiloWattToWatt() ?? 0;
                request.AvailablePowerT3 = AvailablePowerkWT3.ConvertKiloWattToWatt() ?? 0;
                request.AvailablePowerT4 = AvailablePowerkWT4.ConvertKiloWattToWatt() ?? 0;
                request.AvailablePowerT5 = AvailablePowerkWT5.ConvertKiloWattToWatt() ?? 0;
                request.AvailablePowerT6 = AvailablePowerkWT6.ConvertKiloWattToWatt() ?? 0;

                request.ContractualPowerT1 = ContractualPowerkWT1.ConvertKiloWattToWatt() ?? 0;
                request.ContractualPowerT2 = ContractualPowerkWT2.ConvertKiloWattToWatt() ?? 0;
                request.ContractualPowerT3 = ContractualPowerkWT3.ConvertKiloWattToWatt() ?? 0;
                request.ContractualPowerT4 = ContractualPowerkWT4.ConvertKiloWattToWatt() ?? 0;
                request.ContractualPowerT5 = ContractualPowerkWT5.ConvertKiloWattToWatt() ?? 0;
                request.ContractualPowerT6 = ContractualPowerkWT6.ConvertKiloWattToWatt() ?? 0;
            }

            if (IsPowerReductionFactorSupported)
            {
                request.PowerReductionFactor = (int)(PowerReductionFactor ?? 0);
            }

            if (IsDisconnectableSupplySupported)
            {
                request.DisconnectableSupply = DisconnectableSupply.Value;
            }

            if (IsSupplyTypeSupported)
            {
                request.SupplyType = SupplyType?.Value;
            }

            if (IsSelectedLanguageSupported)
            {
                request.DeviceSelectedLanguage = SelectedLanguage?.Value.ToString();
            }

            if (IsTariffCodeSupported)
            {
                request.TariffCode = TariffCode;
            }

            if (IsMainSecondGenerationPropertiesNeeded())
            {
                request.SupplyStatus = SupplyStatus?.Value;
                request.SupplyStartDate = SupplyStartDate;
                request.SupplyEndDate = SupplyEndDate;
                request.BillingStartDate = BillingStartDate;
                request.BillingPeriodicity = BillingPeriodicity;
                request.NetworkConnectionKind = IsNetworkConnectionKindSupported ? NetworkConnectionKind?.Value : null;
                request.Tsen = Tsen;
                request.PegiCode = PegiCode;
                request.DeviceDisplayCode = DisplayCode;
                request.LoadProfileSamplingFrequency = SampleFrequency;
                request.CalendarCode = CalendarCode;
            }

            if (IsTraderPropertiesNeeded())
            {
                request.DeviceDisplayCustomMessage1 = Message1;
                request.DeviceDisplayCustomMessage2 = Message2;
                request.DeviceDisplayCustomMessage3 = Message3;
                request.DeviceDisplayCustomMessage4 = Message4;
                request.DeviceDisplayCustomMessage5 = Message5;
                request.DeviceDisplayTraderDescription = TraderDescription;
                request.DeviceDisplayTraderPhoneNumber = TraderPhone;
                request.DeviceDisplayCustomerCode = CustomerCode;
                request.DeviceDisplaySupplyContractStartDate = SupplyContractStartDate;
            }

            if (IsRemovalReadingsNeeded())
            {
                request.RemovalReadingsTimestamp = CurrentReadingTimestamp;
                request.RemovalReadingsActiveEnergyT1 = CurrentActiveEnergyInputT1;
                request.RemovalReadingsActiveEnergyT2 = CurrentActiveEnergyInputT2;
                request.RemovalReadingsActiveEnergyT3 = CurrentActiveEnergyInputT3;
                request.RemovalReadingsActiveEnergyT4 = CurrentActiveEnergyInputT4;
                request.RemovalReadingsActiveEnergyT5 = CurrentActiveEnergyInputT5;
                request.RemovalReadingsActiveEnergyT6 = CurrentActiveEnergyInputT6;
                request.LastBillingReadingsTimestamp = PreviousReadingTimestamp;
                request.LastBillingReadingsActiveEnergyT1 = PreviousActiveEnergyInputT1;
                request.LastBillingReadingsActiveEnergyT2 = PreviousActiveEnergyInputT2;
                request.LastBillingReadingsActiveEnergyT3 = PreviousActiveEnergyInputT3;
                request.LastBillingReadingsActiveEnergyT4 = PreviousActiveEnergyInputT4;
                request.LastBillingReadingsActiveEnergyT5 = PreviousActiveEnergyInputT5;
                request.LastBillingReadingsActiveEnergyT6 = PreviousActiveEnergyInputT6;
            }

            //TMBL 0 Tariff
            if (IsTariffConfigurationsNeeded())
            {
                request.TariffConfigurations = WeekTariffConfiguration.GetTariffConfigurationData();
            }
        }

        //TMBL SM-PR Proceed
        protected async Task ProceedAsync()
        {
            try
            {
                if (Validate())
                {
                    var device = EnelHelper.CreateDeviceFromSerialNumber(SerialNumber, MustGroupDeviceModels(), UnitOfWork.Logger);

                    if (device?.Model.Kind == DeviceModelKind.Undefined)
                        device = EnelHelper.CreateDeviceFromModelKind(SelectedModel.Value, UnitOfWork.Logger);

                    UnitOfWork.Context.Stage.Device.Acquire(device);

                    var activityCode = GetActivityCode();
                    var additionalReadings = new DeviceReadings();

                    await PerformPreviousReadingsIfNeeded(activityCode, additionalReadings);

                    var result = OnProceed(_svcSMPRLauncher.Value);

                    var smprOutcome = await result;

                    IsActivityPerformSuccessful = smprOutcome.IsSuccess;
                    RaisePropertyChanged(nameof(IsActivityPerformSuccessful));

                    IsActivityPerformed = smprOutcome.IsPerformed;
                    RaisePropertyChanged(nameof(IsActivityPerformed));

                    if (IsActivityPerformed)
                    {
                        if (IsActivityPerformSuccessful)
                        {
                            //assign missing parameter to UI Programming Parameters
                            string pdm = POD?.Trim();
                            if (pdm.IsNullOrWhiteSpace())
                            {
                                pdm = smprOutcome.METER.CUST_ID_INFORCE?.Trim();
                            }

                            POD = pdm;

                            AssignSMPRResponseDataToContextDevice(smprOutcome, additionalReadings);
                        }

                        AssignUIProgrammingParametersToContext();

                        var dtDevice = EnelHelper.ComputeExecutionDateOrDefault(smprOutcome.EXECUTION_DATE);

                        var activityResult = IsActivityPerformSuccessful ? TammMobileActivityResult.Success : TammMobileActivityResult.Failed;

                        if (IsActivityPerformSuccessful)
                        {
                            var contextDevice = UnitOfWork.Context.Stage.Device;

                            if (activityCode == MdmCommandCode.Installation)
                            {
                                BindDeviceModelAndSerialNumber(contextDevice.SerialNumber.Value, contextDevice.Model.Kind);
                            }

                            BindStatusWords();
                            BindReadings(contextDevice.Readings);
                        }

                        if (!IsActivityPerformSuccessful
                            && activityCode == MdmCommandCode.Removal
                            && UnitOfWork.Context.Stage.RequestSource == TammMobileHandHeldRequestSource.WorkForceOrder)
                        {
                            var choice = await ManageRemovalWithoutReadingsFromMeter(activityCode, dtDevice, smprOutcome);
                            if (choice != ActivityWarningDialogResult.None)
                                return;
                        }

                        if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
                        {
                            FillOutcomingActivity(activityCode, BuildDeviceCommunication(smprOutcome), dtDevice, activityResult);
                        }

                        if (IsActivityPerformSuccessful)
                        {
                            if (UnitOfWork.Context.Stage.RequestSource == TammMobileHandHeldRequestSource.WorkOrder && _incomingData.SkipActivityOutcomeConfirmationFromUser)
                            {
                                await CompleteWorkOrderAsync();
                                return;
                            }
                        }

                        if (UnitOfWork.Context.Stage.RequestSource == TammMobileHandHeldRequestSource.WorkForceOrder)
                        {
                            _outcomingData.Result = IsActivityPerformed ? AppToAppExecutionResult.Executed : AppToAppExecutionResult.Canceled;

                            await GoBackWithOutcome(outcomeParameters => { });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task PerformPreviousReadingsIfNeeded(string activityCode, ITammMobileDeviceReadingsV1 additionalReadings)
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var workOrder = _incomingData.WorkOrder;

                if (activityCode == MdmCommandCode.Removal
                    && (workOrder.Code == MdmWorkOrderCode.Substitution
                        || _incomingData.WorkOrder.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                        || workOrder.Code == MdmWorkOrderCode.Shifting
                        || _incomingData.MustAcquireReadingsWhenRemoving))
                {
                    var previousPeriodReadingRequest = _svcSMPRLauncher.Value.PreviousPeriodReading();
                    FillRequestWithIdentity(previousPeriodReadingRequest);

                    var previousPeriodReadingResult = await _svcSMPRLauncher.Value.PerformRequest(previousPeriodReadingRequest, UnitOfWork.Logger);

                    if (previousPeriodReadingResult.IsPerformed)
                    {
                        var meterContent = previousPeriodReadingResult.METER;

                        DateTime previousReadingsTimestamp = EnelHelper.ComputePreviousReadingsTimestamp(meterContent.DT_EXECUTION_PREVIOUS);
                        AssignSMPRResponseReadingsToContextDevice(meterContent.PreviousReadings, additionalReadings, previousReadingsTimestamp);
                    }

                    await UnitOfWork.Waiting(Navigation, null, "WaitingForRemovalInSubstitutionWorkOrder".GetClientResource(), 1000);
                }
            }
        }

        private void FillOutcomingActivity(string activityCode, TammMobileDeviceCommunicationV1 commOutcome, DateTime dtDevice, TammMobileActivityResult activityResult)
        {
            _outcomingData.Activities
                                .First(x => x.ActivityCode == activityCode)
                                .Assign(_incomingData.WorkOrder, UnitOfWork.Context)
                                .Assign(UnitOfWork.Context.Stage.Device, UnitOfWork.ProgrammingDeviceValues)
                                .AssignIfNotNull(commOutcome)
                                .Assign(activityResult, dtDevice, MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice, UnitOfWork.Context);
        }

        private async Task<ActivityWarningDialogResult> ManageRemovalWithoutReadingsFromMeter(string activityCode, DateTime dtDevice, ISMPRResponse smprOutcome)
        {
            var userChoice = await OpenWarningFrameAsync();

            Func<string> buildSmprNotes = () => "[" + smprOutcome.ResultError + " " + ((int)(smprOutcome.ResultCode)).ToString() + "]";

            if (userChoice == ActivityWarningDialogResult.TryAgain)
            {
                await StartInvokeOnMainThreadAsync(ProceedAsync);
            }
            else if (userChoice == ActivityWarningDialogResult.CompleteWithoutReading)
            {
                //Frame con la nota e registrazione attività con esito positivo...
                //Deve essere visualizzato l'output di SM-PR...
                //TODO: aggiungee una textBox aggiuntiva per la nota opzionale dell'operatore?
                var vm = new SMPRWorkForceActivityViewModel(new DbWorkForceActivity());
                vm.Activity.OperatorNotes = buildSmprNotes() + Environment.NewLine;

                var activityNoteInfo = await OpenActivityNoteAsync(vm);

                if (activityNoteInfo?.SaveRequested ?? false)
                {
                    FillOutcomingActivity(activityCode, BuildDeviceCommunication(smprOutcome), dtDevice, TammMobileActivityResult.Success);

                    _outcomingData.Result = AppToAppExecutionResult.Executed;

                    await GoBackWithOutcome(outcomeParameters =>
                    {
                        outcomeParameters.Add(nameof(DbWorkForceActivity.OperatorNotes), activityNoteInfo.OperatorNotes.Trim(Environment.NewLine.ToCharArray()));
                    });
                }
                else
                {
                    userChoice = ActivityWarningDialogResult.None;
                }
            }
            else
            {
                FillOutcomingActivity(activityCode, BuildDeviceCommunication(smprOutcome), dtDevice, TammMobileActivityResult.Failed);

                _outcomingData.Result = AppToAppExecutionResult.Executed;

                await GoBackWithOutcome(outcomeParameters =>
            {
                string operatorNotes = buildSmprNotes();
                outcomeParameters.Add(nameof(DbWorkForceActivity.OperatorNotes), operatorNotes);
            });
            }

            return userChoice;
        }

        protected virtual async Task CompleteWorkOrderAsync()
        {
            try
            {
                if (UnitOfWork.Context.Application.IsAppToApp)
                {
                    UnitOfWork.Context.Application.AppToApp.Terminate(IsActivityPerformed, _outcomingData, UnitOfWork.Context);
                    return;
                }
                else if (UnitOfWork.Context.Stage.RequestSource == TammMobileHandHeldRequestSource.WorkForceOrder)
                {
                    AssignUIProgrammingParametersToContext();

                    var activityCode = GetActivityCode();

                    var dtDevice = EnelHelper.ComputeExecutionDateOrDefault(DateTime.Now);

                    var activityResult = TammMobileActivityResult.NotExecuted;

                    FillOutcomingActivity(activityCode, new TammMobileDeviceCommunicationV1(), dtDevice, activityResult);

                    _outcomingData.Result = IsActivityPerformed ? AppToAppExecutionResult.Executed : AppToAppExecutionResult.Canceled;

                    await GoBackWithOutcome(outcomeParameters =>
                    {
                        outcomeParameters.Add(nameof(WorkForceActivityStatus.WithDrawal), true);
                    });

                    return;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private TammMobileDeviceCommunicationV1 BuildDeviceCommunication(ISMPRResponse outcome)
        {
            if (outcome.RequestRawContent.IsNullOrEmpty() && outcome.ResponseRawContent.IsNullOrEmpty())
                return null;

            var session = new TammMobileDeviceCommunicationV1();

            if (!outcome.RequestRawContent.IsNullOrEmpty())
            {
                session.RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                {
                    Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                    Value = outcome.RequestRawContent
                };
            }

            if (!outcome.ResponseRawContent.IsNullOrEmpty())
            {
                session.ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                {
                    Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                    Value = outcome.ResponseRawContent
                };
            }

            return session;
        }

        private async Task GoBackWithOutcome(Action<TrnViewParameters> buildParameters)
        {
            TrnViewParameters outcomeParameters = ActivityPagesHelper.BuildActivityPageParameters(_incomingData, _outcomingData, UnitOfWork);

            buildParameters(outcomeParameters);

            await Navigation.NavigationService.GoBackAsync(outcomeParameters);
        }

        private void AssignSMPRResponseDataToContextDevice(ISMPRResponse outcome, ITammMobileDeviceReadingsV1 additionalReadings)
        {
            var meterContent = outcome.METER;
            var serialNumber = EnelHelper.ComposeSerialNumber(meterContent.METER_CODE, meterContent.METER_SERIAL_NUMBER);

            UnitOfWork.Context.Stage.Device.Acquire(EnelHelper.CreateDeviceFromSerialNumber(serialNumber, MustGroupDeviceModels(), UnitOfWork.Logger));

            ITMDevice device = UnitOfWork.Context.Stage.Device;

            device.SerialNumber.SetValue(serialNumber);
            device.DeviceId.SetValue(meterContent.ADCE?.ToLower());
            device.SupplyPointCode.SetValue(POD.IfNullOrWhiteSpace(() => meterContent.CUST_ID_INFORCE?.Trim()));
            device.StatusWord = meterContent.NORMAL_STATUS_WORD;
            device.ExtendedStatusWord = meterContent.EXTENDED_STATUS_WORD;
            device.ExtendedStatusWord2 = meterContent.EXTENDED_STATUS_WORD_2;
            device.ExtendedStatusWord3 = meterContent.EXTENDED_STATUS_WORD_3;
            device.HwVersion = meterContent.HARDWARE_VERSION;
            device.SwVersion = meterContent.SOFTWARE_VERSION;
            device.SwVersion2 = meterContent.APP2_SOFTWARE_VERSION;
            device.FixedSwVersion = meterContent.SWVRFIXED;
            device.DisconnectableSupply = meterContent.DISI_INFORCE;
            device.BidirectionalSupply = meterContent.BIDIR is not null ? (bool?)(meterContent.BIDIR == 2) : null;

            if (!meterContent.NETWORK_VOLTAGE.IsNullOrEmpty())
            {
                switch (meterContent.NETWORK_VOLTAGE)
                {
                    case "N":
                        device.NetworkVoltageKind = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork;
                        break;
                    case "Q":
                        device.NetworkVoltageKind = MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork;
                        break;
                    case "C":
                        device.NetworkVoltageKind = MdmNetworkVoltageKind.ThreePhase127VWithoutNeutralNetwork;
                        break;
                    default:
                        device.NetworkVoltageKind = null;
                        break;
                }
            }

            var readings = device.Readings;

            DateTime readingsTimestamp = ComputeReadingsTimestamp(outcome);

            if (InterestedToPreviousReadings)
                AssignSMPRResponseReadingsToContextDevice(meterContent.PreviousReadings, readings, readingsTimestamp);
            else
                AssignSMPRResponseReadingsToContextDevice(meterContent.CurrentReadings, readings, readingsTimestamp);

            device.AdditionalReadings.Acquire(additionalReadings);
        }

        protected virtual bool InterestedToPreviousReadings => false;

        private void AssignSMPRResponseReadingsToContextDevice(ISMPRReadingsMeterContent meterReadingsContent, ITammMobileDeviceReadingsV1 deviceReadings, DateTime readingsTimestamp)
        {
            deviceReadings.Timestamp = readingsTimestamp;

            deviceReadings.ActiveEnergy = meterReadingsContent?.ACTIVE_ENERGY;
            deviceReadings.ActiveEnergyT1 = meterReadingsContent?.ACTIVE_ENERGY_T1;
            deviceReadings.ActiveEnergyT2 = meterReadingsContent?.ACTIVE_ENERGY_T2;
            deviceReadings.ActiveEnergyT3 = meterReadingsContent?.ACTIVE_ENERGY_T3;
            deviceReadings.ActiveEnergyT4 = meterReadingsContent?.ACTIVE_ENERGY_T4;
            deviceReadings.ActiveEnergyT5 = meterReadingsContent?.ACTIVE_ENERGY_T5;
            deviceReadings.ActiveEnergyT6 = meterReadingsContent?.ACTIVE_ENERGY_T6;

            deviceReadings.ActiveEnergyOutput = meterReadingsContent?.ACTIVE_ENERGY_OUTPUT;
            deviceReadings.ActiveEnergyOutputT1 = meterReadingsContent?.ACTIVE_ENERGY_OUTPUT_T1;
            deviceReadings.ActiveEnergyOutputT2 = meterReadingsContent?.ACTIVE_ENERGY_OUTPUT_T2;
            deviceReadings.ActiveEnergyOutputT3 = meterReadingsContent?.ACTIVE_ENERGY_OUTPUT_T3;
            deviceReadings.ActiveEnergyOutputT4 = meterReadingsContent?.ACTIVE_ENERGY_OUTPUT_T4;
            deviceReadings.ActiveEnergyOutputT5 = meterReadingsContent?.ACTIVE_ENERGY_OUTPUT_T5;
            deviceReadings.ActiveEnergyOutputT6 = meterReadingsContent?.ACTIVE_ENERGY_OUTPUT_T6;

            deviceReadings.ReactiveEnergy = meterReadingsContent?.REACTIVE_ENERGY;
            deviceReadings.ReactiveEnergyT1 = meterReadingsContent?.REACTIVE_ENERGY_T1;
            deviceReadings.ReactiveEnergyT2 = meterReadingsContent?.REACTIVE_ENERGY_T2;
            deviceReadings.ReactiveEnergyT3 = meterReadingsContent?.REACTIVE_ENERGY_T3;
            deviceReadings.ReactiveEnergyT4 = meterReadingsContent?.REACTIVE_ENERGY_T4;
            deviceReadings.ReactiveEnergyT5 = meterReadingsContent?.REACTIVE_ENERGY_T5;
            deviceReadings.ReactiveEnergyT6 = meterReadingsContent?.REACTIVE_ENERGY_T6;

            deviceReadings.ReactiveEnergyOutput = meterReadingsContent?.REACTIVE_ENERGY_OUTPUT;
            deviceReadings.ReactiveEnergyOutputT1 = meterReadingsContent?.REACTIVE_ENERGY_OUTPUT_T1;
            deviceReadings.ReactiveEnergyOutputT2 = meterReadingsContent?.REACTIVE_ENERGY_OUTPUT_T2;
            deviceReadings.ReactiveEnergyOutputT3 = meterReadingsContent?.REACTIVE_ENERGY_OUTPUT_T3;
            deviceReadings.ReactiveEnergyOutputT4 = meterReadingsContent?.REACTIVE_ENERGY_OUTPUT_T4;
            deviceReadings.ReactiveEnergyOutputT5 = meterReadingsContent?.REACTIVE_ENERGY_OUTPUT_T5;
            deviceReadings.ReactiveEnergyOutputT6 = meterReadingsContent?.REACTIVE_ENERGY_OUTPUT_T6;

            deviceReadings.ActivePeakPower = meterReadingsContent?.ACTIVE_PEAK_POWER;
            deviceReadings.ActivePeakPowerTimestamp = readingsTimestamp;

            deviceReadings.ActivePeakPowerT1 = meterReadingsContent?.ACTIVE_PEAK_POWER_T1;
            deviceReadings.ActivePeakPowerT1Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerT2 = meterReadingsContent?.ACTIVE_PEAK_POWER_T2;
            deviceReadings.ActivePeakPowerT2Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerT3 = meterReadingsContent?.ACTIVE_PEAK_POWER_T3;
            deviceReadings.ActivePeakPowerT3Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerT4 = meterReadingsContent?.ACTIVE_PEAK_POWER_T4;
            deviceReadings.ActivePeakPowerT4Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerT5 = meterReadingsContent?.ACTIVE_PEAK_POWER_T5;
            deviceReadings.ActivePeakPowerT5Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerT6 = meterReadingsContent?.ACTIVE_PEAK_POWER_T6;
            deviceReadings.ActivePeakPowerT6Timestamp = readingsTimestamp;

            deviceReadings.ActivePeakPowerOutput = meterReadingsContent?.ACTIVE_PEAK_POWER_OUTPUT;
            deviceReadings.ActivePeakPowerOutputTimestamp = readingsTimestamp;

            deviceReadings.ActivePeakPowerOutputT1 = meterReadingsContent?.ACTIVE_PEAK_POWER_OUTPUT_T1;
            deviceReadings.ActivePeakPowerOutputT1Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerOutputT2 = meterReadingsContent?.ACTIVE_PEAK_POWER_OUTPUT_T2;
            deviceReadings.ActivePeakPowerOutputT2Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerOutputT3 = meterReadingsContent?.ACTIVE_PEAK_POWER_OUTPUT_T3;
            deviceReadings.ActivePeakPowerOutputT3Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerOutputT4 = meterReadingsContent?.ACTIVE_PEAK_POWER_OUTPUT_T4;
            deviceReadings.ActivePeakPowerOutputT4Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerOutputT5 = meterReadingsContent?.ACTIVE_PEAK_POWER_OUTPUT_T5;
            deviceReadings.ActivePeakPowerOutputT5Timestamp = readingsTimestamp;
            deviceReadings.ActivePeakPowerOutputT6 = meterReadingsContent?.ACTIVE_PEAK_POWER_OUTPUT_T6;
            deviceReadings.ActivePeakPowerOutputT6Timestamp = readingsTimestamp;

            deviceReadings.ReactiveCapacitiveEnergyT1 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_T1;
            deviceReadings.ReactiveCapacitiveEnergyT2 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_T2;
            deviceReadings.ReactiveCapacitiveEnergyT3 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_T3;
            deviceReadings.ReactiveCapacitiveEnergyT4 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_T4;
            deviceReadings.ReactiveCapacitiveEnergyT5 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_T5;
            deviceReadings.ReactiveCapacitiveEnergyT6 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_T6;
            deviceReadings.ReactiveCapacitiveEnergy = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY;

            deviceReadings.ReactiveCapacitiveEnergyOutputT1 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T1;
            deviceReadings.ReactiveCapacitiveEnergyOutputT2 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T2;
            deviceReadings.ReactiveCapacitiveEnergyOutputT3 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T3;
            deviceReadings.ReactiveCapacitiveEnergyOutputT4 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T4;
            deviceReadings.ReactiveCapacitiveEnergyOutputT5 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T5;
            deviceReadings.ReactiveCapacitiveEnergyOutputT6 = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_OUTPUT_T6;
            deviceReadings.ReactiveCapacitiveEnergyOutput = meterReadingsContent?.REACTIVE_CAPACITIVE_ENERGY_OUTPUT;
        }

        protected virtual void AssignUIProgrammingParametersToContext()
        {
            var programmingDeviceValues = UnitOfWork.ProgrammingDeviceValues;

            if (IsPODSupported
                || (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder() && _incomingData.Origin == WorkForceActivityOrigin.App))
            {
                programmingDeviceValues.SupplyPointCode.SetValue(POD);
            }

            if (IsAlternativeSupplyPointCodeSupported)
            {
                programmingDeviceValues.AlternativeSupplyPointCode = AlternativeSupplyPointCode;
            }

            if (IsKapiKasiSupported)
            {
                programmingDeviceValues.PrimaryElementRatioTransformer = KAPI;
                programmingDeviceValues.SecondaryElementRatioTransformer = KASI;
            }

            if (IsAvailableAndContractualPowersNeeded())
            {
                programmingDeviceValues.AvailablePowerT1 = AvailablePowerkWT1.ConvertKiloWattToUintWatt();
                programmingDeviceValues.AvailablePowerT2 = AvailablePowerkWT2.ConvertKiloWattToUintWatt();
                programmingDeviceValues.AvailablePowerT3 = AvailablePowerkWT3.ConvertKiloWattToUintWatt();
                programmingDeviceValues.AvailablePowerT4 = AvailablePowerkWT4.ConvertKiloWattToUintWatt();
                programmingDeviceValues.AvailablePowerT5 = AvailablePowerkWT5.ConvertKiloWattToUintWatt();
                programmingDeviceValues.AvailablePowerT6 = AvailablePowerkWT6.ConvertKiloWattToUintWatt();

                programmingDeviceValues.EngagedPowerT1 = ContractualPowerkWT1.ConvertKiloWattToUintWatt();
                programmingDeviceValues.EngagedPowerT2 = ContractualPowerkWT2.ConvertKiloWattToUintWatt();
                programmingDeviceValues.EngagedPowerT3 = ContractualPowerkWT3.ConvertKiloWattToUintWatt();
                programmingDeviceValues.EngagedPowerT4 = ContractualPowerkWT4.ConvertKiloWattToUintWatt();
                programmingDeviceValues.EngagedPowerT5 = ContractualPowerkWT5.ConvertKiloWattToUintWatt();
                programmingDeviceValues.EngagedPowerT6 = ContractualPowerkWT6.ConvertKiloWattToUintWatt();
            }

            if (IsPowerReductionFactorSupported)
            {
                programmingDeviceValues.ReductionFactor = PowerReductionFactor;
            }

            if (IsDisconnectableSupplySupported)
            {
                programmingDeviceValues.DisconnectableSupply = DisconnectableSupply.IsEqualTo(TMDisconnectableSupply.Allowed);
            }

            if (IsSupplyTypeSupported)
            {
                programmingDeviceValues.BidirectionalSupply = SupplyType.IsEqualTo(DeviceElectricSupplyKind.Bidirectional);
            }

            if (IsTariffCodeSupported)
            {
                programmingDeviceValues.TariffCode = TariffCode;
            }

            if (IsMainSecondGenerationPropertiesNeeded())
            {
                programmingDeviceValues.SupplyStatus = SupplyStatus is not null ? SupplyStatus.Value : (MdmSupplyStatus?)null;
                programmingDeviceValues.SupplyStartDate = SupplyStartDate;
                programmingDeviceValues.SupplyEndDate = SupplyEndDate;
                programmingDeviceValues.BillingStartDate = BillingStartDate;
                programmingDeviceValues.BillingPeriodicity = BillingPeriodicity;
                programmingDeviceValues.Tsen = Tsen;
                programmingDeviceValues.PegiCode = PegiCode;
                programmingDeviceValues.DeviceDisplayCode = DisplayCode;
                programmingDeviceValues.LoadProfileSamplingFrequency = SampleFrequency;
                programmingDeviceValues.CalendarCode = CalendarCode;

                if (IsNetworkConnectionKindSupported)
                {
                    programmingDeviceValues.NetworkConnectionKind = NetworkConnectionKind is not null ? NetworkConnectionKind.Value : (MdmNetworkConnectionKind?)null;
                }
            }

            if (IsTraderPropertiesNeeded())
            {
                programmingDeviceValues.DeviceDisplayCustomMessages = new List<string>();
                if (!Message1.IsNullOrEmpty())
                    programmingDeviceValues.DeviceDisplayCustomMessages.Add(Message1);
                if (!Message2.IsNullOrEmpty())
                    programmingDeviceValues.DeviceDisplayCustomMessages.Add(Message2);
                if (!Message3.IsNullOrEmpty())
                    programmingDeviceValues.DeviceDisplayCustomMessages.Add(Message3);
                if (!Message4.IsNullOrEmpty())
                    programmingDeviceValues.DeviceDisplayCustomMessages.Add(Message4);
                if (!Message5.IsNullOrEmpty())
                    programmingDeviceValues.DeviceDisplayCustomMessages.Add(Message5);

                programmingDeviceValues.DeviceDisplayTraderDescription = TraderDescription;
                programmingDeviceValues.DeviceDisplayTraderPhoneNumber = TraderPhone;
                programmingDeviceValues.DeviceDisplayCustomerCode = CustomerCode;
                programmingDeviceValues.DeviceDisplaySupplyContractStartDate = SupplyContractStartDate;
            }

            if (IsRemovalReadingsNeeded())
            {
                programmingDeviceValues.RemovalReadingsTimestamp = CurrentReadingTimestamp;
                programmingDeviceValues.RemovalReadingsActiveEnergyT1 = CurrentActiveEnergyInputT1.ConvertKiloWattToWatt();
                programmingDeviceValues.RemovalReadingsActiveEnergyT2 = CurrentActiveEnergyInputT2.ConvertKiloWattToWatt();
                programmingDeviceValues.RemovalReadingsActiveEnergyT3 = CurrentActiveEnergyInputT3.ConvertKiloWattToWatt();
                programmingDeviceValues.RemovalReadingsActiveEnergyT4 = CurrentActiveEnergyInputT4.ConvertKiloWattToWatt();
                programmingDeviceValues.RemovalReadingsActiveEnergyT5 = CurrentActiveEnergyInputT5.ConvertKiloWattToWatt();
                programmingDeviceValues.RemovalReadingsActiveEnergyT6 = CurrentActiveEnergyInputT6.ConvertKiloWattToWatt();
                programmingDeviceValues.LastBillingReadingsTimestamp = PreviousReadingTimestamp;
                programmingDeviceValues.LastBillingReadingsActiveEnergyT1 = PreviousActiveEnergyInputT1.ConvertKiloWattToWatt();
                programmingDeviceValues.LastBillingReadingsActiveEnergyT2 = PreviousActiveEnergyInputT2.ConvertKiloWattToWatt();
                programmingDeviceValues.LastBillingReadingsActiveEnergyT3 = PreviousActiveEnergyInputT3.ConvertKiloWattToWatt();
                programmingDeviceValues.LastBillingReadingsActiveEnergyT4 = PreviousActiveEnergyInputT4.ConvertKiloWattToWatt();
                programmingDeviceValues.LastBillingReadingsActiveEnergyT5 = PreviousActiveEnergyInputT5.ConvertKiloWattToWatt();
                programmingDeviceValues.LastBillingReadingsActiveEnergyT6 = PreviousActiveEnergyInputT6.ConvertKiloWattToWatt();
            }
        }

        protected virtual DateTime ComputeReadingsTimestamp(ISMPRResponse outcome)
        {
            return EnelHelper.ComputeExecutionDateOrDefault(outcome.EXECUTION_DATE);
        }

        private async Task ImportDeviceSecurityKeysFromFileAsync()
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
                        BindDeviceSecurityKeys(keys);

                        string message;

                        if (AreDeviceSecurityKeysValid(keys))
                            message = "Message_AcquireSuccessful".GetClientResource();
                        else
                            message = "Message_AcquiredZeroItems".GetClientResource();

                        TrnToastEvent.ResolveAndPublish(message);
                        UnitOfWork.Logger.WriteInfo(b => b.Add(message));
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL Security Keys Download
        protected async Task DownloadDeviceSecurityKeysAsync()
        {
            try
            {
                DeviceSecurityKeysV1WfmFilters keysFilter = GetSecurityKeyFilters();

                ITammMobileActivityInfoV1 activityInfo = GetTammMobileActivityInfo();

                var result = await UnitOfWork.DownloadDeviceSecurityKeysAsync(MdmServiceKind.Electric, keysFilter, activityInfo, Navigation);

                if (!result.IsSuccess)
                {
                    if (!result.Canceled)
                    {
                        UnitOfWork.Logger.WriteEntry(TMLogTag.DeviceSecurityKeys, TMLogDetail.Download, result);
                        await Navigation.ShowErrorAsync("General_Error".GetClientResource(), result.Exception.Message);
                    }
                }
                else
                {
                    BindDeviceSecurityKeys(result.Outcome);

                    string message;

                    if (AreDeviceSecurityKeysValid(result.Outcome))
                    {
                        UnitOfWork.Logger.WriteEntry(TMLogTag.DeviceSecurityKeys, TMLogDetail.Download, TrnLogEntryResult.Success, null, result.Outcome);
                        message = "Message_AcquireSuccessful".GetClientResource();
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteEntry(TMLogTag.DeviceSecurityKeys, TMLogDetail.Download, TrnLogEntryResult.Fail, null, result.Outcome);
                        message = "Message_AcquiredZeroItems".GetClientResource();
                    }

                    TrnToastEvent.ResolveAndPublish(message);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected virtual DeviceSecurityKeysV1WfmFilters GetSecurityKeyFilters()
        {
            return EnelHelper.GetSecurityKeyFilters(SerialNumber);
        }

        protected virtual ITammMobileActivityInfoV1 GetTammMobileActivityInfo()
        {
            var device = EnelHelper.CreateDeviceFromSerialNumber(SerialNumber, MustGroupDeviceModels(), UnitOfWork.Logger);

            ITammMobileActivityInfoV1 activityInfo = MdmWebApiMappingHelper.BuildTammMobileActivityInfoV1(
                SerialNumber, POD, device?.Model, UnitOfWork.Context.Stage.RequestSource, _incomingData?.WorkOrder?.Id, WorkOrderExternalId,
                _incomingData?.WorkOrder?.Code, GetActivityCode());

            return activityInfo;
        }

        //TMBL Security Keys Download And Import
        protected void EnableDownloadAndImportDeviceSecurityKeys(DeviceModelKind? deviceModel)
        {
#if !DEBUG_TEST_FEATURES
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                if (_incomingData.Origin == WorkForceActivityOrigin.AppToApp)
                {
                    IsDeviceSecurityKeysEnabled = _incomingData.EnableDeviceSecurityKeysDownload;
                }
                else if (_incomingData.Origin == WorkForceActivityOrigin.App)
                {
                    IsDeviceSecurityKeysEnabled = true;
                }
                else
                {
                    IsDeviceSecurityKeysEnabled = false;
                }
            }
            else
            {
                IsDeviceSecurityKeysEnabled = true;
            }
#else
            IsDeviceSecurityKeysEnabled = UnitOfWork.Context.Application.DebugOptions.IsEnableDeviceSecurityKeysDownloadForced;
#endif
        }

        private TrnUIEnumValue<DeviceModelKind> FindBoundModel(DeviceModelKind? modelName)
        {
            var boundModel = Models.FirstOrDefault(x => x.Value == modelName);
            return boundModel;
        }

        private async Task<ActivityWarningDialogResult> OpenWarningFrameAsync()
        {
            using (MaskNavigation())
            {
                try
                {
                    var activityWarningDialogResult = await Navigation.ShowActivityWarningDialogAsync();
                    return activityWarningDialogResult.Outcome;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(ex);
                    return ActivityWarningDialogResult.Cancel;
                }
            }
        }

        private async Task<IWorkForceActivityNoteInfo> OpenActivityNoteAsync(SMPRWorkForceActivityViewModel vm)
        {
            using (MaskChanges())
            {
                try
                {
                    var currentActivityNoteInfo = new WorkForceActivityNoteInfo
                    {
                        NotesForOperator = vm.Activity.NotesForOperator,
                        OperatorNotes = vm.Activity.OperatorNotes,
                        ExternalId = vm.Activity.ExternalId
                    };

                    var activityNoteDialogResult = await Navigation.ShowWorkForceActivityNoteDialogAsync(currentActivityNoteInfo);

                    return activityNoteDialogResult.Outcome;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    return new WorkForceActivityNoteInfo();
                }
            }
        }

        protected abstract string GetActivityCode();

        protected abstract Task<ISMPRResponse> OnProceed(ISMPRLauncherService launcher);
    }
}