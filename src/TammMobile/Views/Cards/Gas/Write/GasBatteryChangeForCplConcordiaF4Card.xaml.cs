using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForCplConcordiaF4Card : TrnCard
    {
        public GasBatteryChangeForCplConcordiaF4Card()
            : this(null)
        {
        }

        public GasBatteryChangeForCplConcordiaF4Card(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeCplConcordiaF4Supported(model))
            {
                content.Children.Add(new GasBatteryChangeForCplConcordiaF4ContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeCplConcordiaF4Supported(model);
        }
    }
}