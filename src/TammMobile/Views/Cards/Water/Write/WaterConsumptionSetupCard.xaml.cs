using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterConsumptionSetupCard : TrnCard
    {
        public WaterConsumptionSetupCard()
            : this(null)
        {
        }

        public WaterConsumptionSetupCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //HourlyConsumptionThresholdWriteUserControl
            if (UIDeviceRules.IsHourlyConsumptionThresholdSupported(model))
            {
                var threshold = new TrnValidatedEntry
                {
                    Header = "HourlyConsumptionThreshold".GetClientResource(),
                    ValidationPath = "HourlyConsumptionThreshold"
                };
                threshold.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "HourlyConsumptionThreshold");
                content.Children.Add(threshold);
            }

            //ZeroConsumptionThresholdWriteUserControl
            if (UIDeviceRules.IsZeroConsumptionThresholdSupported(model))
            {
                var threshold = new TrnValidatedEntry
                {
                    Header = "ZeroConsumptionThreshold".GetClientResource(),
                    ValidationPath = "ZeroConsumptionThreshold"
                };
                threshold.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "ZeroConsumptionThreshold");
                content.Children.Add(threshold);
            }

            //ZeroConsumptionDaysWriteUserControl
            if (UIDeviceRules.IsZeroConsumptionDaysSupported(model))
            {
                var days = new TrnValidatedEntry
                {
                    Header = "ZeroConsumptionDays".GetClientResource(),
                    IsEditable = false
                };
                days.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "ZeroConsumptionDays");
                content.Children.Add(days);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsHourlyConsumptionThresholdSupported(model)
                || UIDeviceRules.IsZeroConsumptionThresholdSupported(model)
                || UIDeviceRules.IsZeroConsumptionDaysSupported(model);
        }
    }
}