using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasSimCard : TrnCard
    {
        private ViewInfo Info { get; set; }

        public GasSimCard()
            : this(null, null)
        {
        }

        public GasSimCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        //Prova di profilazione
        public GasSimCard(ITMContext context, ViewInfo info)
        {
            Info = info;

            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //SimICCIDWriteUserControl
            if (UIDeviceRules.IsSimICCIDSupported(model) && UIDeviceRules.IsSimOnChipSupported(model))
            {
                content.FillWithSwitchAndEntry("SimOnChip".GetClientResource(), "IsSimOnChip",
                    "SimICCID", "SimICCID".GetClientResource(), "IsSimOnChipSupported", 20, true);
            }

            //SimTelephoneNumberWriteUserControl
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
                    MaxLength = 4,
                    //Task 71733: assign Info.AuthorizationCode to AuthorizationCode
                };
                simPin.SetBinding(TrnValidatedEntry.TextProperty, "SimPinValue");
                content.Children.Add(simPin);
            }

            //PLMNWriteUserControl
            if (UIDeviceRules.IsPLMNSupported(model)
                || UIDeviceRules.IsPLMNUniTS12OrLatestSupported(model))
            {
                var plmn = new TrnValidatedEntry
                {
                    Header = "PLMN".GetClientResource(),
                    ValidationPath = "PLMN"
                };
                plmn.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "PLMN");
                content.Children.Add(plmn);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsSimOnChipSupported(model)
                || UIDeviceRules.IsSimICCIDSupported(model)
                || UIDeviceRules.IsSimTelephoneSupported(model)
                || UIDeviceRules.IsPinSupported(model)
                || UIDeviceRules.IsPLMNSupported(model)
                || UIDeviceRules.IsPLMNUniTS12OrLatestSupported(model);
        }
    }
}