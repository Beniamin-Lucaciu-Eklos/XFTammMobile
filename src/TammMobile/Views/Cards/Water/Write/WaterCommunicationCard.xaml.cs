using System.Linq;
using System.Net.Sockets;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterCommunicationCard : TrnCard
    {
        public WaterCommunicationCard()
            : this(null)
        {
        }

        public WaterCommunicationCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsClient1Supported(model))
            {
                TrnValidatedEntry ipAddressEntry = new TrnValidatedEntry
                {
                    Header = "IPAddress".GetClientResource(),
                    ValidationPath = "IPAddress"
                };
                ipAddressEntry.SetBinding(TrnValidatedEntry.TextProperty, "IPAddress", BindingMode.TwoWay);
                content.Children.Add(ipAddressEntry);

                TrnValidatedEntry portEntry = new TrnValidatedEntry
                {
                    Header = "Port".GetClientResource(),
                    ValidationPath = "Port"
                };
                portEntry.SetBinding(TrnValidatedEntry.TextProperty, "Port", BindingMode.TwoWay);
                content.Children.Add(portEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsClient1Supported(model);
        }
    }
}