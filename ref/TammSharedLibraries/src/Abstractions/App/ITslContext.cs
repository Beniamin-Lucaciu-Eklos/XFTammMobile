using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.Abstractions.App
{
    public interface ITslContext : ITrnContext
    {
        new ITslApplication Application { get; }
    }
}
