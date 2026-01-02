using System;
using TammMobile.Core.Devices;
using TammMobile.Views.Cards.Gas.Write;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasDiagnosticsResetForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();
            mainContent.Children.Clear();
            content.Items.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                IDeviceModel model = Device.Model;

                if (GasDiagnosticsResetCard.Supports(model))
                {
                    content.Items.Add(new GasDiagnosticsResetCard(Context));
                    IsProceedVisible = true;
                }

                if (GasMetrologicalLogbookResetForCplEcor3Card.Supports(model))
                {
                    content.Items.Add(new GasMetrologicalLogbookResetForCplEcor3Card(Context));
                }

                if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(model))
                {
                    mainContent.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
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