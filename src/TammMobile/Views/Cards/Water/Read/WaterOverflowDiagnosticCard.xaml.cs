using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterOverflowDiagnosticCard : TrnCard
    {
        public WaterOverflowDiagnosticCard()
            : this(null)
        {
        }

        public WaterOverflowDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //OVERFLOWEventStartDate
            if (UIDeviceRules.IsOverflowEventStartDateWaterSupported(model))
            {
                var leakageEventStartDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventStartDateWater".GetClientResource()
                };
                leakageEventStartDateEntry.SetBindingsFor("OverflowEventStartDate");
                content.Children.Add(leakageEventStartDateEntry);
            }

            //OVERFLOWEventEndDate
            if (UIDeviceRules.IsOverflowEventEndDateWaterSupported(model))
            {
                var leakageEventEndDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventEndDateWater".GetClientResource()
                };
                leakageEventEndDateEntry.SetBindingsFor("OverflowEventEndDate");
                content.Children.Add(leakageEventEndDateEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsOverflowEventStartDateWaterSupported(model)
                || UIDeviceRules.IsOverflowEventEndDateWaterSupported(model);
        }
    }
}
