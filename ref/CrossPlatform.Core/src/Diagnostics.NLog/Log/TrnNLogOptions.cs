using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics.NLog
{
    [ExcludeFromCodeCoverage]
    public class TrnNLogOptions : TrnLoggerOptions
    {
        public string PathFileName { get; set; }

        public bool IsTraceEnabled { get; set; }

        public bool IsDailyArchive { get; set; }
    }
}
