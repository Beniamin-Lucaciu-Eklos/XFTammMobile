using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasPressureThresholdsSettingsCard : TrnCard
    {
        public GasPressureThresholdsSettingsCard()
            : this(null)
        {
        }

        public GasPressureThresholdsSettingsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            var minimumPressureThresholdEntry = new TrnValidatedEntry
            {
                Header = "PressureThresholdsSettingMinimumThreshold".GetClientResource(),
                ValidationPath = "MinimumPressureThreshold"
            };
            minimumPressureThresholdEntry.SetBinding(TrnValidatedEntry.TextAsDoubleProperty, "MinimumPressureThreshold");
            content.Children.Add(minimumPressureThresholdEntry);

            var lowPressureThresholdEntry = new TrnValidatedEntry
            {
                Header = "PressureThresholdsSettingLowThreshold".GetClientResource(),
                ValidationPath = "LowPressureThreshold"
            };
            lowPressureThresholdEntry.SetBinding(TrnValidatedEntry.TextAsDoubleProperty, "LowPressureThreshold");
            content.Children.Add(lowPressureThresholdEntry);

            var highPressureThresholdEntry = new TrnValidatedEntry
            {
                Header = "PressureThresholdsSettingHighThreshold".GetClientResource(),
                ValidationPath = "HighPressureThreshold"
            };
            highPressureThresholdEntry.SetBinding(TrnValidatedEntry.TextAsDoubleProperty, "HighPressureThreshold");
            content.Children.Add(highPressureThresholdEntry);

            var maximumPressureThresholdEntry = new TrnValidatedEntry
            {
                Header = "PressureThresholdsSettingMaximumThreshold".GetClientResource(),
                ValidationPath = "MaximumPressureThreshold"
            };
            maximumPressureThresholdEntry.SetBinding(TrnValidatedEntry.TextAsDoubleProperty, "MaximumPressureThreshold");
            content.Children.Add(maximumPressureThresholdEntry);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsGasPressureThresholdsFiorentiniSsmIcon250LteSupported(model);
        }
    }
}