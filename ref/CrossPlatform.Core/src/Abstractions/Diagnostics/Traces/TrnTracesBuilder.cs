using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnTracesBuilder<TTraces, TSettings, TBuilder>
        where TTraces : ITrnTraces
        where TSettings : TrnTracesSettings, new()
        where TBuilder : TrnTracesBuilder<TTraces, TSettings, TBuilder>
    {
        public TrnTracesBuilder(TSettings settings)
        {
            Settings = TrnTracesGuard.ThrowIfInvalid(settings, nameof(settings));
        }

        public TSettings Settings { get; }

        public abstract TTraces Build();
    }
}