using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasAlarmsSettingsCard : TrnCard
    {
        public GasAlarmsSettingsCard()
            : this(null)
        {
        }

        public GasAlarmsSettingsCard(ITMContext context)
        {
            InitializeComponent();

            CreateControlsUnits(context.Stage.Device.Model);
        }

        private void CreateControlsUnits(IDeviceModel model)
        {
            //StartSensorErrorNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartSensorErrorNotificationAlarm", null, "StartSensorErrorNotificationAlarm");

            //StopSensorErrorNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopSensorErrorNotificationAlarm", null, "StopSensorErrorNotificationAlarm");

            //StartInverseFlowDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartInverseFlowDetectedAlarm", null, "StartInverseFlowDetectedAlarm");

            //StopInverseFlowDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopInverseFlowDetectedAlarm", null, "StopInverseFlowDetectedAlarm");

            //StartFlowrateOverflowDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartFlowrateOverflowDetectedAlarm", null, "StartFlowrateOverflowDetectedAlarm");

            //StopFlowrateOverflowDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopFlowrateOverflowDetectedAlarm", null, "StopFlowrateOverflowDetectedAlarm");

            //StartFlowrateOverloadDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartFlowrateOverloadDetectedAlarm", null, "StartFlowrateOverloadDetectedAlarm");

            //StopFlowrateOverloadDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopFlowrateOverloadDetectedAlarm", null, "StopFlowrateOverloadDetectedAlarm");

            //StartTamperingEventDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartTamperingEventDetectedAlarm", null, "StartTamperingEventDetectedAlarm");

            //StopTamperingEventDetectedAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopTamperingEventDetectedAlarm", null, "StopTamperingEventDetectedAlarm");

            //StartLowBatteryNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartLowBatteryNotificationAlarm", null, "StartLowBatteryNotificationAlarm");

            //StopLowBatteryNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopLowBatteryNotificationAlarm", null, "StopLowBatteryNotificationAlarm");

            //StartCriticalBatteryLevelNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartCriticalBatteryLevelNotificationAlarm", null, "StartCriticalBatteryLevelNotificationAlarm");

            //StopCriticalBatteryLevelNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopCriticalBatteryLevelNotificationAlarm", null, "StopCriticalBatteryLevelNotificationAlarm");

            //StartOutOfRangeTemperatureNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartOutOfRangeTemperatureNotificationAlarm", null, "StartOutOfRangeTemperatureNotificationAlarm");

            //StopOutOfRangeTemperatureNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopOutOfRangeTemperatureNotificationAlarm", null, "StopOutOfRangeTemperatureNotificationAlarm");

            //StartTemperatureReadNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartTemperatureReadNotificationAlarm", null, "StartTemperatureReadNotificationAlarm");

            //StopTemperatureReadNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopTemperatureReadNotificationAlarm", null, "StopTemperatureReadNotificationAlarm");

            //StartAirDetectionNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartAirDetectionNotificationAlarm", null, "StartAirDetectionNotificationAlarm");

            //StopAirDetectionNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopAirDetectionNotificationAlarm", null, "StopAirDetectionNotificationAlarm");

            //FirmwareIntegrityErrorNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_FirmwareIntegrityErrorNotificationAlarm", null, "FirmwareIntegrityErrorNotificationAlarm");

            //StartOutOfRangePressureNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartOutOfRangePressureNotificationAlarm", null, "StartOutOfRangePressureNotificationAlarm");

            //StopOutOfRangePressureNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopOutOfRangePressureNotificationAlarm", null, "StopOutOfRangePressureNotificationAlarm");

            //EarthquakeNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_EarthquakeNotificationAlarm", null, "EarthquakeNotificationAlarm");

            //ValveClosedAlarmNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_ValveClosedAlarmNotificationAlarm", null, "ValveClosedAlarmNotificationAlarm");

            //StartOutOfRangeIntermediatePressureNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StartOutOfRangeIntermediatePressureNotificationAlarm", null, "StartOutOfRangeIntermediatePressureNotificationAlarm");

            //StopOutOfRangeIntermediatePressureNotificationAlarm
            FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_StopOutOfRangeIntermediatePressureNotificationAlarm", null, "StopOutOfRangeIntermediatePressureNotificationAlarm");

            //FirmwareResetNotificationAlarm
            if (UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteGen3Supported(model))
            {
                FillContentWithSwitch("DLMSAlarmMaskConfigurationFiorentiniSSMIcon250LTEFlags_FirmwareResetNotificationAlarm", null, "FirmwareResetNotificationAlarm");
            }
        }

        private void FillContentWithSwitch(string headerResourceKey,
            string headerBindPath,
            string IsToggledBindPath)
        {
            var trnValidateSwitch = new TrnValidatedSwitch { ValidationPath = IsToggledBindPath };
            if (!headerBindPath.IsNullOrWhiteSpace())
                trnValidateSwitch.SetBinding(TrnValidatedSwitch.HeaderProperty, headerBindPath);
            else
                trnValidateSwitch.Header = headerResourceKey?.GetClientResource();

            trnValidateSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, IsToggledBindPath);

            content.Children.Add(trnValidateSwitch);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(model) ||
                   UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteGen3Supported(model);
        }
    }
}