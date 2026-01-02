using TammMobile.Core;
using TammMobile.Core.Devices;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read.Gateway
{
    public partial class GatewayDataReadingDownloadedInfoCard : Frame
    {
        public GatewayDataReadingDownloadedInfoCard()
            : this(null)
        {
        }

        public GatewayDataReadingDownloadedInfoCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsNotEnrolledDetectedListDownloadedRecordsSupported(model)
                || UIDeviceRules.IsEnrolledDetectedListDownloadedRecordsSupported(model)
                || UIDeviceRules.IsWhiteListDownloadedRecordsSupported(model)
                || UIDeviceRules.IsBlackListDownloadedRecordsSupported(model);
        }
    }
}