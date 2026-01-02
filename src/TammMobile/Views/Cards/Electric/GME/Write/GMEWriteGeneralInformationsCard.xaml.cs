using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME.Write
{
    public partial class GMEWriteGeneralInformationsCard : TrnCard
    {
        public GMEWriteGeneralInformationsCard()
            : this(null)
        {
        }

        public GMEWriteGeneralInformationsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsClockDateTimeSupported(model))
            {
                var clock = new TrnValidatedEntry
                {
                    Header = "DateAndTime".GetClientResource(),
                    ValidationPath = "ClockSynchronization",
                    IsEditable = false
                };
                clock.SetBinding(TrnValidatedEntry.TextProperty, "ClockSynchronization");
                content.Children.Add(clock);
            }

            if (UIDeviceRules.IsTimeZoneSupported(model))
            {
                var timeZone = new TrnValidatedPicker()
                {
                    Header = "TimeZone".GetClientResource(),
                    ValidationPath = "TimeZone"
                };
                timeZone.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "TimeZones");
                timeZone.SetBinding(TrnValidatedPicker.SelectedItemProperty, "TimeZone");
                content.Children.Add(timeZone);
            }

            if (UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model))
            {
                var daylightSavingsEnabled = new TrnValidatedSwitch
                {
                    Header = "DaylightSavingsEnabled".GetClientResource(),
                    ValidationPath = "DaylightSavingsEnabled"
                };
                daylightSavingsEnabled.SetBinding(TrnValidatedSwitch.IsToggledProperty, "DaylightSavingsEnabled");
                daylightSavingsEnabled.SetBinding(TrnValidatedSwitch.IsEnabledProperty, "SupportsDaylightSavingTime");
                content.Children.Add(daylightSavingsEnabled);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsClockDateTimeSupported(model)
                || UIDeviceRules.IsTimeZoneSupported(model)
                || UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model);
        }
    }
}