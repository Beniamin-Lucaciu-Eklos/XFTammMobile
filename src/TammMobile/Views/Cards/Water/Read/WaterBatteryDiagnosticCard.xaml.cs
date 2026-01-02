using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterBatteryDiagnosticCard : TrnCard
    {
        public WaterBatteryDiagnosticCard()
            : this(null)
        {
        }

        public WaterBatteryDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //BatteryEventStartDate
            if (UIDeviceRules.IsBatteryEventStartDateWaterSupported(model))
            {
                var batteryEventStartDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventStartDateWater".GetClientResource()
                };
                batteryEventStartDateEntry.SetBindingsFor("BatteryEventStartDate");
                content.Children.Add(batteryEventStartDateEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryEventStartDateWaterSupported(model);
        }
    }
}
