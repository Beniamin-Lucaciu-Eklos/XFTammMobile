using System.Net.Http;

namespace Terranova.CrossPlatform.Core.Abstractions.App;

public interface ITrnPlatformService
{
    TrnAppVersion GetVersion();

    HttpMessageHandler RetrieveHttpMessageHandler();

    void Terminate();
}
