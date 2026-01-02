using TammMobile.Core.Devices;
using TammMobile.Views.Cards.Gas.Read;
using TammMobile.Views.Devices.Activities;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasTotalizersReadingsPage : DeviceContentPage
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

            if (GasDataReadingDownloadedInfoCard.Supports(model))
            {
                content.Children.Add(new GasDataReadingDownloadedInfoCard(Context));
            }

            if (Cards.Gas.Write.GasTotalizersReadingsDownloadCard.Supports(model))
            {
                content.Children.Add(new Cards.Gas.Write.GasTotalizersReadingsDownloadCard(Context));
                IsProceedVisible = true;
            }

            if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(model))
            {
                content.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
            }
        }
    }
}