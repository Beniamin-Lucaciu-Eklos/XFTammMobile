using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Diagnostics;

public class TMLogFlagsDictionary : TrnFlagsDictionary<string>, ITrnCloneService<TMLogFlagsDictionary>
{
    public TMLogFlagsDictionary()
        : base(new string[]
        {
            TMLogTag.None,
            TMLogTag.Unhandled,
            TMLogTag.ApplicationStart,
            TMLogTag.Navigation,
            TMLogTag.Validation,
            TMLogTag.Binding,
            TMLogTag.TaskExecution,
            TMLogTag.DatabaseCheck,
            TMLogTag.SynchronizationWithServer,
            TMLogTag.DeviceSecurityKeys,
            TMLogTag.ConfigurationCheck,
            TMLogTag.Login,
            TMLogTag.DeviceActivity,
            TMLogTag.DeviceCommFlow,
            TMLogTag.DeviceIO,
            TMLogTag.DeviceBackground,
            TMLogTag.DeviceHistorical,
            TMLogTag.ThirdParty,
            TMLogTag.UploadActivities,
            TMLogTag.DownloadActivities,
            TMLogTag.WalkBy,
            TMLogTag.DeviceCommunicationTestWithMdmService
        })
    {
    }

    public new TMLogFlagsDictionary Clone()
    {
        var cloned = new TMLogFlagsDictionary();
        cloned.Acquire(this);
        return cloned;
    }
}
