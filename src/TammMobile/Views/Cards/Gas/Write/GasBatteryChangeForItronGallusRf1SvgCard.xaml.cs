using System.Reflection;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForItronGallusRf1SvgCard : TrnCard
    {
        public GasBatteryChangeForItronGallusRf1SvgCard()
            : this(null)
        {
        }

        public GasBatteryChangeForItronGallusRf1SvgCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeRF1sVGDLMSSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForItronGallusRf1SvgContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeRF1sVGDLMSSupported(model);
        }
    }
}