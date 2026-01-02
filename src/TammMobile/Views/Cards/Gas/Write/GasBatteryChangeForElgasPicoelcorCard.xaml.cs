using System.Reflection;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForElgasPicoelcorCard : TrnCard
    {
        public GasBatteryChangeForElgasPicoelcorCard()
            : this(null)
        {
        }

        public GasBatteryChangeForElgasPicoelcorCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeElgasPicoelcorSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForElgasPicoelcorContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeElgasPicoelcorSupported(model);
        }
    }
}