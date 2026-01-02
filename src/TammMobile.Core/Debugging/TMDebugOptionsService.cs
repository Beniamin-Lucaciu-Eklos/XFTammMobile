#if DEBUG_TEST_FEATURES
using Microsoft.Extensions.Options;
using System.Threading;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Core.Debugging;

public interface ITMDebugSettingsService : ITrnOptionsService<TMDebugOptions>
{
    bool IsFakeLicense { get; }
    bool IsOnlineLicenseToBeChecked { get; }

    string UserName { get; }
    string UserPassword { get; }
    TrnAuthenticationKind UserAutenthicationKind { get; }
    string UserCompanyInternalId { get; }

    bool HasUserAllSwFeaturesProfile { get; }

    bool HasUserAllTammMobileCodesEnabled { get; }

    bool IsAutoLogin { get; }
    bool IsOnlineLogin { get; }

    DeviceModelKind? PreselectedModelKind { get; }

    string PreselectedSerialNumber { get; }

    TammMobileDeviceSecurityKeysV1 PreselectedDeviceKeys { get; }

    bool IsEnableDeviceSecurityKeysDownloadForced { get; }

    DebugHistoricalDataDownloadInfo TraceEnergyDownloadInfo { get; }

    DebugHistoricalDataDownloadInfo BillingProfileDownloadInfo { get; }

    DebugHistoricalDataDownloadInfo EventsDownloadInfo { get; }

    bool IsCommDemo { get; }

    bool IsPreBind { get; }

    bool IsPreBindFirmware { get; }

    bool IsDebugPageEnabled { get; }

    ManualResetEvent IsBreakOnError { get; }

    ManualResetEvent IsBreakOnTag { get; }

    TrnReadonlyFlagsDictionary<TMDebugTarget> Targets { get; }
}

public class TMDebugOptionsService : TrnOptionsMonitorService<TMDebugOptions>, ITMDebugSettingsService
{
    public TMDebugOptionsService(IOptionsMonitor<TMDebugOptions> settings)
        : base(settings)
    {
    }

    public bool IsFakeLicense => Options.IsFakeLicense;
    public bool IsOnlineLicenseToBeChecked => Options.IsOnlineLicenseToBeChecked;

    public string UserName => Options.UserName;
    public string UserPassword => Options.UserPassword;
    public TrnAuthenticationKind UserAutenthicationKind => Options.UserAutenthicationKind;
    public string UserCompanyInternalId => Options.UserCompanyInternalId;

    public bool HasUserAllSwFeaturesProfile => Options.HasUserAllSwFeaturesProfile;

    public bool HasUserAllTammMobileCodesEnabled => Options.HasUserAllTammMobileCodesEnabled;

    public bool IsAutoLogin => Options.IsAutoLogin;
    public bool IsOnlineLogin => Options.IsOnlineLogin;

    public DeviceModelKind? PreselectedModelKind => Options.PreselectedModelKind;

    public string PreselectedSerialNumber => Options.PreselectedSerialNumber;

    public TammMobileDeviceSecurityKeysV1 PreselectedDeviceKeys => Options.PreselectedDeviceKeys;

    public bool IsEnableDeviceSecurityKeysDownloadForced => Options.IsEnableDeviceSecurityKeysDownloadForced;

    public DebugHistoricalDataDownloadInfo TraceEnergyDownloadInfo => Options.TraceEnergyDownloadInfo;

    public DebugHistoricalDataDownloadInfo BillingProfileDownloadInfo => Options.BillingProfileDownloadInfo;

    public DebugHistoricalDataDownloadInfo EventsDownloadInfo => Options.EventsDownloadInfo;

    public bool IsCommDemo => Options.IsCommDemo;

    public bool IsPreBind => Options.IsPreBind;

    public bool IsPreBindFirmware => Options.IsPreBindFirmware;

    public bool IsDebugPageEnabled => Options.IsDebugPageEnabled;

    public ManualResetEvent IsBreakOnError => Options.IsBreakOnError;

    public ManualResetEvent IsBreakOnTag => Options.IsBreakOnTag;

    public TrnReadonlyFlagsDictionary<TMDebugTarget> Targets => Options.Targets;
}
#endif