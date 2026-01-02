using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME
{
    public partial class GMEGprsCard : TrnCard
    {
        public GMEGprsCard()
            : this(null)
        {
        }

        public GMEGprsCard(ITMContext context)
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
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsAPNSupported(model)
                || UIDeviceRules.IsApnUserNameSupported(model)
                || UIDeviceRules.IsApnPasswordSupported(model);
        }
    }
}