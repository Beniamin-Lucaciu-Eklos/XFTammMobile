using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile
{
    public enum TammMobileWorkOrderReadingKind
    {
        LastBillingPeriod,
        PreviousBillingPeriod,
        Monthly,
        Daily,
        Current
    }

    public enum TammMobileWorkOrderLoadProfileSamplingKind
    {
        QuarterHour,
        Hour,
    }

    public enum TammMobileWorkOrderReadingCriteria
    {
        Period,
        Date
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobilePlatform
    {
        [DBValue("D")]
        Android,
        [DBValue("S")]
        Windows,
        [DBValue("A")]
        AndroidXamarin,
        [DBValue("U")]
        UWPXamarin,
        [DBValue("W")]
        WindowsXamarin,
        [DBValue("P")]
        iPadOSXamarin,
        [DBValue("O")]
        iOSXamarin,
        [DBValue("K")]
        Unknown
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobileLicenseStatus
    {
        [DBValue("")]
        Absent,
        [DBValue("R")]
        Requested,
        [DBValue("A")]
        Active,
        [DBValue("E")]
        Expired,
        [DBValue("D")]
        Disabled,
        [DBValue("S")]
        Released,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobileLogKind
    {
        [DBValue("L")]
        License,
        [DBValue("K")]
        DeviceSecurityKeys,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobileLicenseAssignmentMode
    {
        Automatic,
        Manual
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobileActivityKind
    {
        [DBValue("A")]
        TokenAssignment,
        [DBValue("B")]
        DeviceRegistration,
        [DBValue("C")]
        RefusalLicenseAssignment,
        [DBValue("D")]
        LicenseDisabling,
        [DBValue("E")]
        LicenseEnabling,
        [DBValue("K")]
        DeviceSecurityKeysDownload,
        [DBValue("N")]
        TokenRenew,
        [DBValue("R")]
        LicenseRequest,
        [DBValue("X")]
        LicenseExpired,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobileLogResult
    {
        [DBValue("O")]
        Success,
        [DBValue("K")]
        Error,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobileHandHeldRequestSource
    {
        [DBValue("S")]
        StandAlone,
        [DBValue("P")]
        WorkOrder,
        [DBValue("W")]
        WorkForceOrder,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum TammMobileDeviceKind
    {
        Unknown,
        [DBValue("G")]
        GdM,
        [DBValue("Y")]
        Gateway,
        [DBValue("L")]
        DataLogger,
        [DBValue("E")]
        GdMEnergy,
    }
}