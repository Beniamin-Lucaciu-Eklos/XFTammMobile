using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

public interface ITracesStub : ITrnTraces
{
}

public class TracesStub : TrnTraces
{
    public TracesStub(TrnTracesSettings settings)
        : base(settings)
    {
    }
}
