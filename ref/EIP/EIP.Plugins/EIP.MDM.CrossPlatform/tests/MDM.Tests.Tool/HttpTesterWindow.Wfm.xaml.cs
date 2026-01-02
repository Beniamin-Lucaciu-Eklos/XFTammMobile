using System;
using System.Threading.Tasks;
using System.Windows;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.Tool.Testers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public partial class MdmTesterWindow
    {
        private const string wfmId = "00000000010000";

        private async void BtnRequireLicense_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(() =>
            {
                Log(LogKind.Log, "Require License...");
                throw new NotImplementedException();
                //ITrnHttpClientOutcome outcome = await WfmTester.RevokeLicenseAsync(BuildSampleTammMobileLicenseQueryV1());
                //Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnRevokeLicense_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(() =>
            {
                Log(LogKind.Log, "Revoke License...");
                throw new NotImplementedException();
                //ITrnHttpClientOutcome outcome = await WfmTester.RevokeLicenseAsync(BuildSampleTammMobileLicenseQueryV1());
                //Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnLoadLicense_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(() =>
            {
                Log(LogKind.Log, "Load License...");
                throw new NotImplementedException();
                //ITrnHttpClientOutcome outcome = await WfmTester.RevokeLicenseAsync(BuildSampleTammMobileLicenseQueryV1());
                //Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnSearchCompanies_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Search Companies...");
                var outcome = await WfmTester.SearchCompaniesAsync(wfmId, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnSearchOperators_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Search Operators...");
                var outcome = await WfmTester.SearchOperatorsAsync(wfmId, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnSearchSwSettings_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Search Software Settings...");
                var outcome = await WfmTester.SearchSwSettingsAsync(wfmId, options);
                Log(LogKind.Log, outcome);
            }));
        }

        private async void BtnSearchMobileResources_Click(object sender, RoutedEventArgs e)
        {
            await PerformActionAsync(options => Task.Run(async () =>
            {
                Log(LogKind.Log, "Search TAMM Mobile Resources...");
                var outcome = await WfmTester.SearchMobileResourcesAsync(options);
                Log(LogKind.Log, outcome);
            }));
        }

        private TammMobileLicenseRequestV1 BuildSampleTammMobileLicenseQueryV1()
        {
            return new TammMobileLicenseRequestV1
            {
                WfmId = null,
                DeviceId = new byte[32].ToHexString(),
                HandHeldInfo = BuildSampleHandHeldInfoV1(),
                ApplicationVersion = "1.0.0.0",
                Platform = TammMobilePlatform.Android
            };
        }

        private HandHeldInfoV1 BuildSampleHandHeldInfoV1()
        {
            return new HandHeldInfoV1
            {
                Brand = "Brand",
                SerialNumber = "SerialNumber",
                Model = "Model",
                OsVersion = "OsVersion",
                Imei = "2134213213",
            };
        }
    }
}
