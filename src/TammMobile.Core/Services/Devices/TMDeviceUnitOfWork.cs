using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Data.Repositories.MdmWebApi;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Db;
using TammMobile.Core.Services.Security;
using TammMobile.Core.Services.Tsm;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Services.Devices
{
    public interface IDeviceUnitOfWork : ITMUnitOfWork
    {
        Task<TrnTaskOutcome<TammMobileDeviceSecurityKeysV1>> DownloadDeviceSecurityKeysAsync
            (MdmServiceKind service, DeviceSecurityKeysV1WfmFilters secutityKeyFilter, ITammMobileActivityInfoV1 activityInfo, ITrnNavigationService navigationService);
       
        Task<TrnTaskOutcome<bool>> SynchronizeDataArchiveWithMdmAsync(ITrnNavigationService navigationService);
    }

    [TrnDIRegisterService(typeof(IDeviceUnitOfWork), Lifetime = ServiceLifetime.Transient)]
    public class TMDeviceUnitOfWork : TMUnitOfWork, IDeviceUnitOfWork
    {
        public TMDeviceUnitOfWork(ITMDI<IDbService> svcDb,
                                    ITMDI<ITsmService> svcTsm,
                                    ITMDI<IMdmWebApiService> svcMdmWebApi,
                                    ITMDI<ISecureStorageRepository> repoSecureStorage)
            : base(svcDb, svcTsm, svcMdmWebApi, repoSecureStorage)
        {
        }

        public async Task<TrnTaskOutcome<TammMobileDeviceSecurityKeysV1>> DownloadDeviceSecurityKeysAsync(
                        MdmServiceKind service, DeviceSecurityKeysV1WfmFilters securityKeyFilter, ITammMobileActivityInfoV1 activityInfo, ITrnNavigationService navigationService)
        {
            TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest = Context.BuildDeviceSecurityKeysRequest(activityInfo);

            var taskDownload = new DownloadDeviceSecurityKeysTask(service, securityKeyFilter, deviceSecurityKeysRequest, MdmWebApiService);

            TrnTaskOutcome<TammMobileDeviceSecurityKeysV1> outcome = await navigationService.ShowProgressAsync(taskDownload, this).ConfigureAwait(false);

            return outcome;
        }        

        public Task<TrnTaskOutcome<bool>> SynchronizeDataArchiveWithMdmAsync(ITrnNavigationService dialog)
        {
            return dialog.ShowProgressAsync(new SynchronizeDataArchiveWithMdmServiceTask(this), this);
        }
    }
}