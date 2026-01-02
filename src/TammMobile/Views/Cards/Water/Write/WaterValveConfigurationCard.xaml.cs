using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterValveConfigurationCard : TrnCard
    {
        public WaterValveConfigurationCard()
            : this(null)
        {
        }

        public WaterValveConfigurationCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //ValveDecalitersLimitWater
            if (UIDeviceRules.IsValveDecalitersLimitWaterSupported(model))
            {
                var valveDecalitersLimitEntry = new TrnValidatedEntry
                {
                    Header = "ValveDecalitersLimitWater".GetClientResource(),
                    ValidationPath = "ValveDecalitersLimit"
                };
                valveDecalitersLimitEntry.SetBinding(TrnValidatedEntry.TextAsIntProperty, "ValveDecalitersLimit");
                content.Children.Add(valveDecalitersLimitEntry);
            }

            //ValveRemainingDaysLimitWater
            if (UIDeviceRules.IsValveRemainingDaysLimitWaterSupported(model))
            {
                var valveRemainingDaysLimitEntry = new TrnValidatedEntry
                {
                    Header = "ValveRemainingDaysLimitWater".GetClientResource(),
                    ValidationPath = "ValveRemainingDaysLimit"
                };
                valveRemainingDaysLimitEntry.SetBinding(TrnValidatedEntry.TextAsIntProperty, "ValveRemainingDaysLimit");
                content.Children.Add(valveRemainingDaysLimitEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsValveDecalitersLimitWaterSupported(model)
                || UIDeviceRules.IsValveRemainingDaysLimitWaterSupported(model);
        }
    }
}