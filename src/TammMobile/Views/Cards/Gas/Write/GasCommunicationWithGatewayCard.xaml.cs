using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasCommunicationWithGatewayCard : TrnCard
    {
        public GasCommunicationWithGatewayCard()
            : this(null)
        {
        }

        public GasCommunicationWithGatewayCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //EnableRadioModuleWriteUserControl
            if (UIDeviceRules.IsRadioModuleSupported(model))
            {
                var enableRadioModule = new TrnValidatedSwitch
                {
                    Header = "EnableRadioModule".GetClientResource(),
                    ValidationPath = "PM1RFMode",
                };
                enableRadioModule.SetBinding(TrnValidatedSwitch.IsToggledProperty, "PM1RFMode");
                content.Children.Add(enableRadioModule);
            }

            //Affiliazione con concentratore
            if (UIDeviceRules.IsRadioModuleMetersitSupported(model))
            {
                var enableAffiliated = new TrnValidatedSwitch
                {
                    Header = "PM1Affiliation".GetClientResource(),
                    ValidationPath = "PM1IsAffiliated",
                };
                enableAffiliated.SetBinding(TrnValidatedSwitch.IsToggledProperty, "PM1IsAffiliated");
                content.Children.Add(enableAffiliated);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsRadioModuleSupported(model) ||
                   UIDeviceRules.IsRadioModuleMetersitSupported(model);
        }
    }
}