using TammMobile.Views.Cards.Gas.Write;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasBatteryChangeForMeterPage : DeviceContentPage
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

            if (GasBatteryChangeDLMSUniTSCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeDLMSUniTSCard(Context));
                IsProceedVisible = true;
            }

            if (GasWarningBatteryChangeNoOperationNeededCard.Supports(Device.Model))
            {
                content.Items.Add(new GasWarningBatteryChangeNoOperationNeededCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForItronCorusCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForItronCorusCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForItronGallusCellCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForItronGallusCellCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForItronGallusRf1SvgCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForItronGallusRf1SvgCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForAemEusCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForAemEusCard(Context));
                IsProceedVisible = false;
            }

            if (GasBatteryChangeForSiconiaNBIoTCard.Supports(Device.Model))
            {
                content.Items.Add(new GasBatteryChangeForSiconiaNBIoTCard(Context));
                IsProceedVisible = false;
            }

        }
    }
}