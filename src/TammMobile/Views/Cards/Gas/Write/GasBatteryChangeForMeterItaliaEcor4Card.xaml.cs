using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForMeterItaliaEcor4Card : TrnCard
    {
        public GasBatteryChangeForMeterItaliaEcor4Card()
            : this(null)
        {
        }

        public GasBatteryChangeForMeterItaliaEcor4Card(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeMeterItaliaEcor4Supported(model))
            {
                content.Children.Add(new GasBatteryChangeForMeterItaliaEcor4ContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeMeterItaliaEcor4Supported(model);
        }
    }
}