using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForFiorentiniExplorerMiniCard : TrnCard
    {
        public GasBatteryChangeForFiorentiniExplorerMiniCard()
            : this(null)
        {
        }

        public GasBatteryChangeForFiorentiniExplorerMiniCard(ITMContext context)
        {
            InitializeComponent();

            CreateControls();
        }

        private void CreateControls()
        {
            content.Children.Clear();

            content.Children.Add(new GasBatteryChangeForFiorentiniExplorerMiniContentView());
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeFiorentiniExplorerMiniSupported(model);
        }
    }
}