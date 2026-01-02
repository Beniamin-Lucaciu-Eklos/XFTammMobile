using System;
using System.Threading.Tasks;
using Windows.UI.Xaml;

namespace Terranova.CrossPlatform.Mobile.Template.UWP
{
    public sealed partial class MainPage
    {
        public MainPage()
        {
            this.InitializeComponent();

            InitAsync().Wait();
        }

        private async Task InitAsync()
        {
            try
            {
                var initializer = new TemplateUWPPlatformInitializer(Application.Current);
                await initializer.InitializeAsync(false, Windows.Storage.ApplicationData.Current.LocalFolder.Path);
                var app = new Terranova.CrossPlatform.Mobile.Template.App(initializer);
                LoadApplication(app);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }
    }
}
