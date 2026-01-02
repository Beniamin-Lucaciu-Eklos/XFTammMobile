using System;
using TammMobile.Core.Devices;
using TammMobile.Views.Cards.Gas.Write;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasFirmwareUpdateForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                IDeviceModel model = Device.Model;

                if (GasUpdateFirmwareCard.Supports(model))
                {
                    content.Items.Add(new GasUpdateFirmwareCard(Context));
                    IsProceedVisible = true;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}