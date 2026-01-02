using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnHealthBuilder<THealth, TSettings, TBuilder>
        where THealth : ITrnHealth
        where TSettings : TrnHealthSettings, new()
        where TBuilder : TrnHealthBuilder<THealth, TSettings, TBuilder>
    {
        public TrnHealthBuilder(TSettings settings)
        {
            Settings = TrnHealthGuard.ThrowIfInvalid(settings, nameof(settings));
        }

        public TSettings Settings { get; }

        public abstract THealth Build(bool initializeKnownTasks);
    }
}