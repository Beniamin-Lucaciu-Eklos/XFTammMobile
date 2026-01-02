using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.Views.Cards.Gas.Read;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasMetrologicalLogbookResetForCplEcor3Card : TrnCard
    {
        public GasMetrologicalLogbookResetForCplEcor3Card()
            : this(null)
        {
        }

        public GasMetrologicalLogbookResetForCplEcor3Card(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsSigilloMetrologicalLogbookResetCPLEcor3Supported(model))
            {
                content.Children.Add(new GasMetrologicalLogbookResetForCplEcor3ContentView());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsSigilloMetrologicalLogbookResetCPLEcor3Supported(model);
        }
    }
}