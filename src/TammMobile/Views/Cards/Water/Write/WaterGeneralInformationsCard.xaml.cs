using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterGeneralInformationsCard : TrnCard
    {
        public WaterGeneralInformationsCard()
            : this(null)
        {
        }

        public WaterGeneralInformationsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //ClockWriteControl
            if (UIDeviceRules.IsClockDateTimeSupported(model))
            {
                var clock = new TrnValidatedEntry
                {
                    Header = "DateAndTime".GetClientResource(),
                    ValidationPath = "ClockSynchronization",
                    IsEditable = false
                };
                clock.SetBinding(TrnValidatedEntry.TextProperty, "ClockSynchronization");
                content.Children.Add(clock);
            }

            //GMT Offset
            if (UIDeviceRules.IsGmtOffsetSupported(model))
            {
                var gmtOffset = new TrnValidatedEntry
                {
                    Header = "GmtOffset".GetClientResource(),
                    ValidationPath = "GmtOffset"
                };
                gmtOffset.SetBinding(TrnValidatedEntry.TextAsIntProperty, "GmtOffset");
                content.Children.Add(gmtOffset);
            }

            if (UIDeviceRules.IsDstOffsetSupported(model))
            {
                var dstRead = new TrnValidatedEntry
                {
                    Header = "DstOffset".GetClientResource(),
                    ValidationPath = "DstOffset"
                };
                dstRead.SetBinding(TrnValidatedEntry.TextAsIntProperty, "DstOffset");
                content.Children.Add(dstRead);
            }

            //LeakageThreshlod
            if (UIDeviceRules.IsLeakageThresholdWaterSupported(model))
            {
                var leakageThreshlodEntry = new TrnValidatedEntry
                {
                    Header = "LeakageThresholdLWater".GetClientResource(),
                    ValidationPath = "LeakageThreshold"
                };
                leakageThreshlodEntry.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "LeakageThreshold");
                content.Children.Add(leakageThreshlodEntry);
            }

            //InverseFluxThreshlod
            if (UIDeviceRules.IsInverseFluxThresholdWaterSupported(model))
            {
                var inverseFluxThreshlodEntry = new TrnValidatedEntry
                {
                    Header = "BackflowThresholdLWater".GetClientResource(),
                    ValidationPath = "InverseFluxThreshold"
                };
                inverseFluxThreshlodEntry.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "InverseFluxThreshold");
                content.Children.Add(inverseFluxThreshlodEntry);
            }

            //FreezingThreshlod
            if (UIDeviceRules.IsFreezingThresholdSupported(model))
            {
                var freezingThreshlodEntry = new TrnValidatedEntry
                {
                    Header = "FreezingThresholdLWater".GetClientResource(),
                    ValidationPath = "FreezingThreshold"
                };
                freezingThreshlodEntry.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "FreezingThreshold");
                content.Children.Add(freezingThreshlodEntry);
            }

            //DisplayDataVisualization
            if (UIDeviceRules.IsDisplayDataVisualizationWaterSupported(model))
            {
                var displayDataVisualizationSwitch = new TrnValidatedSwitch
                {
                    Header = "EnableDisplayDataVisualizationWater".GetClientResource(),
                    ValidationPath = "DisplayDataVisualization"
                };
                displayDataVisualizationSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "DisplayDataVisualization");
                content.Children.Add(displayDataVisualizationSwitch);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsClockDateTimeSupported(model)
                || UIDeviceRules.IsGmtOffsetSupported(model)
                || UIDeviceRules.IsDstOffsetSupported(model)
                || UIDeviceRules.IsLeakageThresholdWaterSupported(model)
                || UIDeviceRules.IsInverseFluxThresholdWaterSupported(model)
                || UIDeviceRules.IsDisplayDataVisualizationWaterSupported(model)
                || UIDeviceRules.IsFreezingThresholdSupported(model);
        }
    }
}