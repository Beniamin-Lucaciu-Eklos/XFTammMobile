using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterReverseInstallationDiagnosticCard : TrnCard
    {
        public WaterReverseInstallationDiagnosticCard()
            : this(null)
        {
        }

        public WaterReverseInstallationDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //ReverseInstallationEventStartDate
            if (UIDeviceRules.IsReverseInstallationEventStartDateWaterSupported(model))
            {
                var leakageEventStartDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventStartDateWater".GetClientResource()
                };
                leakageEventStartDateEntry.SetBindingsFor("ReverseInstallationEventStartDate");
                content.Children.Add(leakageEventStartDateEntry);
            }

            //ReverseInstallationEventEndDate
            if (UIDeviceRules.IsReverseInstallationEventEndDateWaterSupported(model))
            {
                var leakageEventEndDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventEndDateWater".GetClientResource()
                };
                leakageEventEndDateEntry.SetBindingsFor("ReverseInstallationEventEndDate");
                content.Children.Add(leakageEventEndDateEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsReverseInstallationEventStartDateWaterSupported(model)
                || UIDeviceRules.IsReverseInstallationEventEndDateWaterSupported(model);
        }
    }
}
