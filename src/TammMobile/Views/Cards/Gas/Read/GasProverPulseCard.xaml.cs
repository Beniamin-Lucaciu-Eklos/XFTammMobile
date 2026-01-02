using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Read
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

            var proverPulsesNumberEntry = new TrnEntry
            {
                IsReadOnly = true,
                Header = "ProverPulsesNumber".GetClientResource()
            };
            proverPulsesNumberEntry.SetBindingsFor("ProverPulsesNumber");
            content.Children.Add(proverPulsesNumberEntry);

            if (UIDeviceRules.IsProverPulseDurationSupported(model))
            {
                var proverPulseDurationEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "ProverPulseDuration".GetClientResource()
                };
                proverPulseDurationEntry.SetBindingsFor("ProverPulseDuration");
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