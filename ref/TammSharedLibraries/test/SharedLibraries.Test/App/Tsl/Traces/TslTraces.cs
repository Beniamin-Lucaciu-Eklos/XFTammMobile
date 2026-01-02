using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

public interface ITracesStub : ITrnTraces
{
}

public class TslTraces : TrnTraces
{
    public TslTraces(TrnTracesSettings settings)
        : base(settings)
    {
    }
}
