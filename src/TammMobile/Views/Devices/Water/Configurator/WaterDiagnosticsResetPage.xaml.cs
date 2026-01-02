using System;
using TammMobile.Core.Devices;
using TammMobile.Views.Cards.Water.Write;

namespace TammMobile.Views.Devices.Water.Configurator
{
    public partial class WaterDiagnosticsResetPage : DeviceContentPage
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

                if (WaterDiagnosticsResetCard.Supports(model))
                {
                    content.Items.Add(new WaterDiagnosticsResetCard(Context));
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