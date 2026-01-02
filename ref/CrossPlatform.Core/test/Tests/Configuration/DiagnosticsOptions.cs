using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

[DataContract]
public class DiagnosticsOptions : TrnOptions
{
    public DiagnosticsOptions()
    {
        LogTags = new LogFlagsDictionary();
    }

    public const string SectionKey = nameof(DiagnosticsOptions);

    [DataMember]
    public LogFlagsDictionary LogTags { get; set; }
}
