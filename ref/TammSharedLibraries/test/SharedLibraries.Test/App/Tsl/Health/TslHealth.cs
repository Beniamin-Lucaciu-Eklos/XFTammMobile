using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

public interface ITslHealthStub : ITrnHealth
{
}

public class TslHealth : TrnHealth
{
    public TslHealth(TrnHealthSettings settings)
        : base(settings)
    {
    }
}
