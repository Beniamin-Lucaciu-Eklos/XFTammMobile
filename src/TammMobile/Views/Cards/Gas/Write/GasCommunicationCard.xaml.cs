using System.Linq;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasCommunicationCard : TrnCard
    {
        public GasCommunicationCard()
            : this(null)
        {
        }

        public GasCommunicationCard(ITMContext context)
            : this(context, false)
        {
        }

        public GasCommunicationCard(ITMContext context, bool isCommunicationManagement)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context, isCommunicationManagement);
        }

        private void CreateControls(ITMContext context, bool isCommunicationManagement)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //HostAddressWriteUserControl
            if (UIDeviceRules.IsHostAddressSupported(model))
            {
                StackLayout hostAddress = new StackLayout();
                hostAddress.SetBinding(StackLayout.BindingContextProperty, "HostAddress");
                hostAddress.SetDynamicResource(StackLayout.SpacingProperty, Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Margins.DefaultItemSpacingKey);

                var trnIPAddress = new TrnValidatedEntry
                {
                    Header = "IPAddress".GetClientResource(),
                    ValidationPath = "IPAddress",
                };
                trnIPAddress.SetBinding(TrnValidatedEntry.TextProperty, "IPAddress");
                hostAddress.Children.Add(trnIPAddress);

                var trnPort = new TrnValidatedEntry
                {
                    Header = "Port".GetClientResource(),
                    ValidationPath = "Port",
                    MaxLength = 5
                };
                trnPort.SetBinding(TrnValidatedEntry.TextAsIntProperty, new Binding("Port", mode: BindingMode.TwoWay));
                hostAddress.Children.Add(trnPort);

                content.Children.Add(hostAddress);
            }

            if (UIDeviceRules.IsClient1Supported(model))
            {
                var lblClient1 = new Label
                {
                    Text = "Client1References".GetClientResource(),
                    Style = (Style)Application.Current.Resources["FormLabelStyle"],
                };
                content.Children.Add(lblClient1);

                var client1 = CreateClientItemWrite("ClientItem1");
                content.Children.Add(client1);
            }

            if (UIDeviceRules.IsClient2Supported(model))
            {
                var lblClient2 = new Label
                {
                    Text = "Client2References".GetClientResource(),
                    Style = (Style)Application.Current.Resources["FormLabelStyle"],
                };
                content.Children.Add(lblClient2);

                var client2 = CreateClientItemWrite("ClientItem2");
                content.Children.Add(client2);
            }

            if (isCommunicationManagement && UIDeviceRules.IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(model))
            {
                var communicationPriorityPicker = new TrnValidatedPicker
                {
                    Header = "General_CommunicationPriority".GetClientResource(),
                    ValidationPath = "SelectedCommunicationPriority"
                };
                communicationPriorityPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "CommunicationPriorities");
                communicationPriorityPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedCommunicationPriority");
                content.Children.Add(communicationPriorityPicker);
            }
        }

        private StackLayout CreateClientItemWrite(string parentClientBindPath)
        {
            var stckClient = new StackLayout();
            stckClient.SetBinding(StackLayout.BindingContextProperty, parentClientBindPath);

            TrnValidatedPicker communicationTypePicker = new TrnValidatedPicker
            {
                Header = "CommunicationType".GetClientResource(),
                ValidationPath = "SelectedCommunicationType"
            };
            communicationTypePicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "CommunicationTypes");
            communicationTypePicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedCommunicationType");
            stckClient.Children.Add(communicationTypePicker);

            TrnValidatedEntry ipAddressEntry = new TrnValidatedEntry
            {
                Header = "IPAddress".GetClientResource(),
                ValidationPath = "IPAddress"
            };
            ipAddressEntry.SetBinding(TrnValidatedEntry.IsVisibleProperty, "ShowGprsView");
            ipAddressEntry.SetBinding(TrnValidatedEntry.TextProperty, "IPAddress", BindingMode.TwoWay);
            stckClient.Children.Add(ipAddressEntry);

            TrnValidatedEntry portEntry = new TrnValidatedEntry
            {
                Header = "Port".GetClientResource(),
                ValidationPath = "Port"
            };
            portEntry.SetBinding(TrnValidatedEntry.IsVisibleProperty, "ShowGprsView");
            portEntry.SetBinding(TrnValidatedEntry.TextProperty, "Port", BindingMode.TwoWay);
            stckClient.Children.Add(portEntry);

            TrnValidatedEntry telephoneEntry = new TrnValidatedEntry
            {
                Header = "RifTelefonico".GetClientResource(),
                ValidationPath = "Telephone"
            };
            telephoneEntry.SetBinding(TrnValidatedEntry.IsVisibleProperty, "ShowGsmView");
            telephoneEntry.SetBinding(TrnValidatedEntry.TextProperty, "Telephone");
            stckClient.Children.Add(telephoneEntry);

            return stckClient;
        }

        public static bool Supports(IDeviceModel model)
        {
            return Supports(model, false);
        }

        public static bool Supports(IDeviceModel model, bool isCommunicationManagement)
        {
            bool isClient1Supported = UIDeviceRules.IsClient1Supported(model);
            bool isClient2Supported = UIDeviceRules.IsClient2Supported(model);

            return UIDeviceRules.IsHostAddressSupported(model)
                 || isClient1Supported
                 || isClient2Supported
                 || isCommunicationManagement && UIDeviceRules.IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(model);
        }
    }
}