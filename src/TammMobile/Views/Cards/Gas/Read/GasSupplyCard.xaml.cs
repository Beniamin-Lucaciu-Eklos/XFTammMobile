using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasSupplyCard : TrnCard
    {
        public GasSupplyCard()
        {
            InitializeComponent();
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            content.Children.Clear();
            if (BindingContext is not null)
            {
                //Missing if supported

                //SupplyOutputStateRead
                var supplyOutputStateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "SupplyOutputState".GetClientResource()
                };
                supplyOutputStateRead.SetBinding(TrnEntry.TextProperty, "ValveOutputState");
                content.Children.Add(supplyOutputStateRead);

                //SupplyControlStateRead
                var supplyControlStateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "SupplyControlState".GetClientResource()
                };
                supplyControlStateRead.SetBinding(TrnEntry.TextProperty, "ValveControlState");
                content.Children.Add(supplyControlStateRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            //return model.Supports(UIModelParam.SupplyState) //IsSupplyOutputStateSupported
            //    || model.Supports(UIModelParam.SupplyRemoteControl); //IsSupplyControlStateSupported

            return false;
        }
    }
}