using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Diagnostics;

public interface ITMHealth : ITrnHealth
{
}

public class TMHealth : TrnHealth
{
    public TMHealth(TrnHealthSettings settings)
        : base(settings)
    {
    }
}
