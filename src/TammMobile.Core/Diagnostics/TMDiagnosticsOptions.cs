using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.Core.Diagnostics;

public class TMDiagnosticsOptions : TrnOptions, ITrnAcquireService<TMDiagnosticsOptions>
{
    public TMDiagnosticsOptions()
    {
        LogTags = new TMLogFlagsDictionary();
    }

    public TMDiagnosticsOptions Acquire(TMDiagnosticsOptions other)
    {
        if (other is not null && other != this)
        {
            LogTags = other.LogTags.Clone();
        }

        return this;
    }

    public TMLogFlagsDictionary LogTags { get; set; }
}
