using System.Reflection;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForFiorentiniExplorerPlusCard : TrnCard
    {
        public GasBatteryChangeForFiorentiniExplorerPlusCard()
            : this(null)
        {
        }

        public GasBatteryChangeForFiorentiniExplorerPlusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeFiorentiniExplorerPlusSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForFiorentiniExplorerPlusContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeFiorentiniExplorerPlusSupported(model);
        }
    }
}