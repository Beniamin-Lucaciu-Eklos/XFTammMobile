using System;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace TammMobile.Core.App;

public class TMAppOptions : TrnMobileAppOptions,
                                ITrnAcquireService<TMAppOptions>,
                                ITrnCloneService<TMAppOptions>
{
    public TMAppOptions()
    {
        Description = ResourcesHelper.GetResourceString("General_AppTitle");
        Version = new TrnAppVersion();
    }

    public TMAppOptions Acquire(TMAppOptions other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            InstanceId = other.InstanceId;
            WfmId = other.WfmId;
            WFMCode = other.WFMCode;
            WebServerAddress = other.WebServerAddress;
            EipMode = other.EipMode;
            DatabaseVersion = other.DatabaseVersion;
            LastSynchronizationTimestamp = other.LastSynchronizationTimestamp;
            LastLoggedInUserName = other.LastLoggedInUserName;
            LastLoggedInCompanyId = other.LastLoggedInCompanyId;
            AppActivityLastCounter = other.AppActivityLastCounter;
            OfflineForced = other.OfflineForced;
            WebApiTimeout = other.WebApiTimeout;
            HandHeldId = other.HandHeldId;
            DeviceId = other.DeviceId;
            WalkByCsvFileNamePrefix = other.WalkByCsvFileNamePrefix;
            WalkByCsvSeparator = other.WalkByCsvSeparator;

            SerializedCommDevice = other.SerializedCommDevice;
        }

        return this;
    }

    public override TrnAppOptions Acquire(TrnAppOptions other)
    {
        if (other is not null)
        {
            if (other is TMAppOptions)
            {
                return Acquire((TMAppOptions)other);
            }
            else
            {
                base.Acquire(other);
            }
        }

        return this;
    }

    public new TMAppOptions Clone()
    {
        return new TMAppOptions().Acquire(this);
    }

    public const string ApplicationName = "TammMobile";

    public string InstanceId { get; set; }

    public string WfmId { get; set; }

    public string WFMCode { get; set; }

    public string WebServerAddress { get; set; }

    public string EipMode { get; set; }

    public string DatabaseVersion { get; set; }

    public DateTime? LastSynchronizationTimestamp { get; set; }

    public string LastLoggedInUserName { get; set; }
    
    public string LastLoggedInCompanyId { get; set; }

    public int AppActivityLastCounter { get; set; }

    public bool OfflineForced { get; set; }

    public TimeSpan WebApiTimeout { get; set; }

    public string HandHeldId { get; set; }

    public string DeviceId { get; set; }

    public string WalkByCsvFileNamePrefix { get; set; }

    public string WalkByCsvSeparator { get; set; }

    public string SerializedCommDevice { get; set; }
}
