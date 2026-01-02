using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterWMBusCommunicationSetupCard : TrnCard
    {
        public WaterWMBusCommunicationSetupCard()
            : this(null)
        {
        }

        public WaterWMBusCommunicationSetupCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsWMBusRadioModuleSupported(model))
            {
                var wmBusRadioModulSwitch = new TrnValidatedSwitch
                {
                    Header = "WMBusRadioModuleEnabled".GetClientResource(),
                    ValidationPath = "WMBusRadioModuleEnabled"
                };
                wmBusRadioModulSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "WMBusRadioModuleEnabled");
                content.Children.Add(wmBusRadioModulSwitch);
            }

            if (UIDeviceRules.IsWMBusTransmissionSetupSupported(model))
            {
                var wmBusMonthsCheckboxes = new TrnValidatedCheckboxGroup()
                {
                    Header = "WMBusMonthsOfTransmission".GetClientResource(),
                    ValidationPath = "WMBusMonthsOfTransmission"
                };
                wmBusMonthsCheckboxes.SetBinding(TrnValidatedCheckboxGroup.ItemsSourceProperty, "WMBusMonthsOfTransmission");
                content.Children.Add(wmBusMonthsCheckboxes);

                var wmBusDaysCheckboxes = new TrnValidatedCheckboxGroup()
                {
                    Header = "WMBusDaysOfTransmission".GetClientResource(),
                    ValidationPath = "WMBusDaysOfTransmission"
                };
                wmBusDaysCheckboxes.SetBinding(TrnValidatedCheckboxGroup.ItemsSourceProperty, "WMBusDaysOfTransmission");
                content.Children.Add(wmBusDaysCheckboxes);

                var wmBusTransmissionIntervalEntry = new TrnValidatedEntry()
                {
                    Header = "WMBusTransmissionInterval".GetClientResource(),
                    ValidationPath = "WMBusTransmissionInterval"
                };
                wmBusTransmissionIntervalEntry.SetBinding(TrnValidatedEntry.TextProperty, "WMBusTransmissionInterval");
                content.Children.Add(wmBusTransmissionIntervalEntry);

                var wmBusTransmissionStartHourEntry = new TrnValidatedNullableTimePicker()
                {
                    Header = "WMBusTransmissionStartHour".GetClientResource(),
                    ValidationPath = "WMBusTransmissionStartHour",
                    TimeFormat = "HH"
                };
                wmBusTransmissionStartHourEntry.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "WMBusTransmissionStartHour");
                content.Children.Add(wmBusTransmissionStartHourEntry);
                  
                var wmBusTransmissionEndHourEntry = new TrnValidatedNullableTimePicker()
                {
                    Header = "WMBusTransmissionEndHour".GetClientResource(),
                    ValidationPath = "WMBusTransmissionEndHour",
                    TimeFormat = "HH"
                };
                wmBusTransmissionEndHourEntry.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "WMBusTransmissionEndHour");
                content.Children.Add(wmBusTransmissionEndHourEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsWMBusRadioModuleSupported(model)
                || UIDeviceRules.IsWMBusTransmissionSetupSupported(model);
        }
    }
}