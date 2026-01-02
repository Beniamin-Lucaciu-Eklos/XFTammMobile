using DBEnum;
using TammMobile.Contracts.Devices;
using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.WorkOrder
{
    public interface IOrganizerRows : ITakingValues<IOrganizerRows>
    {
        long IDT { set; get; }

        long KID { set; get; }

        string IDN { get; set; }

        DeviceActivityCauses CAU { set; get; }

        string CAUDescription { get; }

        IValueInfo<KnownTimeZoneValues?> TimeZone { get; }

        IValueInfo<AutoDSTValues?> AutoDst { get; }

        IValueInfo<TimeSpan?> StartOfConventionalGasDay { get; }

        IValueInfo<string> Apn { get; }
        IValueInfo<string> ApnPwd { get; }
        IValueInfo<string> ApnUsn { get; }
        string CESI { get; set; }
        DateTime? EDATE { get; set; }
        IValueInfo<string> PLMN { get; }

        IValueInfo<string> FileName { get; }
        IValueInfo<string> FirmwareHashTag { get; }
        IValueInfo<string> FirmwareKDL { get; }
        IValueInfo<string> KeyC { get; }
        string KPR { get; set; }
        IValueInfo<ushort?> LeakageGasFlow { get; }
        IValueInfo<ushort?> LeakageTestDuration { get; }
        string Note { get; set; }
        IValueInfo<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan { get; }

        IValueInfo<string> SimPin { get; }
        IValueInfo<string> Iccid { get; }
        IValueInfo<string> SimTelephoneNumber { get; }
        IValueInfo<bool?> IsSimOnChip { get; }

        IValueInfo<bool?> PM1RFMode { get; }

        IValueInfo<string> PMInstMode { get; }

        string PREPR { get; set; }
        IValueInfo<bool?> SACCommunicationEnabled { get; }
        IValueInfo<string> SacIp { get; }
        IValueInfo<string> SacPort { get; }

        IValueInfo<RemoteClient> RemoteClient1 { get; }
        IValueInfo<RemoteClient> RemoteClient2 { get; }
        IValueInfo<RemoteClient> RemoteClient3 { get; }
        IValueInfo<RemoteClient> RemoteClient4 { get; }

        IValueInfo<bool?> ValveCannotBeClosedOnSpecialDays { get; }
        IValueInfo<string> ValveEnablePin { get; }
        IValueInfo<bool?> ValveMandatoryTestOnLossInOpening { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenCommAbsenceForAConfigurableTime { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenCriticalBatteryLevel { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenMeasuringSystemFault { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenTamperingAttemptsAboveThreshold { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenTooLongBatteryChange { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenUnauthorizedBatteryChange { get; }
        IValueInfo<ushort?> ValveNumberOfDaysWithoutCommsThreshold { get; }
        bool? ValveOutputState { get; set; }
        IValueInfo<bool?> ValvePINNeededForOpening { get; }
        string VF { get; set; }
        IValueInfo<int?> WakeUpDuration { get; }
        IValueInfo<TimeSpan?> AwakeningTime1 { get; }
        IValueInfo<TimeSpan?> AwakeningTime2 { get; }
        IValueInfo<TimeSpan?> AwakeningTime3 { get; }
        IValueInfo<TimeSpan?> AwakeningTime4 { get; }
        IValueInfo<TimeSpan?> WakeUpRandomInterval { get; }

        DateTime? SDATE { set; get; }

        ActivityOutcome? EsitoID { get; set; }

        IValueInfo<TimeSpan?> PushFrequency1 { get; }
        IValueInfo<TimeSpan?> PushFrequency2 { get; }

        IOrganizerRows ShallowCopy();
    }

    public enum ActivityOutcome
    {
        [DBValue("S")]
        Positive,
        [DBValue("N")]
        Negative,
    }

    public enum AutoDSTValues
    {
        [DBValue("0")]
        Manuale,
        [DBValue("1")]
        Automatica
    }
}
