using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Write
{
    public partial class WaterLoraCommunicationSetupCard : TrnCard
    {
        public WaterLoraCommunicationSetupCard()
            : this(null)
        {
        }

        public WaterLoraCommunicationSetupCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsLoraRadioSignalSupported(model))
            {
                var loraRadioSwitch = new TrnValidatedSwitch
                {
                    Header = "LoRaRadioModuleEnabled".GetClientResource(),
                    ValidationPath = "LoRaRadioModuleEnabled"
                };
                loraRadioSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "LoRaRadioModuleEnabled");
                content.Children.Add(loraRadioSwitch);
            }

            if (UIDeviceRules.IsLoraSpreadingFactorSupported(model))
            {
                var spreadingSwitch = new TrnValidatedSwitch
                {
                    Header = "LoRaSpreadingFactorEnabled".GetClientResource(),
                    ValidationPath = "LoRaSpreadingFactorEnabled"
                };
                spreadingSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "LoRaSpreadingFactorEnabled");
                content.Children.Add(spreadingSwitch);
            }

            if (UIDeviceRules.IsLoraHourlyDataTransmissionSupported(model))
            {
                var hourlyTransmissionSwitch = new TrnValidatedSwitch
                {
                    Header = "LoRaHourlyDataTransmissionEnabled".GetClientResource(),
                    ValidationPath = "LoRaHourlyDataTransmissionEnabled"
                };
                hourlyTransmissionSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "LoRaHourlyDataTransmissionEnabled");
                content.Children.Add(hourlyTransmissionSwitch);
            }

            if (UIDeviceRules.IsLoraDailyTransmissionsSupported(model))
            {
                var dailyTransmissionGroup = new TrnValidatedRadioButtonGroup
                {
                    Header = "LoRaDailyTransmissions".GetClientResource(),
                    ValidationPath = "SelectedLoRaDailyTransmissionsMode"
                };
                dailyTransmissionGroup.SetBinding(TrnValidatedRadioButtonGroup.ItemsSourceProperty, "LoRaDailyTransmissionModes");
                content.Children.Add(dailyTransmissionGroup);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsLoraRadioSignalSupported(model)
                || UIDeviceRules.IsLoraSpreadingFactorSupported(model)
                || UIDeviceRules.IsLoraHourlyDataTransmissionSupported(model)
                || UIDeviceRules.IsLoraDailyTransmissionsSupported(model);
        }
    }
}