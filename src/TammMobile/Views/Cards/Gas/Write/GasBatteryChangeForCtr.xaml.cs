using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeForCtr : TrnCard
    {
        public GasBatteryChangeForCtr()
            : this(null)
        {
        }

        public GasBatteryChangeForCtr(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;
            //BatteryM1CTR
            if (UIDeviceRules.IsBatteryM1ChangeCTRSupported(model))
            {
                var batteryM1ChangeSwitch = new TrnValidatedSwitch { Header = "BatteryM1CTR".GetClientResource() };
                batteryM1ChangeSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "BatteryM1CTR");
                content.Children.Add(batteryM1ChangeSwitch);
            }

            //BatteryM2CTR
            if (UIDeviceRules.IsBatteryM2ChangeCTRSupported(model))
            {
                var batteryM2ChangeSwitch = new TrnValidatedSwitch { Header = "BatteryM2CTR".GetClientResource() };
                batteryM2ChangeSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "BatteryM2CTR");
                content.Children.Add(batteryM2ChangeSwitch);
            }

            //BatteryM3CTR
            if (UIDeviceRules.IsBatteryM3ChangeCTRSupported(model))
            {
                var batteryM3ChangeSwitch = new TrnValidatedSwitch { Header = "BatteryM3CTR".GetClientResource() };
                batteryM3ChangeSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "BatteryM3CTR");
                content.Children.Add(batteryM3ChangeSwitch);
            }

            //BatteryM4CTR
            if (UIDeviceRules.IsBatteryM4ChangeCTRSupported(model))
            {
                var batteryM4ChangeSwitch = new TrnValidatedSwitch { Header = "BatteryM4CTR".GetClientResource() };
                batteryM4ChangeSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "BatteryM4CTR");
                content.Children.Add(batteryM4ChangeSwitch);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeCTRSupported(model);
        }
    }
}