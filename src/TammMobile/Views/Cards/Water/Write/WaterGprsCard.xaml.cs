using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterGprsCard : TrnCard
    {
        public WaterGprsCard()
            : this(null)
        {
        }

        public WaterGprsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //ApnWriteUserControl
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
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsAPNSupported(model);
        }
    }
}