using Prism;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xamarin.Forms;
using Xamarin.Forms.Platform.WPF;

namespace TammMobile.Tools.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : FormsApplicationPage
    {
        public MainWindow()
        {
            InitializeComponent();
            //Forms.Init();
            //LoadApplication(new TammMobile.App(new WpfInitializer()));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //TammMobile.App.Init().ContinueWith(r =>
            //{
            //    TammMobile.App.LogApplicationStart(false);
            //    Forms.Init();
            //    LoadApplication(new TammMobile.App(new WpfInitializer()));
            //});
        }
    }

    public class WpfInitializer : IPlatformInitializer
    {
        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // Register any platform specific implementations
            //containerRegistry.RegisterSingleton<ILauncherService, UWPLauncherService>();
            //containerRegistry.RegisterSingleton<ITrnStorageAccessService, UWPStorageAccessService>();
        }
    }
}
