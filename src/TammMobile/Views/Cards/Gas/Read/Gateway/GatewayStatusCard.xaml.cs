using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read.Gateway
{
    public partial class GatewayStatusCard : TrnCard
    {
        public GatewayStatusCard()
            : this(null)
        {
        }

        public GatewayStatusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;
            var resources = context.Resources;

            if (UIDeviceRules.IsDeviceStatusSupported(model))
            {
                var deviceStatusRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DeviceStatus".GetClientResource()
                };
                deviceStatusRead.SetBindingsFor("DeviceStatus");
                content.Children.Add(deviceStatusRead);
            }

            if (UIDeviceRules.IsNotEnrolledDetectedListDownloadableRecordsSupported(model))
            {
                var readUiContent = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NotEnrolledDetectedList".GetClientResource()
                };
                readUiContent.SetBindingsFor("NotEnrolledDetectedList");
                content.Children.Add(readUiContent);
            }

            if (UIDeviceRules.IsEnrolledDetectedListDownloadableRecordsSupported(model))
            {
                var readUiContent = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "EnrolledDetectedList".GetClientResource()
                };
                readUiContent.SetBindingsFor("EnrolledDetectedList");
                content.Children.Add(readUiContent);
            }

            if (UIDeviceRules.IsWhiteListDownloadableRecordsSupported(model))
            {
                var readUiContent = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "WhiteList".GetClientResource()
                };
                readUiContent.SetBindingsFor("WhiteList");
                content.Children.Add(readUiContent);
            }

            if (UIDeviceRules.IsBlackListDownloadableRecordsSupported(model))
            {
                var readUiContent = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "BlackList".GetClientResource()
                };
                readUiContent.SetBindingsFor("BlackList");
                content.Children.Add(readUiContent);
            }

            if (UIDeviceRules.IsCurrentDiagnosticUnitsGatewaySupported(model))
            {
                var currentDiagnosticsStackLayout = new StackLayout();
                var captionLabelForCurrentDiagnostics = new Label { Text = "CurrentDiagnostics".GetClientResource() };
                captionLabelForCurrentDiagnostics.SetDynamicResource(Label.StyleProperty, Styles.FormLabelStyleKey);
                currentDiagnosticsStackLayout.Children.Add(captionLabelForCurrentDiagnostics);

                var trnNoCurrentDiagnosticsIssues = new TrnEntry { IsReadOnly = true, IsHeaderVisible = false, EntryTextColor = Color.Black };
                trnNoCurrentDiagnosticsIssues.SetBindingsFor("NoCurrentDiagnosticsIssues");
                currentDiagnosticsStackLayout.Children.Add(trnNoCurrentDiagnosticsIssues);

                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ClockSynchronizationFailed", resources.GetConstantResource(CurrentDiagnosticsValue.ClockSynchronizationFailed));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("Reserved1", resources.GetConstantResource(CurrentDiagnosticsValue.Reserved1));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GenericFailureOrSevereSoftwareError", resources.GetConstantResource(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MemoryError", resources.GetConstantResource(CurrentDiagnosticsValue.MemoryError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CopyOfLeastSignificantBitOfUNITSDeviceStatus", resources.GetConstantResource(CurrentDiagnosticsValue.CopyOfLeastSignificantBitOfUNITSDeviceStatus));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BatteryLevelLessThan10Percent", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("TamperingDetected", resources.GetConstantResource(CurrentDiagnosticsValue.TamperingDetected));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("DaylightSavingsActive", resources.GetConstantResource(CurrentDiagnosticsValue.DaylightSavingsActive));

                content.Children.Add(currentDiagnosticsStackLayout);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDeviceStatusSupported(model)
                || UIDeviceRules.IsNotEnrolledDetectedListDownloadableRecordsSupported(model)
                || UIDeviceRules.IsEnrolledDetectedListDownloadableRecordsSupported(model)
                || UIDeviceRules.IsWhiteListDownloadableRecordsSupported(model)
                || UIDeviceRules.IsBlackListDownloadableRecordsSupported(model)
                || UIDeviceRules.IsCurrentDiagnosticUnitsGatewaySupported(model);
        }
    }
}
