using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterSimCard : TrnCard
    {
        public WaterSimCard()
            : this(null)
        {
        }

        public WaterSimCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //PLMNWriteUserControl
            if (UIDeviceRules.IsPLMNSupported(model))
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
            return UIDeviceRules.IsPLMNSupported(model);
        }
    }
}