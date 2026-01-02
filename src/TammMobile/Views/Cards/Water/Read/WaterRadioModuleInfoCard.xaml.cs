using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterRadioModuleInfoCard : TrnCard
    {
        public WaterRadioModuleInfoCard()
            : this(null)
        {
        }

        public WaterRadioModuleInfoCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsLoRaRssiSupported(model))
            {
                var rssiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "LoRaRssi".GetClientResource()
                };
                rssiEntry.SetBindingsFor("LoRaRssi");
                content.Children.Add(rssiEntry);
            }

            if (UIDeviceRules.IsLoRaSpreadingFactorInfoSupported(model))
            {
                var spreadingFactorEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "LoRaSpreadingFactor".GetClientResource()
                };
                spreadingFactorEntry.SetBindingsFor("LoRaSpreadingFactor");
                content.Children.Add(spreadingFactorEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsLoRaRssiSupported(model)
               || UIDeviceRules.IsLoRaSpreadingFactorInfoSupported(model);
        }
    }
}
