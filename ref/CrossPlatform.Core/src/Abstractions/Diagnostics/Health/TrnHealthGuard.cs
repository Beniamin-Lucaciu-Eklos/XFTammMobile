using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public static class TrnHealthGuard
    {
        public static TOptions ThrowIfInvalid<TOptions>(TOptions options, string parameterName)
            where TOptions : TrnHealthSettings, new()
        {
            TrnGuard.ThrowIfNull(options, parameterName);
            
            return options;
        }
    }
}
