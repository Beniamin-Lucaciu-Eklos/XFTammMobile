using System.Net.Http;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public interface ITslPlatformServiceFake : ITrnPlatformService
{
}

public class TslPlatformServiceFake : ITslPlatformServiceFake
{
    private static readonly Assembly ExecutingAssembly = Assembly.GetExecutingAssembly();

    public TrnAppVersion GetVersion()
    {
        var version = ExecutingAssembly.GetVersion();
        return version;
    }

    public HttpMessageHandler RetrieveHttpMessageHandler()
    {
        return new HttpClientHandler();
    }

    public void Terminate()
    {
    }
}
