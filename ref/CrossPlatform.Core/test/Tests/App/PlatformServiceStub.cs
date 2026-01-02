using System.Net.Http;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Core.Tests.App;

public interface IPlatformServiceStub : ITrnPlatformService
{
}

public class PlatformServiceStub : IPlatformServiceStub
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
