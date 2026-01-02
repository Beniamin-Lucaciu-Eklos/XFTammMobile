using Prism.Ioc;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Mobile.Template.UWP
{
    public class TemplateUWPPlatformInitializer : TemplatePlatformInitializer
    {
        public TemplateUWPPlatformInitializer(Windows.UI.Xaml.Application uwpApplication)
        {
            UWPAplication = uwpApplication;
        }

        public override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            Terranova.CrossPlatform.Mobile.UWP.Renderers.RenderersInitializer.Initialize();
        }

        protected override ITrnAppVersion GetVersion() => Assembly.GetExecutingAssembly().GetVersion();

        public Windows.UI.Xaml.Application UWPAplication { get; }
    }
}
