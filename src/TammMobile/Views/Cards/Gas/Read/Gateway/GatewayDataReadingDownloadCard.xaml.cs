using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write.Gateway
{
    public partial class GatewayDataReadingDownloadCard : TrnCard
    {
        public GatewayDataReadingDownloadCard()
            : this(null)
        {
        }

        public GatewayDataReadingDownloadCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsNotEnrolledDetectedListDownloadedRecordsSupported(model))
            {
                var notEnrolledDetectedListDownload = new TrnValidatedSwitch { Header = "NotEnrolledDetectedList".GetClientResource() };
                notEnrolledDetectedListDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsNotEnrolledListToBeDownloaded");
                content.Children.Add(notEnrolledDetectedListDownload);
            }

            if (UIDeviceRules.IsEnrolledDetectedListDownloadedRecordsSupported(model))
            {
                var enrolledDetectedListDownload = new TrnValidatedSwitch { Header = "EnrolledDetectedList".GetClientResource() };
                enrolledDetectedListDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsEnrolledListToBeDownloaded");
                content.Children.Add(enrolledDetectedListDownload);
            }

            if (UIDeviceRules.IsWhiteListDownloadedRecordsSupported(model))
            {
                var whiteListDownload = new TrnValidatedSwitch { Header = "WhiteList".GetClientResource() };
                whiteListDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsWhiteListToBeDownloaded");
                content.Children.Add(whiteListDownload);
            }

            if (UIDeviceRules.IsBlackListDownloadedRecordsSupported(model))
            {
                var blackListDownload = new TrnValidatedSwitch { Header = "BlackList".GetClientResource() };
                blackListDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsBlackListToBeDownloaded");
                content.Children.Add(blackListDownload);
            }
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