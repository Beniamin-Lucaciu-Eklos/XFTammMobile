using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Views.Devices.Gas.WakeUp;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasPushScheduler1Card : TrnCard
    {
        public GasPushScheduler1Card()
             : this(null)
        {
        }

        public GasPushScheduler1Card(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsPushScheduler1Supported(model))
            {
                GasUnitsPushSchedulerStrategiesView unitsPushSchedulerStrategies = new GasUnitsPushSchedulerStrategiesView();
                unitsPushSchedulerStrategies.SetBinding(GasUnitsPushSchedulerStrategiesView.BindingContextProperty, "Settings1SchedulerStrategies");
                content.Children.Add(unitsPushSchedulerStrategies);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPushScheduler1Supported(model);
        }
    }
}