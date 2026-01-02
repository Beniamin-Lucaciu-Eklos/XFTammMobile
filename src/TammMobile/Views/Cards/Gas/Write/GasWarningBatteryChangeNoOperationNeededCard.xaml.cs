using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasWarningBatteryChangeNoOperationNeededCard : TrnCard
    {
        public GasWarningBatteryChangeNoOperationNeededCard()
            : this(null)
        {
        }

        public GasWarningBatteryChangeNoOperationNeededCard(ITMContext context)
        {
            InitializeComponent();

            //if (context is not null)
            //    CreateControls(context);
        }

        /*private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsWarningBatteryChangeSupported(model))
            {
                var totOperationDurationMinutesEntry = new TrnValidatedEntry

                content.Children.Add(totOperationDurationMinutesEntry);              
            }

            if (UIDeviceRules.IsBatteryChangeSecondaryCapacityOnly(model))
            {
                var batteryCapacityEntry = new TrnValidatedEntry
                {
                    Header = "BatteryCapacity".GetClientResource(),
                    ValidationPath = "BatteryCapacity"
                };
                batteryCapacityEntry.SetBinding(TrnValidatedEntry.TextAsIntProperty, "BatteryCapacity");
                content.Children.Add(batteryCapacityEntry);
            }
        }*/

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsWarningBatteryChangeNoOperationNeededSupported(model); ;
        }

    }
}