using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasBatteriesCard : TrnCard
    {
        public GasBatteriesCard()
            : this(null)
        {
        }

        public GasBatteriesCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //Battery0RemainingUseTimeRead
            if (UIDeviceRules.IsBattery0RemainingUseTimeSupported(model))
            {
                var battery0RemainingUseTimeRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "Batteria0Remaining".GetClientResource()
                };
                battery0RemainingUseTimeRead.SetBindingsFor("Battery0RemainingUseTime");
                //DataContext = "{device:DeviceBinding Battery0RemainingUseTime}"
                //"{Binding Value,Converter ={ StaticResource cnv_SecondsToYearsAndMonthsAndHoursConverter}
                content.Children.Add(battery0RemainingUseTimeRead);
            }

            //Battery0RemainingUsePercentageRead
            if (UIDeviceRules.IsBattery0RemainingUsePercentageSupported(model))
            {
                var Battery0RemainingUsePercentageTime = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "Batteria0Remaining".GetClientResource()
                };
                Battery0RemainingUsePercentageTime.SetBindingsFor("Battery0RemainingUsePercentageTime");
                content.Children.Add(Battery0RemainingUsePercentageTime);
            }

            //Battery1RemainingUseTime
            if (UIDeviceRules.IsBattery1RemainingUseTimeSupported(model))
            {
                var battery1RemainingUseTime = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "Batteria1Remaining".GetClientResource()
                };
                battery1RemainingUseTime.SetBindingsFor("Battery1RemainingUseTime");
                content.Children.Add(battery1RemainingUseTime);
            }

            //Battery1RemainingUsePercentageRead
            if (UIDeviceRules.IsBattery1RemainingUsePercentageSupported(model))
            {
                var Battery1RemainingUsePercentageTime = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "Batteria1Remaining".GetClientResource()
                };
                Battery1RemainingUsePercentageTime.SetBindingsFor("Battery1RemainingUsePercentageTime");
                content.Children.Add(Battery1RemainingUsePercentageTime);
            }

            if (UIDeviceRules.IsBatteryRemainingItronCorusSupported(model))
            {
                var BatteryRemainingItronCorus = new GasBatteryRemainingForItronCorusView
                {
                    //Header = "FirmwareUriHeader".GetClientResource(),
                    TextButton = "BatteriaResiduaRemaining".GetClientResource(),
                };
                BatteryRemainingItronCorus.SetBinding(GasBatteryRemainingForItronCorusView.BatteryRemaingCommandProperty, "BatteryRemaingItronCorusCommand");
                //BatteryRemainingItronCorus.SetBinding(GasBatteryRemainingForItronCorusView.FileNameProperty, "ImageFileName");
                content.Children.Add(BatteryRemainingItronCorus);

            }


            ////BatteryEVCDRemainUseTime
            //var BatteryEVCDRemainUseTime = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "BatteryEVCDRemainUseTime".GetClientResource()
            //};
            ////DataContext="{device:DeviceBinding BatteryEVCDRemainUseTime}"
            ////{Binding Value,Converter ={ StaticResource cnv_SecondsToYearsAndMonthsAndHoursConverter}
            //BatteryEVCDRemainUseTime.SetBinding(TrnEntry.TextProperty, "Value");
            //content.Children.Add(BatteryEVCDRemainUseTime);


            ////BatteryModemRemainUseTime
            //var BatteryModemRemainUseTime = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "BatteryModemRemainUseTime".GetClientResource()
            //};
            ////DataContext="{device:DeviceBinding BatteryModemRemainUseTime}"
            ////{Binding Value,Converter={StaticResource cnv_SecondsToYearsAndMonthsAndHoursConverter}
            //BatteryModemRemainUseTime.SetBinding(TrnEntry.TextProperty, "Value");
            //content.Children.Add(BatteryModemRemainUseTime);


            //BatteryM1CTRRead
            if (UIDeviceRules.IsBatteryM1CTRSupported(model))
            {
                var BatteryM1CTRRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "BatteryModuloMisura".GetClientResource()
                };
                BatteryM1CTRRead.SetBindingsFor("BatteryM1RemainingUseTime");
                content.Children.Add(BatteryM1CTRRead);
            }

            //BatteryM2CTRRead
            if (UIDeviceRules.IsBatteryM2CTRSupported(model))
            {
                var BatteryM2CTRRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "BatteryModuloConversione".GetClientResource()
                };
                BatteryM2CTRRead.SetBindingsFor("BatteryM2RemainingUseTime");
                content.Children.Add(BatteryM2CTRRead);
            }

            //BatteryM3CTRRead
            if (UIDeviceRules.IsBatteryM3CTRSupported(model))
            {
                var BatteryM3CTRRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "BatteryModuloRegistrazione".GetClientResource()
                };
                BatteryM3CTRRead.SetBindingsFor("BatteryM3RemainingUseTime");
                content.Children.Add(BatteryM3CTRRead);
            }

            //BatteryM4CTRRead
            if (UIDeviceRules.IsBatteryM4CTRSupported(model))
            {
                var BatteryM4CTRRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "BatteryModuloComunicazione".GetClientResource()
                };
                BatteryM4CTRRead.SetBindingsFor("BatteryM4RemainingUseTime");
                content.Children.Add(BatteryM4CTRRead);
            }

            ////BatteryStatusForDroneKompactRead
            //var BatteryStatusForDroneKompactRead = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "BatteryPercent".GetClientResource()
            //};
            //BatteryStatusForDroneKompactRead.SetBinding(TrnEntry.TextProperty, "BatteryPercent");
            //content.Children.Add(BatteryStatusForDroneKompactRead);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBattery0RemainingUseTimeSupported(model)
                || UIDeviceRules.IsBattery1RemainingUseTimeSupported(model)
                || UIDeviceRules.IsBatteryM1CTRSupported(model)
                || UIDeviceRules.IsBatteryM2CTRSupported(model)
                || UIDeviceRules.IsBatteryM3CTRSupported(model)
                || UIDeviceRules.IsBatteryRemainingItronCorusSupported(model)
                || UIDeviceRules.IsBatteryM4CTRSupported(model)
                || UIDeviceRules.IsBattery0RemainingUsePercentageSupported(model)
                || UIDeviceRules.IsBattery1RemainingUsePercentageSupported(model);
        }
    }
}