using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForDeDImpFcCard : TrnCard
    {
        public GasBatteryChangeForDeDImpFcCard()
            : this(null)
        {
        }

        public GasBatteryChangeForDeDImpFcCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeDeDImpFcSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForDeDImpFcContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeDeDImpFcSupported(model);
        }
    }
}