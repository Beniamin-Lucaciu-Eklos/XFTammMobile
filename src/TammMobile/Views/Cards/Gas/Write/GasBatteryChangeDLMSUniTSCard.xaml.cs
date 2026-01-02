using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasBatteryChangeDLMSUniTSCard : TrnCard
    {
        public GasBatteryChangeDLMSUniTSCard()
            : this(null)
        {
        }

        public GasBatteryChangeDLMSUniTSCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsBatteryChangeDlmsUniTSMessageSupported(model))
            {
                var lblBtChangeText1 = new Label
                {
                    Text = "BatteryChangeDlmsUniTSMessage".GetClientResource(),
                    Style = (Style)Application.Current.Resources["FormLabelStyle"],
                };
                content.Children.Add(lblBtChangeText1);
            }

            if (UIDeviceRules.IsBattery0ChangeSupported(model) ||
                UIDeviceRules.IsBattery1ChangeSupported(model) ||
                UIDeviceRules.IsBatteryChangeAemEus169Supported(model))
            {
                var batteriesPicker = new TrnValidatedPicker
                {
                    Header = "SelectBattery".GetClientResource(),
                    ValidationPath = "SelectedBattery"
                };
                batteriesPicker.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "Batteries");
                batteriesPicker.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedBattery");
                content.Children.Add(batteriesPicker);
            }

            if (UIDeviceRules.IsBatteryCapacityReadOnlySupported(model))
            {
                var batteryCapacityReadonlyEntry = new TrnEntry
                {
                    Header = "BatteryCapacity".GetClientResource(),
                    IsReadOnly = true,
                };
                batteryCapacityReadonlyEntry.SetBinding(TrnEntry.TextProperty, "BatteryCapacity");
                content.Children.Add(batteryCapacityReadonlyEntry);
            }
            else if (UIDeviceRules.IsBattery0ChangeCapacitySupported(model)
                    || UIDeviceRules.IsBattery1ChangeCapacitySupported(model))
            {
                var batteryCapacityEntry = new TrnValidatedEntry
                {
                    Header = "BatteryCapacity".GetClientResource(),
                    ValidationPath = "BatteryCapacity"

                };
                batteryCapacityEntry.SetBinding(TrnValidatedEntry.TextAsIntProperty, "BatteryCapacity");
                content.Children.Add(batteryCapacityEntry);
            }

            if (UIDeviceRules.IsBatteryChangeDurationMinutesSupported(model))
            {
                var totOperationDurationMinutesEntry = new TrnValidatedEntry
                {
                    Header = "BatteryChangeMaxDuration".GetClientResource(),
                    ValidationPath = "TotOperationDurationMinutes"
                };
                totOperationDurationMinutesEntry.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "TotOperationDurationMinutes");
                totOperationDurationMinutesEntry.SetValue(Grid.ColumnProperty, 1);
                content.Children.Add(totOperationDurationMinutesEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeDlmsUniTSMessageSupported(model)
                || UIDeviceRules.IsBattery0ChangeSupported(model)
                || UIDeviceRules.IsBattery1ChangeSupported(model)
                || UIDeviceRules.IsBatteryCapacityReadOnlySupported(model)
                || UIDeviceRules.IsBattery0ChangeCapacitySupported(model)
                || UIDeviceRules.IsBattery1ChangeCapacitySupported(model)
                || UIDeviceRules.IsBatteryChangeDurationMinutesSupported(model)
                || UIDeviceRules.IsBatteryChangeAemEus169Supported(model);
        }
    }
}