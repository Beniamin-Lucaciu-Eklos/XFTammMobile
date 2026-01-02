using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterTamperingDiagnosticCard : TrnCard
    {
        public WaterTamperingDiagnosticCard()
            : this(null)
        {
        }

        public WaterTamperingDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //TamperingEventStartDate
            if (UIDeviceRules.IsTamperingEventStartDateWaterSupported(model))
            {
                var tamperingEventStartDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventStartDateWater".GetClientResource()
                };
                tamperingEventStartDateEntry.SetBindingsFor("TamperingEventStartDate");
                content.Children.Add(tamperingEventStartDateEntry);
            }

            //TamperingEventEndDate
            if (UIDeviceRules.IsTamperingEventEndDateWaterSupported(model))
            {
                var tamperingEventEndDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventEndDateWater".GetClientResource()
                };
                tamperingEventEndDateEntry.SetBindingsFor("TamperingEventEndDate");
                content.Children.Add(tamperingEventEndDateEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsTamperingEventStartDateWaterSupported(model)
                || UIDeviceRules.IsTamperingEventEndDateWaterSupported(model);
        }
    }
}
