using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public static class TrnTracesGuard
    {
        public static TSettings ThrowIfInvalid<TSettings>(TSettings settings, string parameterName)
            where TSettings : TrnTracesSettings, new()
        {
            TrnGuard.ThrowIfNull(settings, parameterName);

            return settings;
        }
    }
}
