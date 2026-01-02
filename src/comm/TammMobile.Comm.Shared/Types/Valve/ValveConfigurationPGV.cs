namespace TammMobile.Comm.Shared.Types.Valve;

public class ValveConfigurationPGV
{
    public ValveConfigurationPGV()
    {
    }

    public ValveConfigurationPGV(ValveConfigurationPGVFlags content)
    {
        this.Content = content;
    }

    public ValveConfigurationPGVFlags Content { get; set; }

    public bool MustBeClosedWhenCommAbsenceForAConfigurableTime
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.MustBeClosedWhenCommAbsenceForAConfigurableTime); }
        set { SetContentFlag(ValveConfigurationPGVFlags.MustBeClosedWhenCommAbsenceForAConfigurableTime, value); }
    }

    public bool MustBeClosedWhenTamperingAttemptsAboveThreshold
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.MustBeClosedWhenTamperingAttemptsAboveThreshold); }
        set { SetContentFlag(ValveConfigurationPGVFlags.MustBeClosedWhenTamperingAttemptsAboveThreshold, value); }
    }

    public bool MustBeClosedWhenCriticalBatteryLevel
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.MustBeClosedWhenCriticalBatteryLevel); }
        set { SetContentFlag(ValveConfigurationPGVFlags.MustBeClosedWhenCriticalBatteryLevel, value); }
    }

    public bool MustBeClosedWhenUnauthorizedBatteryChange
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.MustBeClosedWhenUnauthorizedBatteryChange); }
        set { SetContentFlag(ValveConfigurationPGVFlags.MustBeClosedWhenUnauthorizedBatteryChange, value); }
    }

    public bool MustBeClosedWhenTooLongBatteryChange
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.MustBeClosedWhenTooLongBatteryChange); }
        set { SetContentFlag(ValveConfigurationPGVFlags.MustBeClosedWhenTooLongBatteryChange, value); }
    }

    public bool MustBeClosedWhenMeasuringSystemFault
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.MustBeClosedWhenMeasuringSystemFault); }
        set { SetContentFlag(ValveConfigurationPGVFlags.MustBeClosedWhenMeasuringSystemFault, value); }
    }

    public bool CannotBeClosedOnSpecialDays
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.CannotBeClosedOnSpecialDays); }
        set { SetContentFlag(ValveConfigurationPGVFlags.CannotBeClosedOnSpecialDays, value); }
    }

    public bool PINNeededForOpening
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.PINNeededForOpening); }
        set { SetContentFlag(ValveConfigurationPGVFlags.PINNeededForOpening, value); }
    }

    public bool MandatoryTestOnLossInOpening
    {
        get { return this.Content.HasFlag(ValveConfigurationPGVFlags.MandatoryTestOnLossInOpening); }
        set { SetContentFlag(ValveConfigurationPGVFlags.MandatoryTestOnLossInOpening, value); }
    }

    private void SetContentFlag(ValveConfigurationPGVFlags flag, bool unsetOrSet)
    {
        if (unsetOrSet)
            this.Content |= flag;
        else
            this.Content &= ~flag;
    }
}
