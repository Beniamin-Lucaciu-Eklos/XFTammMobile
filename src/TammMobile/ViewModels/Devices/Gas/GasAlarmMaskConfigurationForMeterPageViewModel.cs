using System;
using System.ComponentModel;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasAlarmMaskConfigurationForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        public GasAlarmMaskConfigurationForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.AlarmManagement)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "AlarmManagementPageTitle".GetClientResource();

                base.OnInitialize(parameters);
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

            Rules.AddValidationRulesForStartSensorErrorNotificationAlarm(nameof(StartSensorErrorNotificationAlarm),
                                                                         () => StartSensorErrorNotificationAlarm,
                                                                         () => Device);

            Rules.AddValidationRulesForStopSensorErrorNotificationAlarm(nameof(StopSensorErrorNotificationAlarm),
                                                                        () => StopSensorErrorNotificationAlarm,
                                                                        () => Device);

            Rules.AddValidationRulesForStartInverseFlowDetectedAlarm(nameof(StartInverseFlowDetectedAlarm),
                                                                     () => StartInverseFlowDetectedAlarm,
                                                                     () => Device);

            Rules.AddValidationRulesForStopInverseFlowDetectedAlarm(nameof(StopInverseFlowDetectedAlarm),
                                                                    () => StopInverseFlowDetectedAlarm,
                                                                    () => Device);

            Rules.AddValidationRulesForStartFlowrateOverflowDetectedAlarm(nameof(StartFlowrateOverflowDetectedAlarm),
                                                                          () => StartFlowrateOverflowDetectedAlarm,
                                                                          () => Device);

            Rules.AddValidationRulesForStopFlowrateOverflowDetectedAlarm(nameof(StopFlowrateOverflowDetectedAlarm),
                                                                         () => StopFlowrateOverflowDetectedAlarm,
                                                                         () => Device);

            Rules.AddValidationRulesForStartFlowrateOverloadDetectedAlarm(nameof(StartFlowrateOverloadDetectedAlarm),
                                                                          () => StartFlowrateOverloadDetectedAlarm,
                                                                          () => Device);

            Rules.AddValidationRulesForStopFlowrateOverloadDetectedAlarm(nameof(StopFlowrateOverloadDetectedAlarm),
                                                                         () => StopFlowrateOverloadDetectedAlarm,
                                                                         () => Device);

            Rules.AddValidationRulesForStartTamperingEventDetectedAlarm(nameof(StartTamperingEventDetectedAlarm),
                                                                        () => StartTamperingEventDetectedAlarm,
                                                                        () => Device);

            Rules.AddValidationRulesForStopTamperingEventDetectedAlarm(nameof(StopTamperingEventDetectedAlarm),
                                                                       () => StopTamperingEventDetectedAlarm,
                                                                       () => Device);

            Rules.AddValidationRulesForStartLowBatteryNotificationAlarm(nameof(StartLowBatteryNotificationAlarm),
                                                                        () => StartLowBatteryNotificationAlarm,
                                                                        () => Device);

            Rules.AddValidationRulesForStopLowBatteryNotificationAlarm(nameof(StopLowBatteryNotificationAlarm),
                                                                       () => StopLowBatteryNotificationAlarm,
                                                                       () => Device);

            Rules.AddValidationRulesForStartCriticalBatteryLevelNotificationAlarm(nameof(StartCriticalBatteryLevelNotificationAlarm),
                                                                                  () => StartCriticalBatteryLevelNotificationAlarm,
                                                                                  () => Device);

            Rules.AddValidationRulesForStopCriticalBatteryLevelNotificationAlarm(nameof(StopCriticalBatteryLevelNotificationAlarm),
                                                                                 () => StopCriticalBatteryLevelNotificationAlarm,
                                                                                 () => Device);

            Rules.AddValidationRulesForStartOutOfRangeTemperatureNotificationAlarm(nameof(StartOutOfRangeTemperatureNotificationAlarm),
                                                                                   () => StartOutOfRangeTemperatureNotificationAlarm,
                                                                                   () => Device);

            Rules.AddValidationRulesForStopOutOfRangeTemperatureNotificationAlarm(nameof(StopOutOfRangeTemperatureNotificationAlarm),
                                                                                  () => StopOutOfRangeTemperatureNotificationAlarm,
                                                                                  () => Device);

            Rules.AddValidationRulesForStartTemperatureReadNotificationAlarm(nameof(StartTemperatureReadNotificationAlarm),
                                                                            () => StartTemperatureReadNotificationAlarm,
                                                                            () => Device);

            Rules.AddValidationRulesForStopTemperatureReadNotificationAlarm(nameof(StopTemperatureReadNotificationAlarm),
                                                                            () => StopTemperatureReadNotificationAlarm,
                                                                            () => Device);

            Rules.AddValidationRulesForStartAirDetectionNotificationAlarm(nameof(StartAirDetectionNotificationAlarm),
                                                                          () => StartAirDetectionNotificationAlarm,
                                                                          () => Device);

            Rules.AddValidationRulesForStopAirDetectionNotificationAlarm(nameof(StopAirDetectionNotificationAlarm),
                                                                         () => StopAirDetectionNotificationAlarm,
                                                                         () => Device);

            Rules.AddValidationRulesForFirmwareIntegrityErrorNotificationAlarm(nameof(FirmwareIntegrityErrorNotificationAlarm),
                                                                               () => FirmwareIntegrityErrorNotificationAlarm,
                                                                               () => Device);

            Rules.AddValidationRulesForStartOutOfRangePressureNotificationAlarm(nameof(StartOutOfRangePressureNotificationAlarm),
                                                                                () => StartOutOfRangePressureNotificationAlarm,
                                                                                () => Device);

            Rules.AddValidationRulesForStopOutOfRangePressureNotificationAlarm(nameof(StopOutOfRangePressureNotificationAlarm),
                                                                               () => StopOutOfRangePressureNotificationAlarm,
                                                                               () => Device);

            Rules.AddValidationRulesForEarthquakeNotificationAlarm(nameof(EarthquakeNotificationAlarm),
                                                                   () => EarthquakeNotificationAlarm,
                                                                   () => Device);

            Rules.AddValidationRulesForValveClosedAlarmNotificationAlarm(nameof(ValveClosedAlarmNotificationAlarm),
                                                                         () => ValveClosedAlarmNotificationAlarm,
                                                                         () => Device);

            Rules.AddValidationRulesForStartOutOfRangeIntermediatePressureNotificationAlarm(nameof(StartOutOfRangeIntermediatePressureNotificationAlarm),
                                                                                            () => StartOutOfRangeIntermediatePressureNotificationAlarm,
                                                                                            () => Device);

            Rules.AddValidationRulesForStopOutOfRangeIntermediatePressureNotificationAlarm(nameof(StopOutOfRangeIntermediatePressureNotificationAlarm),
                                                                                           () => StopOutOfRangeIntermediatePressureNotificationAlarm,
                                                                                           () => Device);

            Rules.AddValidationRulesForFirmwareResetNotificationAlarm(nameof(FirmwareResetNotificationAlarm),
                                                                      () => FirmwareResetNotificationAlarm,
                                                                      () => Device);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                StartSensorErrorNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartSensorErrorNotification);
                StopSensorErrorNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopSensorErrorNotification);
                StartInverseFlowDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartInverseFlowDetected);
                StopInverseFlowDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopInverseFlowDetected);
                StartFlowrateOverflowDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartFlowrateOverflowDetected);
                StopFlowrateOverflowDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopFlowrateOverflowDetected);
                StartFlowrateOverloadDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartFlowrateOverloadDetected);
                StopFlowrateOverloadDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopFlowrateOverloadDetected);
                StartTamperingEventDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartTamperingEventDetected);
                StopTamperingEventDetectedAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopTamperingEventDetected);
                StartLowBatteryNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartLowBatteryNotification);
                StopLowBatteryNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopLowBatteryNotification);
                StartCriticalBatteryLevelNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartCriticalBatteryLevelNotification);
                StopCriticalBatteryLevelNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopCriticalBatteryLevelNotification);
                StartOutOfRangeTemperatureNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartOutOfRangeTemperatureNotification);
                StopOutOfRangeTemperatureNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopOutOfRangeTemperatureNotification);
                StartTemperatureReadNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartTemperatureReadNotification);
                StopTemperatureReadNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopTemperatureReadNotification);
                StartAirDetectionNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartAirDetectionNotification);
                StopAirDetectionNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopAirDetectionNotification);
                FirmwareIntegrityErrorNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.FirmwareIntegrityErrorNotification);
                StartOutOfRangePressureNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartOutOfRangePressureNotification);
                StopOutOfRangePressureNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopOutOfRangePressureNotification);
                EarthquakeNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.EarthquakeNotification);
                ValveClosedAlarmNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.ValveClosedAlarmNotification);
                StartOutOfRangeIntermediatePressureNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StartOutOfRangeIntermediatePressureNotification);
                StopOutOfRangeIntermediatePressureNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.StopOutOfRangeIntermediatePressureNotification);
                FirmwareResetNotificationAlarm = Device.AlarmMask.Value.GetFlag(AlarmMaskKind.FirmwareResetNotification);
            }

            Validate();
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();
            Organizer organizer = Stage.Organizer;
            IOrganizerRows activityDB = Activity.DB;
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.StartSensorErrorNotificationAlarm.IsValid)
                StartSensorErrorNotificationAlarm = activityDB.StartSensorErrorNotificationAlarm.Value ?? false;

            if (activityDB.StopSensorErrorNotificationAlarm.IsValid)
                StopSensorErrorNotificationAlarm = activityDB.StopSensorErrorNotificationAlarm.Value ?? false;

            if (activityDB.StartInverseFlowDetectedAlarm.IsValid)
                StartInverseFlowDetectedAlarm = activityDB.StartInverseFlowDetectedAlarm.Value ?? false;

            if (activityDB.StopInverseFlowDetectedAlarm.IsValid)
                StopInverseFlowDetectedAlarm = activityDB.StopInverseFlowDetectedAlarm.Value ?? false;

            if (activityDB.StartFlowrateOverflowDetectedAlarm.IsValid)
                StartFlowrateOverflowDetectedAlarm = activityDB.StartFlowrateOverflowDetectedAlarm.Value ?? false;

            if (activityDB.StopFlowrateOverflowDetectedAlarm.IsValid)
                StopFlowrateOverflowDetectedAlarm = activityDB.StopFlowrateOverflowDetectedAlarm.Value ?? false;

            if (activityDB.StartFlowrateOverloadDetectedAlarm.IsValid)
                StartFlowrateOverloadDetectedAlarm = activityDB.StartFlowrateOverloadDetectedAlarm.Value ?? false;

            if (activityDB.StopFlowrateOverloadDetectedAlarm.IsValid)
                StopFlowrateOverloadDetectedAlarm = activityDB.StopFlowrateOverloadDetectedAlarm.Value ?? false;

            if (activityDB.StartTamperingEventDetectedAlarm.IsValid)
                StartTamperingEventDetectedAlarm = activityDB.StartTamperingEventDetectedAlarm.Value ?? false;

            if (activityDB.StopTamperingEventDetectedAlarm.IsValid)
                StopTamperingEventDetectedAlarm = activityDB.StopTamperingEventDetectedAlarm.Value ?? false;

            if (activityDB.StartLowBatteryNotificationAlarm.IsValid)
                StartLowBatteryNotificationAlarm = activityDB.StartLowBatteryNotificationAlarm.Value ?? false;

            if (activityDB.StopLowBatteryNotificationAlarm.IsValid)
                StopLowBatteryNotificationAlarm = activityDB.StopLowBatteryNotificationAlarm.Value ?? false;

            if (activityDB.StartCriticalBatteryLevelNotificationAlarm.IsValid)
                StartCriticalBatteryLevelNotificationAlarm = activityDB.StartCriticalBatteryLevelNotificationAlarm.Value ?? false;

            if (activityDB.StopCriticalBatteryLevelNotificationAlarm.IsValid)
                StopCriticalBatteryLevelNotificationAlarm = activityDB.StopCriticalBatteryLevelNotificationAlarm.Value ?? false;

            if (activityDB.StartOutOfRangeTemperatureNotificationAlarm.IsValid)
                StartOutOfRangeTemperatureNotificationAlarm = activityDB.StartOutOfRangeTemperatureNotificationAlarm.Value ?? false;

            if (activityDB.StopOutOfRangeTemperatureNotificationAlarm.IsValid)
                StopOutOfRangeTemperatureNotificationAlarm = activityDB.StopOutOfRangeTemperatureNotificationAlarm.Value ?? false;

            if (activityDB.StartTemperatureReadNotificationAlarm.IsValid)
                StartTemperatureReadNotificationAlarm = activityDB.StartTemperatureReadNotificationAlarm.Value ?? false;

            if (activityDB.StopTemperatureReadNotificationAlarm.IsValid)
                StopTemperatureReadNotificationAlarm = activityDB.StopTemperatureReadNotificationAlarm.Value ?? false;

            if (activityDB.StartAirDetectionNotificationAlarm.IsValid)
                StartAirDetectionNotificationAlarm = activityDB.StartAirDetectionNotificationAlarm.Value ?? false;

            if (activityDB.StopAirDetectionNotificationAlarm.IsValid)
                StopAirDetectionNotificationAlarm = activityDB.StopAirDetectionNotificationAlarm.Value ?? false;

            if (activityDB.FirmwareIntegrityErrorNotificationAlarm.IsValid)
                FirmwareIntegrityErrorNotificationAlarm = activityDB.FirmwareIntegrityErrorNotificationAlarm.Value ?? false;

            if (activityDB.StartOutOfRangePressureNotificationAlarm.IsValid)
                StartOutOfRangePressureNotificationAlarm = activityDB.StartOutOfRangePressureNotificationAlarm.Value ?? false;

            if (activityDB.StopOutOfRangePressureNotificationAlarm.IsValid)
                StopOutOfRangePressureNotificationAlarm = activityDB.StopOutOfRangePressureNotificationAlarm.Value ?? false;

            if (activityDB.EarthquakeNotificationAlarm.IsValid)
                EarthquakeNotificationAlarm = activityDB.EarthquakeNotificationAlarm.Value ?? false;

            if (activityDB.ValveClosedAlarmNotificationAlarm.IsValid)
                ValveClosedAlarmNotificationAlarm = activityDB.ValveClosedAlarmNotificationAlarm.Value ?? false;

            if (activityDB.StartOutOfRangeIntermediatePressureNotificationAlarm.IsValid)
                StartOutOfRangeIntermediatePressureNotificationAlarm = activityDB.StartOutOfRangeIntermediatePressureNotificationAlarm.Value ?? false;

            if (activityDB.StopOutOfRangeIntermediatePressureNotificationAlarm.IsValid)
                StopOutOfRangeIntermediatePressureNotificationAlarm = activityDB.StopOutOfRangeIntermediatePressureNotificationAlarm.Value ?? false;

            if (activityDB.FirmwareResetNotificationAlarm.IsValid)
                FirmwareResetNotificationAlarm = activityDB.FirmwareResetNotificationAlarm.Value ?? false;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartSensorErrorNotification, StartSensorErrorNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopSensorErrorNotification, StopSensorErrorNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartInverseFlowDetected, StartInverseFlowDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopInverseFlowDetected, StopInverseFlowDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartFlowrateOverflowDetected, StartFlowrateOverflowDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopFlowrateOverflowDetected, StopFlowrateOverflowDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartFlowrateOverloadDetected, StartFlowrateOverloadDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopFlowrateOverloadDetected, StopFlowrateOverloadDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartTamperingEventDetected, StartTamperingEventDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopTamperingEventDetected, StopTamperingEventDetectedAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartLowBatteryNotification, StartLowBatteryNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopLowBatteryNotification, StopLowBatteryNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartCriticalBatteryLevelNotification, StartCriticalBatteryLevelNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopCriticalBatteryLevelNotification, StopCriticalBatteryLevelNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartOutOfRangeTemperatureNotification, StartOutOfRangeTemperatureNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopOutOfRangeTemperatureNotification, StopOutOfRangeTemperatureNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartTemperatureReadNotification, StartTemperatureReadNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopTemperatureReadNotification, StopTemperatureReadNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartAirDetectionNotification, StartAirDetectionNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopAirDetectionNotification, StopAirDetectionNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.FirmwareIntegrityErrorNotification, FirmwareIntegrityErrorNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartOutOfRangePressureNotification, StartOutOfRangePressureNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopOutOfRangePressureNotification, StopOutOfRangePressureNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.EarthquakeNotification, EarthquakeNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.ValveClosedAlarmNotification, ValveClosedAlarmNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StartOutOfRangeIntermediatePressureNotification, StartOutOfRangeIntermediatePressureNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.StopOutOfRangeIntermediatePressureNotification, StopOutOfRangeIntermediatePressureNotificationAlarm);
            values.AlarmMask.Value.SetFlag(AlarmMaskKind.FirmwareResetNotification, FirmwareResetNotificationAlarm);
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

        private bool _startSensorErrorNotificationAlarm;
        public bool StartSensorErrorNotificationAlarm
        {
            get => _startSensorErrorNotificationAlarm;
            set => SetProperty(ref _startSensorErrorNotificationAlarm, value);
        }

        private bool _stopSensorErrorNotificationAlarm;
        public bool StopSensorErrorNotificationAlarm
        {
            get => _stopSensorErrorNotificationAlarm;
            set => SetProperty(ref _stopSensorErrorNotificationAlarm, value);
        }

        private bool _startInverseFlowDetectedAlarm;
        public bool StartInverseFlowDetectedAlarm
        {
            get => _startInverseFlowDetectedAlarm;
            set => SetProperty(ref _startInverseFlowDetectedAlarm, value);
        }

        private bool _stopInverseFlowDetectedAlarm;
        public bool StopInverseFlowDetectedAlarm
        {
            get => _stopInverseFlowDetectedAlarm;
            set => SetProperty(ref _stopInverseFlowDetectedAlarm, value);
        }

        private bool _startFlowrateOverflowDetectedAlarm;
        public bool StartFlowrateOverflowDetectedAlarm
        {
            get => _startFlowrateOverflowDetectedAlarm;
            set => SetProperty(ref _startFlowrateOverflowDetectedAlarm, value);
        }

        private bool _stopFlowrateOverflowDetectedAlarm;
        public bool StopFlowrateOverflowDetectedAlarm
        {
            get => _stopFlowrateOverflowDetectedAlarm;
            set => SetProperty(ref _stopFlowrateOverflowDetectedAlarm, value);
        }

        private bool _startFlowrateOverloadDetectedAlarm;
        public bool StartFlowrateOverloadDetectedAlarm
        {
            get => _startFlowrateOverloadDetectedAlarm;
            set => SetProperty(ref _startFlowrateOverloadDetectedAlarm, value);
        }

        private bool _stopFlowrateOverloadDetectedAlarm;
        public bool StopFlowrateOverloadDetectedAlarm
        {
            get => _stopFlowrateOverloadDetectedAlarm;
            set => SetProperty(ref _stopFlowrateOverloadDetectedAlarm, value);
        }

        private bool _startTamperingEventDetectedAlarm;
        public bool StartTamperingEventDetectedAlarm
        {
            get => _startTamperingEventDetectedAlarm;
            set => SetProperty(ref _startTamperingEventDetectedAlarm, value);
        }

        private bool _stopTamperingEventDetectedAlarm;
        public bool StopTamperingEventDetectedAlarm
        {
            get => _stopTamperingEventDetectedAlarm;
            set => SetProperty(ref _stopTamperingEventDetectedAlarm, value);
        }

        private bool _startLowBatteryNotificationAlarm;
        public bool StartLowBatteryNotificationAlarm
        {
            get => _startLowBatteryNotificationAlarm;
            set => SetProperty(ref _startLowBatteryNotificationAlarm, value);
        }

        private bool _stopLowBatteryNotificationAlarm;
        public bool StopLowBatteryNotificationAlarm
        {
            get => _stopLowBatteryNotificationAlarm;
            set => SetProperty(ref _stopLowBatteryNotificationAlarm, value);
        }

        private bool _startCriticalBatteryLevelNotificationAlarm;
        public bool StartCriticalBatteryLevelNotificationAlarm
        {
            get => _startCriticalBatteryLevelNotificationAlarm;
            set => SetProperty(ref _startCriticalBatteryLevelNotificationAlarm, value);
        }

        private bool _stopCriticalBatteryLevelNotificationAlarm;
        public bool StopCriticalBatteryLevelNotificationAlarm
        {
            get => _stopCriticalBatteryLevelNotificationAlarm;
            set => SetProperty(ref _stopCriticalBatteryLevelNotificationAlarm, value);
        }

        private bool _startOutOfRangeTemperatureNotificationAlarm;
        public bool StartOutOfRangeTemperatureNotificationAlarm
        {
            get => _startOutOfRangeTemperatureNotificationAlarm;
            set => SetProperty(ref _startOutOfRangeTemperatureNotificationAlarm, value);
        }

        private bool _stopOutOfRangeTemperatureNotificationAlarm;
        public bool StopOutOfRangeTemperatureNotificationAlarm
        {
            get => _stopOutOfRangeTemperatureNotificationAlarm;
            set => SetProperty(ref _stopOutOfRangeTemperatureNotificationAlarm, value);
        }

        private bool _startTemperatureReadNotificationAlarm;
        public bool StartTemperatureReadNotificationAlarm
        {
            get => _startTemperatureReadNotificationAlarm;
            set => SetProperty(ref _startTemperatureReadNotificationAlarm, value);
        }

        private bool _stopTemperatureReadNotificationAlarm;
        public bool StopTemperatureReadNotificationAlarm
        {
            get => _stopTemperatureReadNotificationAlarm;
            set => SetProperty(ref _stopTemperatureReadNotificationAlarm, value);
        }

        private bool _startAirDetectionNotificationAlarm;
        public bool StartAirDetectionNotificationAlarm
        {
            get => _startAirDetectionNotificationAlarm;
            set => SetProperty(ref _startAirDetectionNotificationAlarm, value);
        }

        private bool _stopAirDetectionNotificationAlarm;
        public bool StopAirDetectionNotificationAlarm
        {
            get => _stopAirDetectionNotificationAlarm;
            set => SetProperty(ref _stopAirDetectionNotificationAlarm, value);
        }

        private bool _firmwareIntegrityErrorNotificationAlarm;
        public bool FirmwareIntegrityErrorNotificationAlarm
        {
            get => _firmwareIntegrityErrorNotificationAlarm;
            set => SetProperty(ref _firmwareIntegrityErrorNotificationAlarm, value);
        }

        private bool _startOutOfRangePressureNotificationAlarm;
        public bool StartOutOfRangePressureNotificationAlarm
        {
            get => _startOutOfRangePressureNotificationAlarm;
            set => SetProperty(ref _startOutOfRangePressureNotificationAlarm, value);
        }

        private bool _stopOutOfRangePressureNotificationAlarm;
        public bool StopOutOfRangePressureNotificationAlarm
        {
            get => _stopOutOfRangePressureNotificationAlarm;
            set => SetProperty(ref _stopOutOfRangePressureNotificationAlarm, value);
        }

        private bool _earthquakeNotificationAlarm;
        public bool EarthquakeNotificationAlarm
        {
            get => _earthquakeNotificationAlarm;
            set => SetProperty(ref _earthquakeNotificationAlarm, value);
        }

        private bool _valveClosedAlarmNotificationAlarm;
        public bool ValveClosedAlarmNotificationAlarm
        {
            get => _valveClosedAlarmNotificationAlarm;
            set => SetProperty(ref _valveClosedAlarmNotificationAlarm, value);
        }

        private bool _startOutOfRangeIntermediatePressureNotificationAlarm;
        public bool StartOutOfRangeIntermediatePressureNotificationAlarm
        {
            get => _startOutOfRangeIntermediatePressureNotificationAlarm;
            set => SetProperty(ref _startOutOfRangeIntermediatePressureNotificationAlarm, value);
        }

        private bool _stopOutOfRangeIntermediatePressureNotificationAlarm;
        public bool StopOutOfRangeIntermediatePressureNotificationAlarm
        {
            get => _stopOutOfRangeIntermediatePressureNotificationAlarm;
            set => SetProperty(ref _stopOutOfRangeIntermediatePressureNotificationAlarm, value);
        }

        private bool _firmwareResetNotificationAlarm;
        public bool FirmwareResetNotificationAlarm
        {
            get => _firmwareResetNotificationAlarm;
            set => SetProperty(ref _firmwareResetNotificationAlarm, value);
        }
    }
}
