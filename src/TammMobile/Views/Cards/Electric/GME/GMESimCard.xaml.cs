using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME
{
    public partial class GMESimCard : TrnCard
    {
        public GMESimCard()
            : this(null)
        {
        }

        public GMESimCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //SimICCIDWriteUserControl
            if (UIDeviceRules.IsSimTelephoneSupported(model))
            {
                var entrySimTelephoneNumber = new TrnValidatedEntry
                {
                    Header = "SimTelephoneNumber".GetClientResource(),
                    ValidationPath = "SimTelephoneNumber"
                };
                entrySimTelephoneNumber.SetBinding(TrnValidatedEntry.TextProperty, "SimTelephoneNumber");
                content.Children.Add(entrySimTelephoneNumber);
            }

            //SimPinWriteUserControl
            if (UIDeviceRules.IsPinSupported(model))
            {
                var simPin = new TrnValidatedEntry
                {
                    Header = "PIN".GetClientResource(),
                    ValidationPath = "SimPinValue",
                    MaxLength = 4
                };
                simPin.SetBinding(TrnValidatedEntry.TextProperty, "SimPinValue");
                content.Children.Add(simPin);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsSimTelephoneSupported(model)
                || UIDeviceRules.IsPinSupported(model);
        }
    }
}