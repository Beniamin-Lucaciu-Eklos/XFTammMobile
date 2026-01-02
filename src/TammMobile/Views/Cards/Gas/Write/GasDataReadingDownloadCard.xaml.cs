using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasDataReadingDownloadCard : TrnCard
    {
        public GasDataReadingDownloadCard()
            : this(null)
        {
        }

        public GasDataReadingDownloadCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //DailyLoadProfileDownloadWriteUserControl
            if (UIDeviceRules.IsDailyTotalizerDownloadRecordsSupported(model))
            {
                var dailyLoadProfileDownload = new TrnValidatedSwitch { Header = "DailyTotalizers".GetClientResource() };
                dailyLoadProfileDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsDailyLoadProfileToBeRead");
                content.Children.Add(dailyLoadProfileDownload);
            }

            if (UIDeviceRules.IsHourlyTraceDownloadRecordsSupported(model))
            {
                var hourlyLoadProfileDownload = new TrnValidatedSwitch { Header = "HourlyTraces".GetClientResource() };
                hourlyLoadProfileDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsTraceHourConvertedFlowToBeRead");
                content.Children.Add(hourlyLoadProfileDownload);
            }

            //TracePHDownloadWriteUserControl
            if (UIDeviceRules.IsTracePHDownloadRecordsSupported(model))
            {
                var tracePHDownload = new TrnValidatedSwitch { Header = "TraceHourlyPressure".GetClientResource() };
                tracePHDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsTraceHourPressureToBeRead");
                content.Children.Add(tracePHDownload);
            }

            //TraceTHDownloadWriteUserControl
            if (UIDeviceRules.IsTraceTHDownloadRecordsSupported(model))
            {
                var traceTHDownload = new TrnValidatedSwitch { Header = "TraceHourlyTemperature".GetClientResource() };
                traceTHDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsTraceHourTemperatureToBeRead");
                content.Children.Add(traceTHDownload);
            }

            //TraceQBHDownloadWriteUserControl
            if (UIDeviceRules.IsTraceQBHDownloadRecordsSupported(model))
            {
                var traceQBHDownload = new TrnValidatedSwitch { Header = "TraceHourlyQB".GetClientResource() };
                traceQBHDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsTraceHourConvertedFlowToBeRead");
                content.Children.Add(traceQBHDownload);
            }

            if (UIDeviceRules.IsTraceQMHDownloadRecordsSupported(model))
            {
                var traceQMHDownload = new TrnValidatedSwitch { Header = "TraceHourlyQM".GetClientResource() };
                traceQMHDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsTraceHourNonConvertedFlowToBeRead");
                content.Children.Add(traceQMHDownload);
            }

            if (UIDeviceRules.IsMetrologicalEventDownloadRecordsSupported(model))
            {
                var metrologicalLogbookDownload = new TrnValidatedSwitch { Header = "MetrologicalEvents".GetClientResource() };
                metrologicalLogbookDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsMetrologicalEventsToBeDownloaded");
                content.Children.Add(metrologicalLogbookDownload);
            }

            if (UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(model))
            {
                var eventLogStandardEventDownload = new TrnValidatedSwitch { Header = "NonMetrologicalEvents".GetClientResource() };
                eventLogStandardEventDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsNonMetrologicalEventsToBeDownloaded");
                content.Children.Add(eventLogStandardEventDownload);
            }

            if (UIDeviceRules.IsAlarmEventDownloadRecordsSupported(model))
            {
                var alarmLogbookDownload = new TrnValidatedSwitch { Header = "AlarmEvents".GetClientResource() };
                alarmLogbookDownload.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsAlarmEventsToBeDownloaded");
                content.Children.Add(alarmLogbookDownload);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsMetrologicalEventDownloadRecordsSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(model)
                || UIDeviceRules.IsAlarmEventDownloadRecordsSupported(model)
                || UIDeviceRules.IsDailyTotalizerDownloadRecordsSupported(model)
                || UIDeviceRules.IsTracePHDownloadRecordsSupported(model)
                || UIDeviceRules.IsTraceTHDownloadRecordsSupported(model)
                || UIDeviceRules.IsTraceQBHDownloadRecordsSupported(model)
                || UIDeviceRules.IsTraceQMHDownloadRecordsSupported(model)
                ;
        }
    }
}