using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasValveConfigurationForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        public GasValveConfigurationForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.ValveManagement)
        {
            OpenValveCommand = new TrnTaskDelegateCommand(ExecuteOpenValve, CanExecuteOpenValve);
            CloseValveCommand = new TrnTaskDelegateCommand(ExecuteCloseValve, CanExecuteCloseValve);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "ValveManagementPageTitle".GetClientResource();

                base.OnInitialize(parameters);

                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();
                DeviceSecurityKeysAssociation = new GasDeviceSecurityKeysAssociationViewModel(Navigation, uowFactory, this);

                IsValveNumberOfDaysWithoutCommsThresholdSupported = UIDeviceRules.IsValveNumberOfDaysWithoutCommsThresholdSupported(Device.Model);
                IsValveTamperingAttemptsThresholdSupported = UIDeviceRules.IsValveTamperingAttemptsThresholdSupported(Device.Model);
                IsValveEnablePinSupported = UIDeviceRules.IsValveEnablePasswordSupported(Device.Model);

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
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForValveNumberOfDaysWithoutCommsThreshold(nameof(ValveNumberOfDaysWithoutCommsThreshold),
                                                                              () => ValveMustBeClosedWhenCommAbsenceForAConfigurableTime,
                                                                              () => ValveNumberOfDaysWithoutCommsThreshold.TryParseAsInt(),
                                                                              1,
                                                                              ushort.MaxValue,
                                                                              () => Device);

            Rules.AddValidationRulesForValveTamperingAttemptsThreshold(nameof(ValveTamperingAttemptsThreshold),
                                                                       () => ValveMustBeClosedWhenTamperingAttemptsAboveThreshold,
                                                                       () => ValveTamperingAttemptsThreshold,
                                                                       1,
                                                                       uint.MaxValue,
                                                                       () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenCriticalBatteryLevel(nameof(ValveMustBeClosedWhenCriticalBatteryLevel),
                                                                                 () => ValveMustBeClosedWhenCriticalBatteryLevel,
                                                                                 () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenUnauthorizedBatteryChange(nameof(ValveMustBeClosedWhenUnauthorizedBatteryChange),
                                                                                      () => ValveMustBeClosedWhenUnauthorizedBatteryChange,
                                                                                      () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenTooLongBatteryChange(nameof(ValveMustBeClosedWhenTooLongBatteryChange),
                                                                                 () => ValveMustBeClosedWhenTooLongBatteryChange,
                                                                                 () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenMeasuringSystemFault(nameof(ValveMustBeClosedWhenMeasuringSystemFault),
                                                                                 () => ValveMustBeClosedWhenMeasuringSystemFault,
                                                                                 () => Device);

            Rules.AddValidationRulesForValveCannotBeClosedOnSpecialDays(nameof(ValveCannotBeClosedOnSpecialDays),
                                                                        () => ValveCannotBeClosedOnSpecialDays,
                                                                        () => Device);

            Rules.AddValidationRulesForValvePINNeededForOpening(nameof(ValveEnablePin),
                                                                () => ValveEnablePin,
                                                                () => ValvePINNeededForOpening,
                                                                () => Device);

            Rules.AddValidationRulesForValveMandatoryTestOnLossInOpening(nameof(ValveMandatoryTestOnLossInOpening),
                                                                         () => ValveMandatoryTestOnLossInOpening,
                                                                         () => Device);

            Rules.AddValidationRulesForForMustBeClosedWhenEnabledLeakageTestFailed(nameof(MustBeClosedWhenEnabledLeakageTestFailed),
                                                                                   () => MustBeClosedWhenEnabledLeakageTestFailed,
                                                                                   () => Device);

            Rules.AddValidationRulesForMustBeClosedWhenTamperingEvent(nameof(ValveMustBeClosedWhenTamperingEvent),
                                                                      () => ValveMustBeClosedWhenTamperingEvent,
                                                                      () => Device);

            Rules.AddValidationRulesForMustBeClosedWhenOverflowEvent(nameof(ValveMustBeClosedWhenOverflowEvent),
                                                                     () => ValveMustBeClosedWhenOverflowEvent,
                                                                     () => Device);

            Rules.AddValidationRulesForMustBeClosedWhenBackflowEvent(nameof(ValveMustBeClosedWhenBackflowEvent),
                                                                     () => ValveMustBeClosedWhenBackflowEvent,
                                                                     () => Device);

            Rules.AddValidationRulesForMustBeClosedWhenBatteryLowEvent(nameof(ValveMustBeClosedWhenBatteryLowEvent),
                                                                       () => ValveMustBeClosedWhenBatteryLowEvent,
                                                                       () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute(nameof(ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute),
                                                                                                     () => ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute,
                                                                                                     () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenPressureIsOutOfRange(nameof(ValveMustBeClosedWhenPressureIsOutOfRange),
                                                                                 () => ValveMustBeClosedWhenPressureIsOutOfRange,
                                                                                 () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenGasTemperatureIsOutOfRange(nameof(ValveMustBeClosedWhenGasTemperatureIsOutOfRange),
                                                                                       () => ValveMustBeClosedWhenGasTemperatureIsOutOfRange,
                                                                                       () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenAmbientTemperatureIsOutOfRange(nameof(ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange),
                                                                                           () => ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange,
                                                                                           () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenAirDetectedIntoGasPipe(nameof(ValveMustBeClosedWhenAirDetectedIntoGasPipe),
                                                                                   () => ValveMustBeClosedWhenAirDetectedIntoGasPipe,
                                                                                   () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenEarthquakeIsDetected(nameof(ValveMustBeClosedWhenEarthquakeIsDetected),
                                                                                 () => ValveMustBeClosedWhenEarthquakeIsDetected,
                                                                                 () => Device);

            Rules.AddValidationRulesForValveMustBeClosedWhenPowerRestoredAfterInterruption(nameof(ValveMustBeCloseWhenPowerRestoredAfterInterruption),
                                                                                           () => ValveMustBeCloseWhenPowerRestoredAfterInterruption,
                                                                                           () => Device);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                ValveTamperingAttemptsThreshold = Device.ValveTamperingAttemptsThreshold.Value;
                ValveMustBeClosedWhenCommAbsenceForAConfigurableTime = Device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value;
                ValveNumberOfDaysWithoutCommsThreshold = Device.ValveNumberOfDaysWithoutCommsThreshold.Value?.ToString();
                ValveMustBeClosedWhenTamperingAttemptsAboveThreshold = Device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value;

                ValveMustBeClosedWhenCriticalBatteryLevel = Device.ValveMustBeClosedWhenCriticalBatteryLevel.Value;
                ValveMustBeClosedWhenUnauthorizedBatteryChange = Device.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value;
                ValveMustBeClosedWhenTooLongBatteryChange = Device.ValveMustBeClosedWhenTooLongBatteryChange.Value;
                ValveMustBeClosedWhenMeasuringSystemFault = Device.ValveMustBeClosedWhenMeasuringSystemFault.Value;

                ValveCannotBeClosedOnSpecialDays = Device.ValveCannotBeClosedOnSpecialDays.Value;

                ValvePINNeededForOpening = Device.ValvePINNeededForOpening.Value;

                ValveEnablePin = Device.ValveEnablePin.Value.FormatAsMinimumFourDigitsPin();

                ValveMandatoryTestOnLossInOpening = Device.ValveMandatoryTestOnLossInOpening.Value;

                ValveMustBeClosedWhenTamperingEvent = Device.ValveMustBeClosedWhenTamperingEvent.Value;

                ValveMustBeClosedWhenOverflowEvent = Device.ValveMustBeClosedWhenOverflowEvent.Value;
                ValveMustBeClosedWhenBackflowEvent = Device.ValveMustBeClosedWhenBackflowEvent.Value;
                ValveMustBeClosedWhenBatteryLowEvent = Device.ValveClosedDueToBatteryLevelBelowDefinedValue.Value;

                //SSM Icon 250 LTE only (TODO?)
                ValveMustBeClosedWhenEnableLeakageTestAndFail = Device.ValveMustBeClosedWhenEnableLeakageTestAndFail.Value;
                ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute = Device.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value;
                ValveMustBeCloseWhenPowerRestoredAfterInterruption = Device.ValveMustBeCloseWhenPowerRestoredAfterInterruption.Value;
                ValveMustBeClosedWhenPressureIsOutOfRange = Device.ValveMustBeClosedWhenPressureIsOutOfRange.Value;
                ValveMustBeClosedWhenGasTemperatureIsOutOfRange = Device.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value;
                ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange = Device.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value;
                ValveMustBeClosedWhenAirDetectedIntoGasPipe = Device.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value;
                ValveMustBeClosedWhenEarthquakeIsDetected = Device.ValveMustBeClosedWhenEarthquakeIsDetected.Value;
            }

            OpenValveCommand.RaiseCanExecuteChanged();
            CloseValveCommand.RaiseCanExecuteChanged();

            Validate();
        }

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            ITMDevice contextDevice = UnitOfWork.Context.Stage.Device;

            bool cancel = false;

            bool isKeyCNeeded = false;

            if (UIDeviceRules.IsValveTamperingAttemptsThresholdWriteOnlyWithKeyCSupported(contextDevice.Model))
            {
                isKeyCNeeded = ValveMustBeClosedWhenTamperingAttemptsAboveThreshold && ValveTamperingAttemptsThreshold != contextDevice.ValveTamperingAttemptsThreshold.Value;
            }

            if (isKeyCNeeded && !Activity.Device.Keys.HasKeyC)
            {
                Navigation.ShowErrorAsync(Resources.Comm.Resources.ErrorAssociationKindForCurrentSettingsOperation).ConfigureAwait(false);
                cancel = true;
            }

            e.Cancel = cancel;
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.IsValid)
                ValveMustBeClosedWhenCommAbsenceForAConfigurableTime = activityDB.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value ?? false;

            if (activityDB.ValveNumberOfDaysWithoutCommsThreshold.IsValid)
                ValveNumberOfDaysWithoutCommsThreshold = activityDB.ValveNumberOfDaysWithoutCommsThreshold.Value is not null ? activityDB.ValveNumberOfDaysWithoutCommsThreshold.Value.Value.ToString(CultureInfo.InvariantCulture) : null;

            if (activityDB.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.IsValid)
                ValveMustBeClosedWhenTamperingAttemptsAboveThreshold = activityDB.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenCriticalBatteryLevel.IsValid)
                ValveMustBeClosedWhenCriticalBatteryLevel = activityDB.ValveMustBeClosedWhenCriticalBatteryLevel.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenUnauthorizedBatteryChange.IsValid)
                ValveMustBeClosedWhenUnauthorizedBatteryChange = activityDB.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenTooLongBatteryChange.IsValid)
                ValveMustBeClosedWhenTooLongBatteryChange = activityDB.ValveMustBeClosedWhenTooLongBatteryChange.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenMeasuringSystemFault.IsValid)
                ValveMustBeClosedWhenMeasuringSystemFault = activityDB.ValveMustBeClosedWhenMeasuringSystemFault.Value ?? false;

            if (activityDB.ValveCannotBeClosedOnSpecialDays.IsValid)
                ValveCannotBeClosedOnSpecialDays = activityDB.ValveCannotBeClosedOnSpecialDays.Value ?? false;

            if (activityDB.ValvePINNeededForOpening.IsValid)
                ValvePINNeededForOpening = activityDB.ValvePINNeededForOpening.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenEnableLeakageTestAndFail.IsValid)
                ValveMustBeClosedWhenEnableLeakageTestAndFail = activityDB.ValveMustBeClosedWhenEnableLeakageTestAndFail.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.IsValid)
                ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute = activityDB.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenPressureIsOutOfRange.IsValid)
                ValveMustBeClosedWhenPressureIsOutOfRange = activityDB.ValveMustBeClosedWhenPressureIsOutOfRange.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.IsValid)
                ValveMustBeClosedWhenGasTemperatureIsOutOfRange = activityDB.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.IsValid)
                ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange = activityDB.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenAirDetectedIntoGasPipe.IsValid)
                ValveMustBeClosedWhenAirDetectedIntoGasPipe = activityDB.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value ?? false;

            if (activityDB.ValveMustBeClosedWhenEarthquakeIsDetected.IsValid)
                ValveMustBeClosedWhenEarthquakeIsDetected = activityDB.ValveMustBeClosedWhenEarthquakeIsDetected.Value ?? false;

            if (activityDB.ValveEnablePin.IsValid)
                ValveEnablePin = activityDB.ValveEnablePin.Value.FormatAsMinimumFourDigitsPin();

            if (activityDB.ValveMandatoryTestOnLossInOpening.IsValid)
                ValveMandatoryTestOnLossInOpening = activityDB.ValveMandatoryTestOnLossInOpening.Value ?? false;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value = ValveMustBeClosedWhenCommAbsenceForAConfigurableTime;
            values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value = ValveMustBeClosedWhenTamperingAttemptsAboveThreshold;

            if (IsValveTamperingAttemptsThresholdSupported)
                values.ValveTamperingAttemptsThreshold.Value = ValveTamperingAttemptsThreshold;

            if (IsValveNumberOfDaysWithoutCommsThresholdSupported)
            {
                ushort numberOfDaysWithoutCommsThreshold = !ValveNumberOfDaysWithoutCommsThreshold.IsNullOrWhiteSpace() ? ushort.Parse(ValveNumberOfDaysWithoutCommsThreshold) : (ushort)0;
                values.ValveNumberOfDaysWithoutCommsThreshold.Value = numberOfDaysWithoutCommsThreshold;
            }

            if (IsValveEnablePinSupported)
                values.ValveEnablePin.Value = ValveEnablePin;

            values.ValveMustBeClosedWhenCriticalBatteryLevel.Value = ValveMustBeClosedWhenCriticalBatteryLevel;
            values.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value = ValveMustBeClosedWhenUnauthorizedBatteryChange;
            values.ValveMustBeClosedWhenTooLongBatteryChange.Value = ValveMustBeClosedWhenTooLongBatteryChange;
            values.ValveMustBeClosedWhenMeasuringSystemFault.Value = ValveMustBeClosedWhenMeasuringSystemFault;
            values.ValveCannotBeClosedOnSpecialDays.Value = ValveCannotBeClosedOnSpecialDays;
            values.ValvePINNeededForOpening.Value = ValvePINNeededForOpening;
            values.ValveMandatoryTestOnLossInOpening.Value = ValveMandatoryTestOnLossInOpening;

            values.ValveMustBeClosedWhenTamperingEvent.Value = ValveMustBeClosedWhenTamperingEvent;
            values.ValveMustBeClosedWhenOverflowEvent.Value = ValveMustBeClosedWhenOverflowEvent;
            values.ValveMustBeClosedWhenBackflowEvent.Value = ValveMustBeClosedWhenBackflowEvent;
            values.ValveMustBeClosedWhenBatteryLowEvent.Value = ValveMustBeClosedWhenBatteryLowEvent;

            //SSM Icon 250 LTE only (TODO?)
            values.ValveMustBeClosedWhenEnableLeakageTestAndFail.Value = ValveMustBeClosedWhenEnableLeakageTestAndFail;
            values.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value = ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute;
            values.ValveMustBeCloseWhenPowerRestoredAfterInterruption.Value = ValveMustBeCloseWhenPowerRestoredAfterInterruption;
            values.ValveMustBeClosedWhenPressureIsOutOfRange.Value = ValveMustBeClosedWhenPressureIsOutOfRange;
            values.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value = ValveMustBeClosedWhenGasTemperatureIsOutOfRange;
            values.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value = ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange;
            values.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value = ValveMustBeClosedWhenAirDetectedIntoGasPipe;
            values.ValveMustBeClosedWhenEarthquakeIsDetected.Value = ValveMustBeClosedWhenEarthquakeIsDetected;
        }

        public bool CanExecuteOpenValve()
        {
            return !Stage.Device.ValveState.Value;
        }

        private Task ExecuteOpenValve()
        {
            return ExecuteValveStateManagement(true);
        }

        public bool CanExecuteCloseValve()
        {
            return Stage.Device.ValveState.Value;
        }

        private Task ExecuteCloseValve()
        {
            return ExecuteValveStateManagement(false);
        }

        private async Task ExecuteValveStateManagement(bool outputState)
        {
            try
            {
                if (!outputState)
                {
                    string message = "MessageAskContinueWithClosingValve".GetClientResource();
                    TrnMessageBoxResult result = await Navigation.ShowQuestionAsync(Title, message);
                    if (result == TrnMessageBoxResult.No)
                        return;
                }

                IDeviceActivity activity = Stage.CreateActivityIfNeeded(DeviceActivityCode.ValveStateManagement);
                var performer = new GasValveStateManagementPerformerViewModel(Stage, activity, outputState);

                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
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

        private bool _valveMustBeClosedWhenCommAbsenceForAConfigurableTime;
        public bool ValveMustBeClosedWhenCommAbsenceForAConfigurableTime
        {
            get => _valveMustBeClosedWhenCommAbsenceForAConfigurableTime;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenCommAbsenceForAConfigurableTime, value);
                Validate(nameof(ValveNumberOfDaysWithoutCommsThreshold));
            }
        }

        private string _valveNumberOfDaysWithoutCommsThreshold;
        public string ValveNumberOfDaysWithoutCommsThreshold
        {
            get => _valveNumberOfDaysWithoutCommsThreshold;
            set
            {
                if (CanSetValveNumberOfDaysWithoutCommsThreshold(value))
                {
                    SetProperty(ref _valveNumberOfDaysWithoutCommsThreshold, value);
                }
                else
                    RaisePropertyChanged(nameof(ValveNumberOfDaysWithoutCommsThreshold));

                Validate(nameof(ValveNumberOfDaysWithoutCommsThreshold));
            }
        }

        private bool CanSetValveNumberOfDaysWithoutCommsThreshold(string newValveNumberOfDaysWithoutCommsThreshold)
        {
            bool canSet = true;

            if (!newValveNumberOfDaysWithoutCommsThreshold.IsNullOrWhiteSpace())
            {
                canSet &= newValveNumberOfDaysWithoutCommsThreshold.Length <= 5;

                if (canSet)
                {
                    int parsedValue;
                    canSet &= int.TryParse(newValveNumberOfDaysWithoutCommsThreshold, out parsedValue)
                        && parsedValue >= 1 && parsedValue <= 65535;
                }
            }

            return canSet;
        }

        private bool _isValveNumberOfDaysWithoutCommsThresholdSupported;
        public bool IsValveNumberOfDaysWithoutCommsThresholdSupported
        {
            get => _isValveNumberOfDaysWithoutCommsThresholdSupported;
            set => SetProperty(ref _isValveNumberOfDaysWithoutCommsThresholdSupported, value);
        }

        private bool _valveMustBeClosedWhenTamperingAttemptsAboveThreshold;
        public bool ValveMustBeClosedWhenTamperingAttemptsAboveThreshold
        {
            get => _valveMustBeClosedWhenTamperingAttemptsAboveThreshold;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenTamperingAttemptsAboveThreshold, value);
                Validate(nameof(ValveTamperingAttemptsThreshold));
            }
        }

        private bool _isValveTamperingAttemptsThresholdSupported;
        public bool IsValveTamperingAttemptsThresholdSupported
        {
            get => _isValveTamperingAttemptsThresholdSupported;
            set => SetProperty(ref _isValveTamperingAttemptsThresholdSupported, value);
        }

        private bool _isValveEnablePinSupported;
        public bool IsValveEnablePinSupported
        {
            get => _isValveEnablePinSupported;
            set => SetProperty(ref _isValveEnablePinSupported, value);
        }

        private uint? _valveTamperingAttemptsThreshold;
        public uint? ValveTamperingAttemptsThreshold
        {
            get => _valveTamperingAttemptsThreshold;
            set
            {
                SetProperty(ref _valveTamperingAttemptsThreshold, value);
                Validate(nameof(ValveTamperingAttemptsThreshold));
            }
        }

        private bool _valveMustBeClosedWhenCriticalBatteryLevel;
        public bool ValveMustBeClosedWhenCriticalBatteryLevel
        {
            get => _valveMustBeClosedWhenCriticalBatteryLevel;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenCriticalBatteryLevel, value);
                Validate(nameof(ValveMustBeClosedWhenCriticalBatteryLevel));
            }
        }

        private bool _valveMustBeCloseWhenPowerRestoredAfterInterruption;
        public bool ValveMustBeCloseWhenPowerRestoredAfterInterruption
        {
            get => _valveMustBeCloseWhenPowerRestoredAfterInterruption;
            set
            {
                SetProperty(ref _valveMustBeCloseWhenPowerRestoredAfterInterruption, value);
                Validate(nameof(ValveMustBeCloseWhenPowerRestoredAfterInterruption));
            }
        }

        private bool _valveMustBeClosedWhenUnauthorizedBatteryChange;
        public bool ValveMustBeClosedWhenUnauthorizedBatteryChange
        {
            get => _valveMustBeClosedWhenUnauthorizedBatteryChange;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenUnauthorizedBatteryChange, value);
                Validate(nameof(ValveMustBeClosedWhenUnauthorizedBatteryChange));
            }
        }

        private bool _valveMustBeClosedWhenTooLongBatteryChange;
        public bool ValveMustBeClosedWhenTooLongBatteryChange
        {
            get => _valveMustBeClosedWhenTooLongBatteryChange;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenTooLongBatteryChange, value);
                Validate(nameof(ValveMustBeClosedWhenTooLongBatteryChange));
            }
        }

        private bool _valveMustBeClosedWhenMeasuringSystemFault;
        public bool ValveMustBeClosedWhenMeasuringSystemFault
        {
            get => _valveMustBeClosedWhenMeasuringSystemFault;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenMeasuringSystemFault, value);
                Validate(nameof(ValveMustBeClosedWhenMeasuringSystemFault));
            }
        }

        private bool _mustBeClosedWhenEnabledLeakageTestFailed;
        public bool MustBeClosedWhenEnabledLeakageTestFailed
        {
            get => _mustBeClosedWhenEnabledLeakageTestFailed;
            set
            {
                SetProperty(ref _mustBeClosedWhenEnabledLeakageTestFailed, value);
                Validate(nameof(MustBeClosedWhenEnabledLeakageTestFailed));
            }
        }

        private bool _valveCannotBeClosedOnSpecialDays;
        public bool ValveCannotBeClosedOnSpecialDays
        {
            get => _valveCannotBeClosedOnSpecialDays;
            set
            {
                SetProperty(ref _valveCannotBeClosedOnSpecialDays, value);
                Validate(nameof(ValveCannotBeClosedOnSpecialDays));
            }
        }

        private bool _valvePINNeededForOpening;
        public bool ValvePINNeededForOpening
        {
            get => _valvePINNeededForOpening;
            set
            {
                SetProperty(ref _valvePINNeededForOpening, value);
                Validate(nameof(ValveEnablePin));
            }
        }

        private string _valveEnablePin;
        public string ValveEnablePin
        {
            get => _valveEnablePin;
            set
            {
                if (CanSetValveEnablePin(value))
                {
                    SetProperty(ref _valveEnablePin, value);
                }
                else
                    RaisePropertyChanged(nameof(ValveEnablePin));

                Validate(nameof(ValveEnablePin));
            }
        }

        private bool CanSetValveEnablePin(string newValveEnablePin)
        {
            bool canSet = true;
            if (!newValveEnablePin.IsNullOrWhiteSpace())
            {
                canSet &= newValveEnablePin.Length <= 4;
                canSet &= ushort.TryParse(newValveEnablePin, out ushort parsedValue)
                    && parsedValue >= 0 && parsedValue <= 9999;
            }

            return canSet;
        }

        private bool _valveMandatoryTestOnLossInOpening;
        public bool ValveMandatoryTestOnLossInOpening
        {
            get => _valveMandatoryTestOnLossInOpening;
            set
            {
                SetProperty(ref _valveMandatoryTestOnLossInOpening, value);
                Validate(nameof(ValveMandatoryTestOnLossInOpening));
            }
        }

        private bool _valveMustBeClosedWhenTamperingEvent;
        public bool ValveMustBeClosedWhenTamperingEvent
        {
            get => _valveMustBeClosedWhenTamperingEvent;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenTamperingEvent, value);
                Validate(nameof(ValveMustBeClosedWhenTamperingEvent));
            }
        }

        private bool _valveMustBeClosedWhenOverflowEvent;
        public bool ValveMustBeClosedWhenOverflowEvent
        {
            get => _valveMustBeClosedWhenOverflowEvent;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenOverflowEvent, value);
                Validate(nameof(ValveMustBeClosedWhenOverflowEvent));
            }
        }

        private bool _valveMustBeClosedWhenBackflowEvent;
        public bool ValveMustBeClosedWhenBackflowEvent
        {
            get => _valveMustBeClosedWhenBackflowEvent;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenBackflowEvent, value);
                Validate(nameof(ValveMustBeClosedWhenBackflowEvent));
            }
        }

        private bool _valveMustBeClosedWhenBatteryLowEvent;
        public bool ValveMustBeClosedWhenBatteryLowEvent
        {
            get => _valveMustBeClosedWhenBatteryLowEvent;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenBatteryLowEvent, value);
                Validate(nameof(ValveMustBeClosedWhenBatteryLowEvent));
            }
        }

        private bool _valveMustBeClosedWhenEnableLeakageTestAndFail;
        public bool ValveMustBeClosedWhenEnableLeakageTestAndFail
        {
            get => _valveMustBeClosedWhenEnableLeakageTestAndFail;
            set => SetProperty(ref _valveMustBeClosedWhenEnableLeakageTestAndFail, value);
        }

        private bool _valveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute;
        public bool ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute
        {
            get => _valveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute, value);
                Validate(nameof(ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute));
            }
        }

        private bool _valveMustBeClosedWhenPressureIsOutOfRange;
        public bool ValveMustBeClosedWhenPressureIsOutOfRange
        {
            get => _valveMustBeClosedWhenPressureIsOutOfRange;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenPressureIsOutOfRange, value);
                Validate(nameof(ValveMustBeClosedWhenPressureIsOutOfRange));
            }
        }

        private bool _valveMustBeClosedWhenGasTemperatureIsOutOfRange;
        public bool ValveMustBeClosedWhenGasTemperatureIsOutOfRange
        {
            get => _valveMustBeClosedWhenGasTemperatureIsOutOfRange;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenGasTemperatureIsOutOfRange, value);
                Validate(nameof(ValveMustBeClosedWhenGasTemperatureIsOutOfRange));
            }
        }

        private bool _valveMustBeClosedWhenAmbientTemperatureIsOutOfRange;
        public bool ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange
        {
            get => _valveMustBeClosedWhenAmbientTemperatureIsOutOfRange;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenAmbientTemperatureIsOutOfRange, value);
                Validate(nameof(ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange));
            }
        }

        private bool _valveMustBeClosedWhenAirDetectedIntoGasPipe;
        public bool ValveMustBeClosedWhenAirDetectedIntoGasPipe
        {
            get => _valveMustBeClosedWhenAirDetectedIntoGasPipe;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenAirDetectedIntoGasPipe, value);
                Validate(nameof(ValveMustBeClosedWhenAirDetectedIntoGasPipe));
            }
        }

        private bool _valveMustBeClosedWhenEarthquakeIsDetected;
        public bool ValveMustBeClosedWhenEarthquakeIsDetected
        {
            get => _valveMustBeClosedWhenEarthquakeIsDetected;
            set
            {
                SetProperty(ref _valveMustBeClosedWhenEarthquakeIsDetected, value);
                Validate(nameof(ValveMustBeClosedWhenEarthquakeIsDetected));
            }
        }

        public TrnTaskDelegateCommand OpenValveCommand { get; }

        public TrnTaskDelegateCommand CloseValveCommand { get; }

        public GasDeviceSecurityKeysAssociationViewModel DeviceSecurityKeysAssociation { get; set; }
    }
}
