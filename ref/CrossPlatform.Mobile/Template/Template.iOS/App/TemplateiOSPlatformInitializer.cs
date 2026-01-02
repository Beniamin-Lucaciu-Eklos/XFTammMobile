using Prism.Ioc;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Mobile.Template.iOS
{
    public class TemplateiOSPlatformInitializer : TemplatePlatformInitializer
    {
        public TemplateiOSPlatformInitializer(AppDelegate appDelegate)
        {
            IOSAppDelegate = appDelegate;
        }

        public override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            Terranova.CrossPlatform.Mobile.iOS.Renderers.RenderersInitializer.Initialize();
        }

        protected override ITrnAppVersion GetVersion() => Assembly.GetExecutingAssembly().GetVersion();

        public AppDelegate IOSAppDelegate { get; }
    }
}