using System.Net.Http;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.MVVM.Forms.App;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;

namespace Terranova.CrossPlatform.Mobile.Core.App
{
    public interface ITrnMobilePlatformService : ITrnPlatformService, IPlatformInitializer
    {
        ITrnPermissionsManager PermissionsManager { get; }

        Task InitializeAsync(ITrnPermissionsManager permissionsManager);

        bool IsFileUriValid(string fileUri);
    }

    public abstract class TrnMobilePlatformService : ITrnMobilePlatformService
    {
        public abstract ITrnPermissionsManager PermissionsManager { get; protected set; }

        public abstract Task InitializeAsync(ITrnPermissionsManager permissionsManager);

        public abstract bool IsFileUriValid(string fileUri);

        public abstract TrnAppVersion GetVersion();

        public abstract HttpMessageHandler RetrieveHttpMessageHandler();

        public abstract void Terminate();
    }
}