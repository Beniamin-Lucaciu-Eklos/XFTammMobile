using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasLeakageTestSettingsCard : TrnCard
    {
        public GasLeakageTestSettingsCard()
            : this(null)
        {
        }

        public GasLeakageTestSettingsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsLeakageTestDurationSupported(model))
            {
                var leakageTestDuration = new TrnValidatedNullableTimePicker
                {
                    Header = "LeakageTestDuration".GetClientResource(),
                    ValidationPath = "LeakageTestDuration",
                    TimeFormat = "mm:ss",
                };
                leakageTestDuration.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "LeakageTestDuration");
                content.Children.Add(leakageTestDuration);
            }
            else if (UIDeviceRules.IsReadonlyLeakageTestDurationSupported(model))
            {
                var leakageTestDuration = new TrnValidatedNullableTimePicker
                {
                    Header = "LeakageTestDuration".GetClientResource(),
                    ValidationPath = "LeakageTestDuration",
                    TimeFormat = "mm:ss",
                    IsEditable = false,
                };
                leakageTestDuration.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "LeakageTestDuration");
                content.Children.Add(leakageTestDuration);
            }

            if (UIDeviceRules.IsLeakageTestFlowSupported(model))
            {
                var leakageGasFlow = new TrnValidatedEntry
                {
                    Header = "LeakageGasFlow".GetClientResource(),
                    ValidationPath = "LeakageGasFlow",
                    MaxLength = 2
                };
                leakageGasFlow.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "LeakageGasFlow");
                content.Children.Add(leakageGasFlow);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsLeakageTestDurationSupported(model)
                || UIDeviceRules.IsReadonlyLeakageTestDurationSupported(model)
                || UIDeviceRules.IsLeakageTestFlowSupported(model);
        }
    }
}