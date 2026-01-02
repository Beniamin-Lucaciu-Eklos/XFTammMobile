using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterValveCard : TrnCard
    {
        public WaterValveCard()
            : this(null)
        {
        }

        public WaterValveCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //ValveOutputStateRead
            if (UIDeviceRules.IsValveOutputStateSupported(model))
            {
                var valveOutputStateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PhysicalStateOfTheValve".GetClientResource()
                };
                valveOutputStateRead.SetBindingsFor("ValveCurrentStatus");
                content.Children.Add(valveOutputStateRead);
            }

            //ValveAllowedDailyConsumption
            if (UIDeviceRules.IsValveAllowedDailyConsumptionWaterSupported(model))
            {
                var valveAllowedDailyConsumptionEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "ValveAllowedDailyConsumptionWater".GetClientResource()
                };
                valveAllowedDailyConsumptionEntry.SetBindingsFor("ValveAllowedDailyConsumption");
                content.Children.Add(valveAllowedDailyConsumptionEntry);
            }

            //ValveLimitationDaysRemaining
            if (UIDeviceRules.IsValveLimitationDaysRemainingWaterSupported(model))
            {
                var valveLimitationDaysRemainingEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "ValveLimitationDaysRemaining".GetClientResource()
                };
                valveLimitationDaysRemainingEntry.SetBindingsFor("ValveLimitationDaysRemaining");
                content.Children.Add(valveLimitationDaysRemainingEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsValveOutputStateSupported(model)
                || UIDeviceRules.IsValveAllowedDailyConsumptionWaterSupported(model)
                || UIDeviceRules.IsValveLimitationDaysRemainingWaterSupported(model);
        }
    }
}
