using TammMobile.Core.Devices;
using TammMobile.Views.Cards.Gas.Write;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasAdvancedSettingsForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            content.Items.Clear();
            mainContent.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            base.OnCreateControls();

            IsProceedVisible = false;

            if (GasAdvancedSettingsStatusCard.Supports(Device.Model))
            {
                content.Items.Add(new GasAdvancedSettingsStatusCard(Context));
                IsProceedVisible = true;
            }

            if (GasProverPulseCard.Supports(Device.Model))
            {
                content.Items.Add(new GasProverPulseCard(Context));
                IsProceedVisible = true;
            }

            if (GasDeviceSecurityKeysAssociationCard.Supports(Device.Model))
            {
                content.Items.Add(new GasDeviceSecurityKeysAssociationCard(Context));
                IsProceedVisible = true;
            }

            if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(Device.Model))
            {
                mainContent.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
            }
        }
    }
}