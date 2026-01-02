using TammMobile.Core.Devices;
using TammMobile.Views.Cards.Gas.Read.Gateway;
using TammMobile.Views.Devices.Activities;

namespace TammMobile.Views.Devices.Gas.Gateway
{
    public partial class GatewayDataReadingsPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Children.Clear();
            innerCommands.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            base.OnCreateControls();

            IsProceedVisible = false;

            IDeviceModel model = Device.Model;

            content.Children.Add(new PendingActivityInProgressInfo());

            if (GatewayDataReadingDownloadedInfoCard.Supports(model))
            {
                content.Children.Add(new GatewayDataReadingDownloadedInfoCard(Context));
            }

            if (Cards.Gas.Write.Gateway.GatewayDataReadingDownloadCard.Supports(model))
            {
                content.Children.Add(new Cards.Gas.Write.Gateway.GatewayDataReadingDownloadCard(Context));
                IsProceedVisible = true;
            }

            if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(model))
            {
                content.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
            }
        }
    }
}