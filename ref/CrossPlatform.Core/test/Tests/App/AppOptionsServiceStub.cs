using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Core.Tests.App;

public interface IAppOptionsServiceStub : ITrnAppOptionsService
{
    string CustomAppSetting { get; }
}

public class AppOptionsServiceStub : TrnAppOptionsService<AppOptionsStub>, IAppOptionsServiceStub
{
    public AppOptionsServiceStub(IOptionsMonitor<AppOptionsStub> settings)
        : base(settings)
    {
    }

    public string CustomAppSetting => Options.CustomAppSetting;
}
