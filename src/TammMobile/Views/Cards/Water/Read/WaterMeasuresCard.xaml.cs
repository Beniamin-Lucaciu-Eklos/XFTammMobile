using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterMeasuresCard : TrnCard
    {
        public WaterMeasuresCard()
            : this(null)
        {
        }

        public WaterMeasuresCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //InstantaneousFlowWater
            if (UIDeviceRules.IsInstantaneousFlowWaterSupported(model))
            {
                var instantaneousFlowWaterEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "InstantaneousFlowWater".GetClientResource()
                };
                instantaneousFlowWaterEntry.SetBindingsFor("InstantaneousFlowWater");
                content.Children.Add(instantaneousFlowWaterEntry);
            }

            //AirTemperature
            if (UIDeviceRules.IsAirTemperatureSupported(model))
            {
                var airTemperatureEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "AirTemperature".GetClientResource()
                };
                airTemperatureEntry.SetBindingsFor("AirTemperature");
                content.Children.Add(airTemperatureEntry);
            }

            //WaterTemperature
            if (UIDeviceRules.IsWaterTemperatureSupported(model))
            {
                var waterTemperatureEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "WaterTemperature".GetClientResource()
                };
                waterTemperatureEntry.SetBindingsFor("WaterTemperature");
                content.Children.Add(waterTemperatureEntry);
            }

            //IstantaneousTotalizerWater
            if (UIDeviceRules.IsIstantaneousTotalizerWaterSupported(model))
            {
                var istantaneousTotalizerWaterEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "IstantaneousTotalizerWater".GetClientResource()
                };
                istantaneousTotalizerWaterEntry.SetBindingsFor("IstantaneousTotalizerWater");
                content.Children.Add(istantaneousTotalizerWaterEntry);
            }

            //InverseFlowTotalizerWater
            if (UIDeviceRules.IsInverseFlowTotalizerWaterSupported(model))
            {
                var inverseFlowTotalizerWaterEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "InverseFlowTotalizerWater".GetClientResource()
                };
                inverseFlowTotalizerWaterEntry.SetBindingsFor("InverseFlowTotalizerWater");
                content.Children.Add(inverseFlowTotalizerWaterEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsInstantaneousFlowWaterSupported(model)
                || UIDeviceRules.IsAirTemperatureSupported(model)
                || UIDeviceRules.IsWaterTemperatureSupported(model)
                || UIDeviceRules.IsIstantaneousTotalizerWaterSupported(model)
                || UIDeviceRules.IsInverseFlowTotalizerWaterSupported(model);
        }
    }
}
