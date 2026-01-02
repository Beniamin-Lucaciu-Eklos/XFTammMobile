using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterLeakageDiagnosticCard : TrnCard
    {
        public WaterLeakageDiagnosticCard()
            : this(null)
        {
        }

        public WaterLeakageDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //LeakageEventStartDateWater
            if (UIDeviceRules.IsLeakageEventStartDateWaterSupported(model))
            {
                var leakageEventStartDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventStartDateWater".GetClientResource()
                };
                leakageEventStartDateEntry.SetBindingsFor("LeakageEventStartDateWater");
                content.Children.Add(leakageEventStartDateEntry);
            }

            //LeakageEventEndDateWater
            if (UIDeviceRules.IsLeakageEventEndDateWaterSupported(model))
            {
                var leakageEventEndDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventEndDateWater".GetClientResource()
                };
                leakageEventEndDateEntry.SetBindingsFor("LeakageEventEndDateWater");
                content.Children.Add(leakageEventEndDateEntry);
            }

            //LeakageThreshlodWater
            if (UIDeviceRules.IsLeakageThresholdWaterSupported(model))
            {
                var leakageThreshlodEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_Threshold".GetClientResource()
                };
                leakageThreshlodEntry.SetBindingsFor("LeakageThreshlodWater");
                content.Children.Add(leakageThreshlodEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsLeakageEventStartDateWaterSupported(model)
                || UIDeviceRules.IsLeakageEventEndDateWaterSupported(model)
                || UIDeviceRules.IsLeakageThresholdWaterSupported(model);
        }
    }
}
