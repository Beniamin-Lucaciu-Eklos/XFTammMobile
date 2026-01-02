using TammMobile.Core;
using TammMobile.Core.Devices;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasDataReadingDownloadedInfoCard : Frame
    {
        public GasDataReadingDownloadedInfoCard()
            : this(null)
        {
        }

        public GasDataReadingDownloadedInfoCard(ITMContext context)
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
            return UIDeviceRules.IsMetrologicalEventDownloadRecordsSupported(model)
                || UIDeviceRules.IsDailyTotalizerDownloadRecordsSupported(model)
                || UIDeviceRules.IsHourlyTraceDownloadRecordsSupported(model)
                || UIDeviceRules.IsTracePHDownloadRecordsSupported(model)
                || UIDeviceRules.IsTraceTHDownloadRecordsSupported(model)
                || UIDeviceRules.IsTraceQBHDownloadRecordsSupported(model)
                || UIDeviceRules.IsTraceQMHDownloadRecordsSupported(model)
                || UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadRecordsSupported(model)
                || UIDeviceRules.IsEnergyTraceDownloadRecordsSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(model)
                || UIDeviceRules.IsAlarmEventDownloadRecordsSupported(model);
        }
    }
}