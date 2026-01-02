using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterDiagnosticsResetCard : TrnCard
    {
        public WaterDiagnosticsResetCard()
            : this(null)
        {
        }

        public WaterDiagnosticsResetCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsCurrentDiagnosticsResetSupported(model))
            {
                var resetCurrentDiagnostic = new TrnSwitch
                {
                    Header = "CurrentDiagnostics".GetClientResource()
                };
                resetCurrentDiagnostic.SetBinding(TrnSwitch.IsToggledProperty, "IsCurrentDiagnosticsToBeReset");
                content.Children.Add(resetCurrentDiagnostic);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsCurrentDiagnosticsResetSupported(model);
        }
    }
}