using System;
using TammMobile.Core.Devices;
using viewsForWriting = TammMobile.Views.Cards.Gas.Write;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasClockSynchronizationPage : DeviceContentPage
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
            base.OnCreateControls();

            IsProceedVisible = false;

            IDeviceModel model = Device.Model;

            //content.Items.Add(new ImportConfigurationCard());

            //if (ucReading.ClockCard.Supports(model))
            content.Items.Add(new viewsForWriting.GasClockCard());
            IsProceedVisible = true;
        }
    }
}