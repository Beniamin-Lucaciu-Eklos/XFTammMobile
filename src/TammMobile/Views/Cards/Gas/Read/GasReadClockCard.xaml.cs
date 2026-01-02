using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasReadClockCard : TrnCard
    {
        public GasReadClockCard()
            : this(null)
        {
        }

        public GasReadClockCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //ClockRead
            if (UIDeviceRules.IsClockDateTimeSupported(model))
            {
                var clockRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DateAndTime".GetClientResource()
                };
                clockRead.SetBindingsFor("LocalDateTime");
                content.Children.Add(clockRead);
            }

            //DaylightSavingsEnabled
            if (UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model))
            {
                var daylightSavingsEnabled = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DaylightSavings".GetClientResource()
                };
                daylightSavingsEnabled.SetBindingsFor("DaylightSavingsEnabled");
                content.Children.Add(daylightSavingsEnabled);
            }

            //TimeZoneRead
            if (UIDeviceRules.IsTimeZoneSupported(model))
            {
                var timeZoneRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "TimeZone".GetClientResource()
                };
                timeZoneRead.SetBindingsFor("TimeZone");
                content.Children.Add(timeZoneRead);
            }

            //StartOfConventionalGasDay
            if (UIDeviceRules.IsStartOfConventionalGasDaySupported(model))
            {
                var startOfConventionalGasDay = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "StartOfConventionalGasDay".GetClientResource()
                };
                startOfConventionalGasDay.SetBindingsFor("StartOfConventionalGasDay");
                content.Children.Add(startOfConventionalGasDay);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsClockDateTimeSupported(model)
                || UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model)
                || UIDeviceRules.IsTimeZoneSupported(model)
                || UIDeviceRules.IsStartOfConventionalGasDaySupported(model);
        }
    }
}
