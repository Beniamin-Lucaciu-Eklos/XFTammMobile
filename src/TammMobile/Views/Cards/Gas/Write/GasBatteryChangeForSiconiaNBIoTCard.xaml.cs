using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForSiconiaNBIoTCard : TrnCard
    {
        public GasBatteryChangeForSiconiaNBIoTCard()
            : this(null)
        {
        }

        public GasBatteryChangeForSiconiaNBIoTCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeSiconiaNBIoTSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForSiconiaNBIoTContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeSiconiaNBIoTSupported(model);
        }
    }
}