using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasPressureThresholdsCard : TrnCard
    {
        public GasPressureThresholdsCard()
            : this(null)
        {
        }

        public GasPressureThresholdsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            var minimumThresholdEntry = new TrnEntry
            {
                IsReadOnly = true,
                Header = "PressureThresholdsSettingMinimumThreshold".GetClientResource()
            };
            minimumThresholdEntry.SetBindingsFor("PressureThresholdsSettingMinimumThreshold");
            content.Children.Add(minimumThresholdEntry);

            var lowThresholdEntry = new TrnEntry
            {
                IsReadOnly = true,
                Header = "PressureThresholdsSettingLowThreshold".GetClientResource()
            };
            lowThresholdEntry.SetBindingsFor("PressureThresholdsSettingLowThreshold");
            content.Children.Add(lowThresholdEntry);

            var highThresholdEntry = new TrnEntry
            {
                IsReadOnly = true,
                Header = "PressureThresholdsSettingHighThreshold".GetClientResource()
            };
            highThresholdEntry.SetBindingsFor("PressureThresholdsSettingHighThreshold");
            content.Children.Add(highThresholdEntry);

            var maximumThresholdEntry = new TrnEntry
            {
                IsReadOnly = true,
                Header = "PressureThresholdsSettingMaximumThreshold".GetClientResource()
            };
            maximumThresholdEntry.SetBindingsFor("PressureThresholdsSettingMaximumThreshold");
            content.Children.Add(maximumThresholdEntry);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsGasPressureThresholdsFiorentiniSsmIcon250LteSupported(model);
        }
    }
}