using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics.NLog
{
    [ExcludeFromCodeCoverage]
    public class TrnNLogBuilder : TrnLoggerBuilder<TrnNLogOptions, TrnNLogBuilder>
    {
        public TrnNLogBuilder PathFileName(string value)
        {
            Value.PathFileName = value;
            return this;
        }

        public TrnNLogBuilder IsTraceEnabled(bool value)
        {
            Value.IsTraceEnabled = value;
            return this;
        }

        public TrnNLogBuilder IsDailyArchive(bool value)
        {
            Value.IsDailyArchive = value;
            return this;
        }
    }
}
