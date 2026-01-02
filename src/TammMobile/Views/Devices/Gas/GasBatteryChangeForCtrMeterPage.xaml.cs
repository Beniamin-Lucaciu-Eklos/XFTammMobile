using TammMobile.Views.Cards.Gas.Write;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasBatteryChangeForCtrMeterPage : DeviceContentPage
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
            base.OnCreateControls();

            IsProceedVisible = false;

            if (GasBatteryChangeForCtr.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForCtr(Context));
                IsProceedVisible = true;
            }

            if (GasBatteryChangeForFiorentiniExplorerMiniCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForFiorentiniExplorerMiniCard(Context));
                IsProceedVisible = true;
            }

            if (GasWarningBatteryChangeNoOperationNeededCard.Supports(Device.Model))
            {
                content.Items.Add(new GasWarningBatteryChangeNoOperationNeededCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForFiorentiniExplorerPlusCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForFiorentiniExplorerPlusCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForElgasPicoelcorCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForElgasPicoelcorCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForMeterItaliaEcor4Card.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForMeterItaliaEcor4Card(Context));
                IsProceedVisible = true;
            }

            if (GasBatteryChangeForCplConcordiaF4Card.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForCplConcordiaF4Card(Context));
                IsProceedVisible = true;
            }

            if (GasBatteryChangeForFiorentiniHMCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForFiorentiniHMCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForFastModusCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForFastModusCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForDeDImpFcCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForDeDImpFcCard(Context));
                IsProceedVisible = false;
            }
        }
    }
}