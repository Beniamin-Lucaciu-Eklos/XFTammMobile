using System.Threading.Tasks;
using System.Windows;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Tests.Controllers.V1;
using Terranova.EIP.Plugin.MDM.Tests.DAL.ORM;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private async void BtnSecurityImportCertificatesForEnelTwoBeatSecureEntries_Click(object sender, RoutedEventArgs e)
        {
            var info = btnSecurityImportCertificatesForEnelTwoBeatSecureEntries.Content;
            Log(LogKind.Log, $"{info}");

            await PerformActionAsync(options => Task.Run(() =>
            {
                var tester = new M_PLGDBTest();
                tester.ImportCertificatesForEnelTwoBeatSecureEntriesCore(message => AppendToLog(LogKind.Log, message));

                AppendToLog(LogKind.Log, "Done");
            }));
        }

        private async void BtnSecurityKeysForMDMLog_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Search keys form MDM log test...");
                var outcome = await WfmTester.SearchSecurityKeyV1ForMDMLogTestAsync(options);
                Log(LogKind.Log, outcome);
            }));            
        }

        private async void BtnDownloadTwoBeatMeterKeysForTAMMMobile_Click(object sender, RoutedEventArgs e)
        {
            var info = btnDownloadTwoBeatMeterKeysForTAMMMobile.Content;
            Log(LogKind.Log, $"{info}");

            string serialNumber = txtSerialNumber.Text;

            if (serialNumber.IsNullOrWhiteSpace())
            {
                AppendToLog(LogKind.Log, "Serial Number not specified");
                return;
            }

            await PerformActionAsync(options => Task.Run(() =>
            {
                var tester = new WfmDevicesSecurityKeysV1ControllerTest();
                tester.WfmDevicesSecurityKeysV1Controller_LoadCore(serialNumber, message => AppendToLog(LogKind.Log, message));

                AppendToLog(LogKind.Log, "Done");
            }));
        }
    }
}
