using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterBackflowDiagnosticCard : TrnCard
    {
        public WaterBackflowDiagnosticCard()
            : this(null)
        {
        }

        public WaterBackflowDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //InverseFluxEventStartDate
            if (UIDeviceRules.IsInverseFluxEventStartDateWaterSupported(model))
            {
                var inverseFluxEventStartDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventStartDateWater".GetClientResource()
                };
                inverseFluxEventStartDateEntry.SetBindingsFor("InverseFluxEventStartDate");
                content.Children.Add(inverseFluxEventStartDateEntry);
            }

            //InverseFluxEventEndDate
            if (UIDeviceRules.IsInverseFluxEventEndDateWaterSupported(model))
            {
                var inverseFluxEventEndDateEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_EventEndDateWater".GetClientResource()
                };
                inverseFluxEventEndDateEntry.SetBindingsFor("InverseFluxEventEndDate");
                content.Children.Add(inverseFluxEventEndDateEntry);
            }

            //InverseFluxThreshlod
            if (UIDeviceRules.IsInverseFluxThresholdWaterSupported(model))
            {
                var inverseFluxThreshlodEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_Threshold".GetClientResource()
                };
                inverseFluxThreshlodEntry.SetBindingsFor("InverseFluxThreshlod");
                content.Children.Add(inverseFluxThreshlodEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsInverseFluxEventStartDateWaterSupported(model)
                || UIDeviceRules.IsInverseFluxEventEndDateWaterSupported(model)
                || UIDeviceRules.IsInverseFluxThresholdWaterSupported(model);
        }
    }
}
