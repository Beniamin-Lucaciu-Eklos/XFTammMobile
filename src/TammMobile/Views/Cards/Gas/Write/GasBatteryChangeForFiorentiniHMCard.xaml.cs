using System.Reflection;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForFiorentiniHMCard : TrnCard
    {
        public GasBatteryChangeForFiorentiniHMCard()
            : this(null)
        {
        }

        public GasBatteryChangeForFiorentiniHMCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeFiorentiniHMSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForFiorentiniHMContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeFiorentiniHMSupported(model);
        }
    }
}