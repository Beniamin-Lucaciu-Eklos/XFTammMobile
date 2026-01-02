using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterNightConsumptionSetupCard : TrnCard
    {
        public WaterNightConsumptionSetupCard()
            : this(null)
        {
        }

        public WaterNightConsumptionSetupCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //ThresholdWriteUserControl
            if (UIDeviceRules.IsNightConsumptionThresholdSupported(model))
            {
                var threshold = new TrnValidatedEntry
                {
                    Header = "NightConsumptionThreshold".GetClientResource(),
                    ValidationPath = "NightConsumptionThreshold"
                };
                threshold.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "NightConsumptionThreshold");
                content.Children.Add(threshold);
            }

            //StartHourWriteUserControl
            if (UIDeviceRules.IsNightConsumptionStartHourSupported(model))
            {
                var startHour = new TrnValidatedNullableTimePicker
                {
                    Header = "NightConsumptionStartHour".GetClientResource(),
                    ValidationPath = "NightConsumptionStartHour",
                    TimeFormat = "HH"
                };
                startHour.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "NightConsumptionStartHour");
                content.Children.Add(startHour);
            }

            //EndHourWriteUserControl
            if (UIDeviceRules.IsNightConsumptionEndHourSupported(model))
            {
                var endHour = new TrnValidatedNullableTimePicker
                {
                    Header = "NightConsumptionEndHour".GetClientResource(),
                    ValidationPath = "NightConsumptionEndHour",
                    TimeFormat = "HH"
                };
                endHour.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "NightConsumptionEndHour");
                content.Children.Add(endHour);
            }

            //ReaminingDaysOfLimitationWriteUserControl
            if (UIDeviceRules.IsNightConsumptionRemainingDaysOfLimitationSupported(model))
            {
                var remainingDaysOfLimitation = new TrnValidatedEntry
                {
                    Header = "NightConsumptionRemainingDaysOfLimitation".GetClientResource(),
                    ValidationPath = "NightConsumptionRemainingDaysOfLimitation"
                };
                remainingDaysOfLimitation.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "NightConsumptionRemainingDaysOfLimitation");
                content.Children.Add(remainingDaysOfLimitation);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsNightConsumptionThresholdSupported(model)
                || UIDeviceRules.IsNightConsumptionStartHourSupported(model)
                || UIDeviceRules.IsNightConsumptionEndHourSupported(model)
                || UIDeviceRules.IsNightConsumptionRemainingDaysOfLimitationSupported(model);
        }
    }
}