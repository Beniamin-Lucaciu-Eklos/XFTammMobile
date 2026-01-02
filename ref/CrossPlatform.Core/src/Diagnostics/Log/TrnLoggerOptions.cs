using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnLoggerOptions : ITrnAcquireService<TrnLoggerOptions>
    {
        public TrnLoggerOptions Acquire(TrnLoggerOptions other)
        {
            if (other is not null && other != this)
            {
            }

            return this;
        }
    }
}
