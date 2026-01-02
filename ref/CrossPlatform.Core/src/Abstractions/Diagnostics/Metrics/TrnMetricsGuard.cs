using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public static class TrnMetricsGuard
    {
        public static TSettings ThrowIfInvalid<TSettings>(TSettings settings, string parameterName)
            where TSettings : TrnMetricsSettings, new()
        {
            TrnGuard.ThrowIfNull(settings, parameterName);
            TrnGuard.ThrowIfNullOrWhitespace(settings.HostId, nameof(settings.HostId));
            TrnGuard.ThrowIfNullOrWhitespace(settings.ServiceName, nameof(settings.ServiceName));
            TrnGuard.ThrowIfNullOrWhitespace(settings.ServiceVersion, nameof(settings.ServiceVersion));

            return settings;
        }
    }
}
