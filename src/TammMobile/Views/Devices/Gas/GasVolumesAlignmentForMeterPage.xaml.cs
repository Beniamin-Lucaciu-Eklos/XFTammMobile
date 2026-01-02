using System;
using TammMobile.Views.Cards.Gas.Write;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasVolumesAlignmentForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
            mainContent.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                if (GasVolumesAlignmentCard.Supports(Device.Model))
                {
                    content.Items.Add(new GasVolumesAlignmentCard(Context));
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