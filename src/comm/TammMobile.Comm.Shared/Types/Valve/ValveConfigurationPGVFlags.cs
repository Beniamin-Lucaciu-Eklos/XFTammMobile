using System;

namespace TammMobile.Comm.Shared.Types.Valve;

[Flags]
public enum ValveConfigurationPGVFlags
{
    None = 0x0,
    MustBeClosedWhenCommAbsenceForAConfigurableTime = 0x1,
    MustBeClosedWhenTamperingAttemptsAboveThreshold = 0x2,
    MustBeClosedWhenCriticalBatteryLevel = 0x4,
    MustBeClosedWhenUnauthorizedBatteryChange = 0x8,
    MustBeClosedWhenTooLongBatteryChange = 0x10,
    MustBeClosedWhenMeasuringSystemFault = 0x20,
    CannotBeClosedOnSpecialDays = 0x40,
    PINNeededForOpening = 0x80,
    MandatoryTestOnLossInOpening = 0x100,
    Reserved1 = 0x200,
    Reserved2 = 0x400,
    Reserved3 = 0x800,
    Reserved4 = 0x1000,
    Reserved5 = 0x2000,
    Reserved6 = 0x4000,
    Reserved7 = 0x8000
}
