using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterBurstDiagnosticCard : TrnCard
    {
        public WaterBurstDiagnosticCard()
            : this(null)
        {
        }

        public WaterBurstDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //BurstEventStartDate
            if (UIDeviceRules.IsBurstEventStartDateWaterSupported(model))
            {
                var leakageEventStartDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventStartDateWater".GetClientResource()
                };
                leakageEventStartDateEntry.SetBindingsFor("BurstEventStartDate");
                content.Children.Add(leakageEventStartDateEntry);
            }

            //BurstEventEndDate
            if (UIDeviceRules.IsBurstEventEndDateWaterSupported(model))
            {
                var leakageEventEndDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventEndDateWater".GetClientResource()
                };
                leakageEventEndDateEntry.SetBindingsFor("BurstEventEndDate");
                content.Children.Add(leakageEventEndDateEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBurstEventStartDateWaterSupported(model)
                || UIDeviceRules.IsBurstEventEndDateWaterSupported(model);
        }
    }
}
