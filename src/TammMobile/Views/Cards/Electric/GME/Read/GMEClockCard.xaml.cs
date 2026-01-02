using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMEClockCard : TrnCard
    {
        public GMEClockCard()
            : this(null)
        {
        }

        public GMEClockCard(ITMContext context)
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
                var clockRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DateAndTime".GetClientResource()
                };
                clockRead.SetBindingsFor("LocalDateTime");
                content.Children.Add(clockRead);
            }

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
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsClockDateTimeSupported(model)
                || UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model)
                || UIDeviceRules.IsTimeZoneSupported(model);
        }
    }
}
