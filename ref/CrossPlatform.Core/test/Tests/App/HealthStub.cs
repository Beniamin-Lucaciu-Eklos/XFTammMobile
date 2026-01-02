using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

public interface IHealthStub : ITrnHealth
{
}

public class HealthStub : TrnHealth
{
    public HealthStub(TrnHealthSettings settings)
        : base(settings)
    {
    }
}
