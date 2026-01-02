using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class LogFlagsDictionary : TrnFlagsDictionary<string>
{
    public const string UnhandledFlag = nameof(UnhandledFlag);

    public LogFlagsDictionary()
        : base(new string[]
        {
            UnhandledFlag,
        })
    {
    }
}
