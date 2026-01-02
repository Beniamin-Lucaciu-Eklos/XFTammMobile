#if DEBUG_TEST_FEATURES
using System.Text.Json.Serialization;
using System.Threading;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Core.Debugging;

public class TMDebugOptions : TrnOptions, ITrnAcquireService<TMDebugOptions>
{
    public TMDebugOptions()
    {
        IsBreakOnError = new ManualResetEvent(false);
        IsBreakOnTag = new ManualResetEvent(false);

        Targets = new TrnEnumFlagsDictionary<TMDebugTarget>();

        TraceEnergyDownloadInfo = new DebugHistoricalDataDownloadInfo();
        BillingProfileDownloadInfo = new DebugHistoricalDataDownloadInfo();
        EventsDownloadInfo = new DebugHistoricalDataDownloadInfo();
    }

    public TMDebugOptions Acquire(TMDebugOptions other)
    {
        if (other is not null && other != this)
        {
            IsFakeLicense = other.IsFakeLicense;
            IsOnlineLicenseToBeChecked = other.IsOnlineLicenseToBeChecked;

            UserName = other.UserName;
            UserPassword = other.UserPassword;
            UserAutenthicationKind = other.UserAutenthicationKind;
            UserCompanyInternalId = other.UserCompanyInternalId;

            HasUserAllSwFeaturesProfile = other.HasUserAllSwFeaturesProfile;

            HasUserAllTammMobileCodesEnabled = other.HasUserAllTammMobileCodesEnabled;

            IsAutoLogin = other.IsAutoLogin;
            IsOnlineLogin = other.IsOnlineLogin;

            PreselectedModelKind = other.PreselectedModelKind;

            PreselectedSerialNumber = other.PreselectedSerialNumber;

            PreselectedDeviceKeys = other.PreselectedDeviceKeys;

            IsEnableDeviceSecurityKeysDownloadForced = other.IsEnableDeviceSecurityKeysDownloadForced;

            TraceEnergyDownloadInfo = other.TraceEnergyDownloadInfo;

            BillingProfileDownloadInfo = other.BillingProfileDownloadInfo;

            EventsDownloadInfo = other.EventsDownloadInfo;

            IsCommDemo = other.IsCommDemo;

            IsPreBind = other.IsPreBind;

            IsPreBindFirmware = other.IsPreBindFirmware;

            IsDebugPageEnabled = other.IsDebugPageEnabled;

            IsBreakOnError = other.IsBreakOnError;

            IsBreakOnTag = other.IsBreakOnTag;

            Targets = other.Targets;
        }

        return this;
    }

    public TMDebugOptions SetUser(string userName, string password, TrnAuthenticationKind authenticationKind, string companyInternalId)
    {
        UserName = userName;
        UserPassword = password;
        UserAutenthicationKind = authenticationKind;
        UserCompanyInternalId = companyInternalId;

        return this;
    }

    public bool IsFakeLicense { get; set; }
    public bool IsOnlineLicenseToBeChecked { get; set; }

    public string UserName { get; set; }
    public string UserPassword { get; set; }
    public TrnAuthenticationKind UserAutenthicationKind { get; set; }
    public string UserCompanyInternalId { get; set; }

    public bool HasUserAllSwFeaturesProfile { get; set; }

    public bool HasUserAllTammMobileCodesEnabled { get; set; }

    public bool IsAutoLogin { get; set; }
    public bool IsOnlineLogin { get; set; }

    public DeviceModelKind? PreselectedModelKind { get; set; }

    public string PreselectedSerialNumber { get; set; }

    public TammMobileDeviceSecurityKeysV1 PreselectedDeviceKeys { get; set; }

    public bool IsEnableDeviceSecurityKeysDownloadForced { get; set; }

    public DebugHistoricalDataDownloadInfo TraceEnergyDownloadInfo { get; private set; }

    public DebugHistoricalDataDownloadInfo BillingProfileDownloadInfo { get; private set; }

    public DebugHistoricalDataDownloadInfo EventsDownloadInfo { get; protected set; }

    public bool IsCommDemo { get; set; }

    public bool IsPreBind { get; set; }

    public bool IsPreBindFirmware { get; set; }

    public bool IsDebugPageEnabled { get; set; }

    [JsonIgnore]
    public ManualResetEvent IsBreakOnError { get; private set; }

    [JsonIgnore]
    public ManualResetEvent IsBreakOnTag { get; private set; }

    public TrnEnumFlagsDictionary<TMDebugTarget> Targets { get; private set; }
}
#endif