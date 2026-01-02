using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterReadClockCard : TrnCard
    {
        public WaterReadClockCard()
            : this(null)
        {
        }

        public WaterReadClockCard(ITMContext context)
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

            //GMT Offset
            if (UIDeviceRules.IsGmtOffsetSupported(model))
            {
                var gmtOffsetRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "GmtOffset".GetClientResource()
                };
                gmtOffsetRead.SetBindingsFor("GmtOffset");
                content.Children.Add(gmtOffsetRead);
            }

            if (UIDeviceRules.IsDstOffsetSupported(model))
            {
                var dstRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DstOffset".GetClientResource()
                };
                dstRead.SetBindingsFor("DstOffset");
                content.Children.Add(dstRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsClockDateTimeSupported(model)
                || UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model)
                || UIDeviceRules.IsTimeZoneSupported(model)
                || UIDeviceRules.IsGmtOffsetSupported(model)
                || UIDeviceRules.IsDstOffsetSupported(model);
        }
    }
}
