using Microsoft.Extensions.Options;
using System;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace TammMobile.Core.App;

public interface ITMAppOptionsService : ITrnMobileAppOptionsService
{
    string InstanceId { get; }

    string WfmId { get; }

    string WFMCode { get; }

    string WebServerAddress { get; }

    string EipMode { get; }

    string DatabaseVersion { get; }

    DateTime? LastSynchronizationTimestamp { get; }

    string LastLoggedInUserName { get; }

    string LastLoggedCompanyId { get; }

    int AppActivityLastCounter { get; }

    bool OfflineForced { get; }

    TimeSpan WebApiTimeout { get; }

    string HandHeldId { get; }

    string DeviceId { get; }

    string WalkByCsvFileNamePrefix { get; }

    string WalkByCsvSeparator { get; }

    string SerializedCommDevice { get; }

    new TMAppOptions GetOptions();
}

public class TMAppOptionsService : TrnMobileAppOptionsService<TMAppOptions>, ITMAppOptionsService
{
    public TMAppOptionsService(IOptionsMonitor<TMAppOptions> settings)
        : base(settings)
    {
    }

    public string InstanceId => Options.InstanceId;

    public string WfmId => Options.WfmId;

    public string WFMCode => Options.WFMCode;

    public string WebServerAddress => Options.WebServerAddress;

    public string EipMode => Options.EipMode;

    public string DatabaseVersion => Options.DatabaseVersion;

    public DateTime? LastSynchronizationTimestamp => Options.LastSynchronizationTimestamp;

    public string LastLoggedInUserName => Options.LastLoggedInUserName;

    public string LastLoggedCompanyId => Options.LastLoggedInCompanyId;

    public int AppActivityLastCounter => Options.AppActivityLastCounter;

    public bool OfflineForced => Options.OfflineForced;

    public TimeSpan WebApiTimeout => Options.WebApiTimeout;

    public string HandHeldId => Options.HandHeldId;

    public string DeviceId => Options.DeviceId;

    public string WalkByCsvFileNamePrefix => Options.WalkByCsvFileNamePrefix;

    public string WalkByCsvSeparator => Options.WalkByCsvSeparator;

    public string SerializedCommDevice => Options.SerializedCommDevice;
}
