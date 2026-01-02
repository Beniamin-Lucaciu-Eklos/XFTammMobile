using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Diagnostics;

public interface ITMTraces : ITrnTraces
{
}

public class TMTraces : TrnTraces
{
    public TMTraces(TrnTracesSettings settings)
        : base(settings)
    {
    }
}
