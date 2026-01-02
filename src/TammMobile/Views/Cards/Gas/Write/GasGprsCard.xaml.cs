using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasGprsCard : TrnCard
    {
        public GasGprsCard()
            : this(null)
        {
        }

        public GasGprsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsAPNSupported(model))
            {
                var apn = new TrnValidatedEntry
                {
                    Header = "APN".GetClientResource(),
                    ValidationPath = "APN"
                };
                apn.SetBinding(TrnValidatedEntry.TextProperty, "APN");
                content.Children.Add(apn);
            }

            if (UIDeviceRules.IsApnUserNameSupported(model))
            {
                var apnUserName = new TrnValidatedEntry
                {
                    Header = "General_UserName".GetClientResource(),
                    ValidationPath = "Username"
                };
                apnUserName.SetBinding(TrnValidatedEntry.TextProperty, "Username");
                content.Children.Add(apnUserName);
            }

            if (UIDeviceRules.IsApnPasswordSupported(model))
            {
                var apnPassword = new TrnValidatedEntry
                {
                    Header = "General_Password".GetClientResource(),
                    ValidationPath = "Password"
                };
                apnPassword.SetBinding(TrnValidatedEntry.TextProperty, "Password");
                content.Children.Add(apnPassword);
            }

            if (UIDeviceRules.IsNBIoTModeSupported(model))
            {
                var NBIoTMode = new TrnValidatedPicker()
                {
                    Header = "NBIoTMode".GetClientResource(),
                    ValidationPath = "NBIoTMode"
                };
                NBIoTMode.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "NBIoTModes");
                NBIoTMode.SetBinding(TrnValidatedPicker.SelectedItemProperty, "NBIoTMode");
                content.Children.Add(NBIoTMode);
            }

            if (UIDeviceRules.IsCommunicationModulePairingSupported(model))
            {
                var communicationModuleCurrentPairing = new TrnValidatedPicker()
                {
                    Header = "CommunicationModulePairing".GetClientResource(),
                    ValidationPath = "PairingCommunicationModuleWriting"
                };
                communicationModuleCurrentPairing.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "PairingCommunicationModuleWritingItems");
                communicationModuleCurrentPairing.SetBinding(TrnValidatedPicker.SelectedItemProperty, "PairingCommunicationModuleWriting");
                content.Children.Add(communicationModuleCurrentPairing);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsAPNSupported(model)
                || UIDeviceRules.IsApnUserNameSupported(model)
                || UIDeviceRules.IsApnPasswordSupported(model)
                || UIDeviceRules.IsNBIoTModeSupported(model)
                || UIDeviceRules.IsCommunicationModulePairingSupported(model);
        }
    }
}