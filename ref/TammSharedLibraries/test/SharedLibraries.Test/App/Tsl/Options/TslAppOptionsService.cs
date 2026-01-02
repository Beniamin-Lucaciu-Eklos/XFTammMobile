using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public interface ITslAppOptionsService : ITrnAppOptionsService
{
    string CustomAppSetting { get; }
}

public class TslAppOptionsService : TrnAppOptionsService<TslAppOptions>, ITslAppOptionsService
{
    public TslAppOptionsService(IOptionsMonitor<TslAppOptions> settings)
        : base(settings)
    {
    }

    public string CustomAppSetting => Options.CustomAppSetting;
}
