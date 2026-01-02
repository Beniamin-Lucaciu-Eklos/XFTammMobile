using System.Linq;
using System.Net.Sockets;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterNBIoTSetupCard : TrnCard
    {
        public WaterNBIoTSetupCard()
            : this(null)
        {
        }

        public WaterNBIoTSetupCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsNBIoTConfigWaterSupported(model))
            {
                var nbiotTransmissionSwitch = new TrnValidatedSwitch
                {
                    Header = "NBIoTCommunicationEnabled".GetClientResource(),
                    ValidationPath = "NBIoTCommunicationEnabled"
                };
                nbiotTransmissionSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "NBIoTCommunicationEnabled");
                content.Children.Add(nbiotTransmissionSwitch);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsNBIoTConfigWaterSupported(model);
        }
    }
}