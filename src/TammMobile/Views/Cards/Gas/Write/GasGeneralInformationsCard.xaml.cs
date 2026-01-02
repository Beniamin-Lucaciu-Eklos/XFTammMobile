using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasGeneralInformationsCard : TrnCard
    {
        public GasGeneralInformationsCard()
            : this(null)
        {
        }

        public GasGeneralInformationsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //PDRWriteUserControl          
            if (UIDeviceRules.IsPDRSupported(model))
            {
                string header;
                if (model.Kind != DeviceModelKind.FiorentiniSsmIcon250Lte)
                    header = "PDR".GetClientResource();
                else
                    header = "UserCode".GetClientResource();

                var pdr = new TrnValidatedEntry
                {
                    Header = header,
                    ValidationPath = "SupplyPointCode"
                };
                pdr.SetBinding(TrnValidatedEntry.TextProperty, "SupplyPointCode");
                content.Children.Add(pdr);
            }

            if (UIDeviceRules.IsAssociatedMeterSerialNumberSupported(model))
            {
                var amsn = new TrnValidatedEntry
                {
                    Header = "MatricolaContatoreAssociato".GetClientResource(),
                    ValidationPath = "AssociatedMeterSerialNumber"
                };
                amsn.SetBinding(TrnValidatedEntry.TextProperty, "AssociatedMeterSerialNumber");
                content.Children.Add(amsn);
            }

            //DiscoDLMSWriteControl
            if (UIDeviceRules.IsDiscoDLMSSupported(model)
                || UIDeviceRules.IsDiscoCTRSupported(model))
            {
                var disco = new TrnValidatedEntry
                {
                    Header = "Disco".GetClientResource(),
                    ValidationPath = "Disco"
                };
                disco.SetBinding(TrnValidatedEntry.TextProperty, "Disco");
                EventToCommandBehavior lostFocusEventToCommand = new EventToCommandBehavior { EventName = "Unfocused" };
                lostFocusEventToCommand.SetBinding(EventToCommandBehavior.CommandProperty, "FormatDiscoCommand");
                disco.AddEventToCommandBehaviorToEntry(lostFocusEventToCommand);
                content.Children.Add(disco);
            }

            //ClockWriteControl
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

            //TimeZoneWriteUserControl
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

            //DaylightSavingsEnabledWriteControl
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

            //StartOfConventionalGasDayWriteUserControl
            if (UIDeviceRules.IsStartOfConventionalGasDaySupported(model))
            {
                var startOfConventionalGasDay = new TrnValidatedPicker()
                {
                    Header = "StartOfConventionalGasDay".GetClientResource(),
                    ValidationPath = "StartOfConventionalGasDay"
                };
                startOfConventionalGasDay.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "StartOfConventionalGasDays");
                startOfConventionalGasDay.SetBinding(TrnValidatedPicker.SelectedItemProperty, "StartOfConventionalGasDay");
                content.Children.Add(startOfConventionalGasDay);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPDRSupported(model)
                || UIDeviceRules.IsDiscoDLMSSupported(model)
                || UIDeviceRules.IsDiscoCTRSupported(model)
                || UIDeviceRules.IsClockDateTimeSupported(model)
                || UIDeviceRules.IsTimeZoneSupported(model)
                || UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model)
                || UIDeviceRules.IsStartOfConventionalGasDaySupported(model);
        }
    }
}