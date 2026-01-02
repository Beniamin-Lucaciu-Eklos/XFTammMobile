using System.Security.Policy;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasValveSettingsCard : TrnCard
    {
        public GasValveSettingsCard()
            : this(null)
        {
        }

        public GasValveSettingsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
            {
                if (UIDeviceRules.IsValveConfigurationPGVSupported(context.Stage.Device.Model))
                    CreateControlsUnits(context.Stage.Device.Model);

                else if (UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(context.Stage.Device.Model))
                    CreateControlsUnitsSsmIcon250Lte(context.Stage.Device.Model);

                else if (UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(context.Stage.Device.Model))
                    CreateControlsUnitsAdditionalItron();

                else if (UIDeviceRules.IsValveConfigurationPGVCtrF4Supported(context.Stage.Device.Model))
                    CreateControlsUnitsCtrF4();
            }
        }

        private void CreateControlsUnits(IDeviceModel model)
        {
            //ValveMustBeClosedWhenCommAbsenceForAConfigurableTime
            if (UIDeviceRules.IsValveNumberOfDaysWithoutCommsThresholdSupported(model))
            {
                content.FillWithSwitchAndEntry("ValveMustBeClosedWhenCommAbsenceForAConfigurableTime".GetClientResource(),
                "ValveMustBeClosedWhenCommAbsenceForAConfigurableTime",
                "ValveNumberOfDaysWithoutCommsThreshold",
                null,
                "IsValveNumberOfDaysWithoutCommsThresholdSupported",
                5);
            }
            else
            {
                FillContentWithSwitch("ValveMustBeClosedWhenCommAbsenceForAConfigurableTime", null, "ValveMustBeClosedWhenCommAbsenceForAConfigurableTime");
            }

            //MustBeClosedWhenTamperingAttemptsAboveThreshold
            if (UIDeviceRules.IsValveTamperingAttemptsThresholdSupported(model))
            {
                content.FillWithSwitchAndEntry("ValveMustBeClosedWhenTamperingAttemptsAboveThreshold".GetClientResource(),
               "ValveMustBeClosedWhenTamperingAttemptsAboveThreshold",
               "ValveTamperingAttemptsThreshold",
               null,
               "IsValveTamperingAttemptsThresholdSupported",
               int.MaxValue, false, TrnValidatedEntry.TextAsUIntProperty);
            }
            else
            {
                FillContentWithSwitch("ValveMustBeClosedWhenTamperingAttemptsAboveThreshold", null, "ValveMustBeClosedWhenTamperingAttemptsAboveThreshold");
            }

            //ValvePINNeededForOpening
            if (UIDeviceRules.IsValveEnablePasswordSupported(model))
            {
                content.FillWithSwitchAndEntry("ValvePINNeededForOpening".GetClientResource(), "ValvePINNeededForOpening", "ValveEnablePin", null, null, 4);
            }
            else
            {
                FillContentWithSwitch("ValvePINNeededForOpening", null, "ValvePINNeededForOpening");
            }

            //ValveMustBeClosedWhenCriticalBatteryLevel
            FillContentWithSwitch("ValveMustBeClosedWhenCriticalBatteryLevel", null, "ValveMustBeClosedWhenCriticalBatteryLevel");

            //ValveMustBeClosedWhenUnauthorizedBatteryChange
            FillContentWithSwitch("ValveMustBeClosedWhenUnauthorizedBatteryChange", null, "ValveMustBeClosedWhenUnauthorizedBatteryChange");

            //ValveMustBeClosedWhenTooLongBatteryChange
            FillContentWithSwitch("ValveMustBeClosedWhenTooLongBatteryChange", null, "ValveMustBeClosedWhenTooLongBatteryChange");

            //ValveMustBeClosedWhenMeasuringSystemFault
            FillContentWithSwitch("ValveMustBeClosedWhenMeasuringSystemFault", null, "ValveMustBeClosedWhenMeasuringSystemFault");

            //ValveCannotBeClosedOnSpecialDays
            FillContentWithSwitch("ValveCannotBeClosedOnSpecialDays", null, "ValveCannotBeClosedOnSpecialDays");

            //ValveMandatoryTestOnLossInOpening
            FillContentWithSwitch("ValveMandatoryTestOnLossInOpening", null, "ValveMandatoryTestOnLossInOpening");
        }

        private void CreateControlsUnitsSsmIcon250Lte(IDeviceModel model)
        {
            //ValveMustBeClosedWhenCommAbsenceForAConfigurableTime
            content.FillWithSwitchAndEntry("ValveMustBeClosedWhenCommAbsenceForAConfigurableTime".GetClientResource(),
                "ValveMustBeClosedWhenCommAbsenceForAConfigurableTime",
                "ValveNumberOfDaysWithoutCommsThreshold",
                null,
                "IsValveNumberOfDaysWithoutCommsThresholdSupported",
                5);

            //ValveMustBeClosedWhenTamperingAttemptsAboveThreshold
            content.FillWithSwitchAndEntry("ValveMustBeClosedWhenTamperingAttemptsAboveThreshold".GetClientResource(),
                "ValveMustBeClosedWhenTamperingAttemptsAboveThreshold",
                "ValveTamperingAttemptsThreshold",
                null,
                "IsValveTamperingAttemptsThresholdSupported",
                int.MaxValue, false, TrnValidatedEntry.TextAsUIntProperty);

            //ValveMustBeClosedWhenCriticalBatteryLevel
            FillContentWithSwitch("ValveMustBeClosedWhenCriticalBatteryLevel", null, "ValveMustBeClosedWhenCriticalBatteryLevel");

            //ValveMustBeCloseWhenPowerRestoredAfterInterruption
            if (UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteGen3Supported(model))
            {
                FillContentWithSwitch("ValveMustBeCloseWhenPowerRestoredAfterInterruption", null, "ValveMustBeCloseWhenPowerRestoredAfterInterruption");
            }

            //ValveMustBeClosedWhenMeasuringSystemFault
            FillContentWithSwitch("ValveMustBeClosedWhenMeasuringSystemFault", null, "ValveMustBeClosedWhenMeasuringSystemFault");

            //ValveMustBeClosedWhenEnableLeakageTestAndFail
            FillContentWithSwitch("ValveMustBeClosedWhenEnableLeakageTestAndFail", null, "ValveMustBeClosedWhenEnableLeakageTestAndFail");

            //ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute
            FillContentWithSwitch("ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute", null, "ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute");

            //ValveMustBeClosedWhenPressureIsOutOfRange
            FillContentWithSwitch("ValveMustBeClosedWhenPressureIsOutOfRange", null, "ValveMustBeClosedWhenPressureIsOutOfRange");

            //ValveMustBeClosedWhenGasTemperatureIsOutOfRange
            FillContentWithSwitch("ValveMustBeClosedWhenGasTemperatureIsOutOfRange", null, "ValveMustBeClosedWhenGasTemperatureIsOutOfRange");

            //ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange
            FillContentWithSwitch("ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange", null, "ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange");

            //ValveMustBeClosedWhenAirDetectedIntoGasPipe
            FillContentWithSwitch("ValveMustBeClosedWhenAirDetectedIntoGasPipe", null, "ValveMustBeClosedWhenAirDetectedIntoGasPipe");

            //ValveMustBeClosedWhenEarthquakeIsDetected
            FillContentWithSwitch("ValveMustBeClosedWhenEarthquakeIsDetected", null, "ValveMustBeClosedWhenEarthquakeIsDetected");
        }

        private void CreateControlsUnitsAdditionalItron()
        {
            FillContentWithSwitch("ValveMustBeClosedWhenBackflowEvent", null, "ValveMustBeClosedWhenBackflowEvent");

            FillContentWithSwitch("ValveMustBeClosedWhenBatteryLowEvent", null, "ValveMustBeClosedWhenBatteryLowEvent");

            FillContentWithSwitch("ValveMustBeClosedWhenOverflowEvent", null, "ValveMustBeClosedWhenOverflowEvent");

            FillContentWithSwitch("ValveMustBeClosedWhenTamperingEvent", null, "ValveMustBeClosedWhenTamperingEvent");
        }

        private void CreateControlsUnitsCtrF4()
        {
            content.FillWithSwitchAndEntry("ValveMustBeClosedWhenCommAbsenceForAConfigurableTime".GetClientResource(),
            "ValveMustBeClosedWhenCommAbsenceForAConfigurableTime",
            "ValveNumberOfDaysWithoutCommsThreshold",
            null,
            "IsValveNumberOfDaysWithoutCommsThresholdSupported",
            5);

            content.FillWithSwitchAndEntry("ValveMustBeClosedWhenTamperingAttemptsAboveThreshold".GetClientResource(),
           "ValveMustBeClosedWhenTamperingAttemptsAboveThreshold",
           "ValveTamperingAttemptsThreshold",
           null,
           "IsValveTamperingAttemptsThresholdSupported",
           int.MaxValue, false, TrnValidatedEntry.TextAsUIntProperty);

            FillContentWithSwitch("ValveMustBeClosedWhenCriticalBatteryLevel", null, "ValveMustBeClosedWhenCriticalBatteryLevel");

            FillContentWithSwitch("ValveMustBeClosedWhenUnauthorizedBatteryChange", null, "ValveMustBeClosedWhenUnauthorizedBatteryChange");

            FillContentWithSwitch("ValveMustBeClosedWhenTooLongBatteryChange", null, "ValveMustBeClosedWhenTooLongBatteryChange");

            FillContentWithSwitch("ValveMustBeClosedWhenMeasuringSystemFault", null, "ValveMustBeClosedWhenMeasuringSystemFault");

            FillContentWithSwitch("ValveCannotBeClosedOnSpecialDays", null, "ValveCannotBeClosedOnSpecialDays");

            FillContentWithSwitch("ValveMandatoryTestOnLossInOpening", null, "ValveMandatoryTestOnLossInOpening");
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
            return UIDeviceRules.IsValveConfigurationPGVSupported(model) ||
                   UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(model) ||
                   UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(model) ||
                   UIDeviceRules.IsValveConfigurationPGVCtrF4Supported(model);
        }
    }
}