using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasPhysicalChannelInformationPlanCard : TrnCard
    {
        public GasPhysicalChannelInformationPlanCard()
            : this(null)
        {
        }

        public GasPhysicalChannelInformationPlanCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            //PhysicalChannelInformationPlanWriteUserControl
            var Channel_1aPicker = new TrnValidatedPicker
            {
                Header = "Channel_1a".GetClientResource(),
                ValidationPath = "Channel_1a"
            };
            Channel_1aPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Channel_1aEntries");
            Channel_1aPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "Channel_1a");
            content.Children.Add(Channel_1aPicker);

            var Channel_1bPicker = new TrnValidatedPicker
            {
                Header = "Channel_1b".GetClientResource(),
                ValidationPath = "Channel_1b"
            };
            Channel_1bPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Channel_1bEntries");
            Channel_1bPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "Channel_1b");
            content.Children.Add(Channel_1bPicker);

            var Channel_2aPicker = new TrnValidatedPicker
            {
                Header = "Channel_2a".GetClientResource(),
                ValidationPath = "Channel_2a"
            };
            Channel_2aPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Channel_2aEntries");
            Channel_2aPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "Channel_2a");
            content.Children.Add(Channel_2aPicker);

            var Channel_2bPicker = new TrnValidatedPicker
            {
                Header = "Channel_2b".GetClientResource(),
                ValidationPath = "Channel_2b"
            };
            Channel_2bPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Channel_2bEntries");
            Channel_2bPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "Channel_2b");
            content.Children.Add(Channel_2bPicker);

            var Channel_3aPicker = new TrnValidatedPicker
            {
                Header = "Channel_3a".GetClientResource(),
                ValidationPath = "Channel_3a"
            };
            Channel_3aPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Channel_3aEntries");
            Channel_3aPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "Channel_3a");
            content.Children.Add(Channel_3aPicker);

            var Channel_3bPicker = new TrnValidatedPicker
            {
                Header = "Channel_3b".GetClientResource(),
                ValidationPath = "Channel_3b"
            };
            Channel_3bPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Channel_3bEntries");
            Channel_3bPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "Channel_3b");
            content.Children.Add(Channel_3bPicker);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPhysicalChannelInformationPlanSupported(model);
        }
    }
}