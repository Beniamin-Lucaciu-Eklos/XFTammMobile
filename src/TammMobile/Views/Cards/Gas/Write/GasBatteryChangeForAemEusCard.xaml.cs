using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForAemEusCard : TrnCard
    {
        public GasBatteryChangeForAemEusCard()
            : this(null)
        {
        }

        public GasBatteryChangeForAemEusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeAemEus169Supported(model)
                || UIDeviceRules.IsBatteryChangeAemEus2169Supported(model)
                || UIDeviceRules.IsBatteryChangeAemEusGSMSupported(model))
            {
                content.Children.Add(new GasBatteryChangeForAemEusContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeAemEus169Supported(model)
                   || UIDeviceRules.IsBatteryChangeAemEus2169Supported(model)
                   || UIDeviceRules.IsBatteryChangeAemEusGSMSupported(model);
        }
    }
}