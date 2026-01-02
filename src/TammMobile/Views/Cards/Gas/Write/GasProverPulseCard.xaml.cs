using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasProverPulseCard : TrnCard
    {
        public GasProverPulseCard()
            : this(null)
        {
        }

        public GasProverPulseCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            var proverPulsesNumberEntry = new TrnValidatedEntry
            {
                Header = "ProverPulsesNumber".GetClientResource(),
                ValidationPath = "ProverPulsesNumber",
            };
            proverPulsesNumberEntry.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "ProverPulsesNumber");
            content.Children.Add(proverPulsesNumberEntry);

            if (UIDeviceRules.IsProverPulseDurationSupported(model))
            {
                var proverPulseDurationEntry = new TrnValidatedEntry
                {
                    Header = "ProverPulseDuration".GetClientResource(),
                    ValidationPath = "ProverPulseDuration",
                };
                proverPulseDurationEntry.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "ProverPulseDuration");
                content.Children.Add(proverPulseDurationEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsProverPulsesNumberSupported(model)
                || UIDeviceRules.IsProverPulseDurationSupported(model);
        }
    }
}