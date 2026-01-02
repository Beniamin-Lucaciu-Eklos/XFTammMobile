using System.Reflection;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForItronGallusCellCard : TrnCard
    {
        public GasBatteryChangeForItronGallusCellCard()
            : this(null)
        {
        }

        public GasBatteryChangeForItronGallusCellCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeItronGallusSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForItronGallusCellContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeItronGallusSupported(model);
        }
    }
}