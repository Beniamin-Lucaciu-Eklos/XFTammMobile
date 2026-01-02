using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Views.Devices.Gas.WakeUp;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasPushSchedulerOnClosedValveCard : TrnCard
    {
        public GasPushSchedulerOnClosedValveCard()
             : this(null)
        {
        }

        public GasPushSchedulerOnClosedValveCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsPushSchedulerOnClosedValveSupported(model))
            {
                GasUnitsPushSchedulerStrategiesView unitsPushSchedulerStrategies = new GasUnitsPushSchedulerStrategiesView();
                unitsPushSchedulerStrategies.SetBinding(GasUnitsPushSchedulerStrategiesView.BindingContextProperty, "SettingsOnClosedValveSchedulerStrategies");
                content.Children.Add(unitsPushSchedulerStrategies);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPushSchedulerOnClosedValveSupported(model);
        }
    }
}