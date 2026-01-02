using System;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Devices.Gas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GasAlarmMaskConfigurationForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
            innerCommands.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                if (Cards.Gas.Write.GasAlarmsSettingsCard.Supports(Device.Model))
                {
                    //content.Items.Add(new ImportConfigurationCard());
                    content.Items.Add(new Cards.Gas.Write.GasAlarmsSettingsCard(Context));
                    IsProceedVisible = true;
                }
            }
            catch (Exception ex)
            {
                Context.Logger.WriteError(ex);
                throw;
            }
        }
    }
}