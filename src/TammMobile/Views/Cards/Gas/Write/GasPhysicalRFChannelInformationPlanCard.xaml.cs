using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasPhysicalRFChannelInformationPlanCard : TrnCard
    {
        public GasPhysicalRFChannelInformationPlanCard()
            : this(null)
        {
        }

        public GasPhysicalRFChannelInformationPlanCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            var Channel_1aPicker = new TrnValidatedPicker
            {
                Header = "RFChannel".GetClientResource(),
                ValidationPath = "RFChannel"
            };

            Channel_1aPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "RFChannels");
            Channel_1aPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "RFChannel");
            content.Children.Add(Channel_1aPicker);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPM1ChannelSupported(model);
        }
    }
}