using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForFastModusCard : TrnCard
    {
        public GasBatteryChangeForFastModusCard()
            : this(null)
        {
        }

        public GasBatteryChangeForFastModusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            content.Children.Add(new GasBatteryChangeForFastModusContentView());
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeFiorentiniFastModusSupported(model);
        }
    }
}