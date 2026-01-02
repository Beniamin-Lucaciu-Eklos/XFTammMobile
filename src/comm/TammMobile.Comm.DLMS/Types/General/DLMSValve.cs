using System;

namespace TammMobile.Comm.Dlms.Types.General
{
    [Flags]
    public enum DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags
    {
        None = 0x0,
        MustBeClosedWhenCommAbsenceForAConfigurableTime = 0x1,
        MustBeClosedWhenTamperingAttemptsAboveThreshold = 0x2,
        MustBeClosedWhenCriticalBatteryLevel = 0x4,
        MustBeCloseWhenPowerRestoredAfterInterruption = 0x8,
        MustBeClosedWhenMeasuringSystemFault = 0x20,
        MustBeClosedWhenEnableLeakageTestAndFail = 0x100,
        MustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute = 0x200,
        MustBeClosedWhenPressureIsOutOfRange = 0x400,
        MustBeClosedWhenGasTemperatureIsOutOfRange = 0x800,
        MustBeClosedWhenAmbientTemperatureIsOutOfRange = 0x1000,
        MustBeClosedWhenAirDetectedIntoGasPipe = 0x2000,
        MustBeClosedWhenEarthquakeIsDetected = 0x4000
    }

    public class DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE
    {
        public DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE()
        {
        }

        public DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags content)
        {
            this.Content = content;
        }

        public DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags Content { get; set; }

        public bool MustBeClosedWhenCommAbsenceForAConfigurableTime
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenCommAbsenceForAConfigurableTime); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenCommAbsenceForAConfigurableTime, value); }
        }

        public bool MustBeClosedWhenTamperingAttemptsAboveThreshold
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenTamperingAttemptsAboveThreshold); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenTamperingAttemptsAboveThreshold, value); }
        }

        public bool MustBeClosedWhenCriticalBatteryLevel
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenCriticalBatteryLevel); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenCriticalBatteryLevel, value); }
        }

        public bool MustBeCloseWhenPowerRestoredAfterInterruption
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeCloseWhenPowerRestoredAfterInterruption); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeCloseWhenPowerRestoredAfterInterruption, value); }
        }

        public bool MustBeClosedWhenMeasuringSystemFault
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenMeasuringSystemFault); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenMeasuringSystemFault, value); }
        }

        public bool MustBeClosedWhenEnableLeakageTestAndFail
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenEnableLeakageTestAndFail); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenEnableLeakageTestAndFail, value); }
        }

        public bool MustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute, value); }
        }

        public bool MustBeClosedWhenPressureIsOutOfRange
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenPressureIsOutOfRange); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenPressureIsOutOfRange, value); }
        }

        public bool MustBeClosedWhenGasTemperatureIsOutOfRange
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenGasTemperatureIsOutOfRange); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenGasTemperatureIsOutOfRange, value); }
        }

        public bool MustBeClosedWhenAmbientTemperatureIsOutOfRange
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenAmbientTemperatureIsOutOfRange); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenAmbientTemperatureIsOutOfRange, value); }
        }

        public bool MustBeClosedWhenAirDetectedIntoGasPipe
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenAirDetectedIntoGasPipe); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenAirDetectedIntoGasPipe, value); }
        }

        public bool MustBeClosedWhenEarthquakeIsDetected
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenEarthquakeIsDetected); }
            set { SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags.MustBeClosedWhenEarthquakeIsDetected, value); }
        }

        private void SetContentFlag(DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags flag, bool unsetOrSet)
        {
            if (unsetOrSet)
                this.Content |= flag;
            else
                this.Content &= ~flag;
        }
    }

    [Flags]
    public enum DLMSValveClosureCauseFlags
    {
        ValveClosedDueToCommunicationAbsenceForFewDays = 0x1,
        ValveClosedDueToFewTamperingAttempts = 0x2,
        ValveClosedDueToBatteryLevelBelowDefinedValue = 0x4,
        ValveClosedDueToUnauthorizedBatteryChange = 0x8,
        ValveClosedDueToBatteryChangeTimeExceededMaximumLimit = 0x10,
        ValveClosedDueToMeasuringSystemFault = 0x20,
        ValveClosedDueToRemoteOrLocalCommand = 0x40
    }

    public class DLMSValveClosureCause
    {
        public DLMSValveClosureCause()
        {
        }

        public DLMSValveClosureCause(DLMSValveClosureCauseFlags content)
        {
            this.Content = content;
        }

        public DLMSValveClosureCauseFlags Content { get; set; }

        public bool ValveClosedDueToCommunicationAbsenceForFewDays
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToCommunicationAbsenceForFewDays);
            }
        }

        public bool ValveClosedDueToFewTamperingAttempts
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToFewTamperingAttempts);
            }
        }

        public bool ValveClosedDueToBatteryLevelBelowDefinedValue
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToBatteryLevelBelowDefinedValue);
            }
        }

        public bool ValveClosedDueToUnauthorizedBatteryChange
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToUnauthorizedBatteryChange);
            }
        }

        public bool ValveClosedDueToBatteryChangeTimeExceededMaximumLimit
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit);
            }
        }

        public bool ValveClosedDueToMeasuringSystemFault
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToMeasuringSystemFault);
            }
        }

        public bool ValveClosedDueToRemoteOrLocalCommand
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToRemoteOrLocalCommand);
            }
        }
    }
}
