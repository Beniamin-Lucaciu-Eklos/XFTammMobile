using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SecurityKeys;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebTammDeviceSecurityKeysV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only")]
        public void SearchInPrimaryPlugin()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var controller = new WebTammDevicesSecurityKeysV1Controller(uow).SetupForTest();
                var settings = new TrnSearchSettingsV1();

                string companyId = new SINFOKEY { IDN = "0025" }.GetId(uow.Encryptor);
                var filters = new DeviceSecurityKeysV1Filters
                {
                    Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Token, MdmSecurityKeyKind.Installer),
                    DeviceSerialNumber = new TrnStringFilter("13E4E5A2100333172"),
                };

                var result = controller.Search(companyId, MdmHesPluginTarget.Primary, MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<TrnDto>;

                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
            }
        }

        [Fact(Skip = "For debug use only")]
        public void SearchInSecondaryPlugin()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var controller = new WebTammDevicesSecurityKeysV1Controller(uow).SetupForTest();
                var settings = new TrnSearchSettingsV1();

                string companyId = new SINFOKEY { IDN = "0025" }.GetId(uow.Encryptor);
                var filters = new DeviceSecurityKeysV1Filters
                {
                    Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer),
                    DeviceSerialNumber = new TrnStringFilter("SMGR034115009223"),
                };

                var result = controller.Search(companyId, MdmHesPluginTarget.Secondary, MdmServiceKind.Gas, filters, settings) as TrnWebApiResult<TrnDto>;

                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
            }
        }
    }
}