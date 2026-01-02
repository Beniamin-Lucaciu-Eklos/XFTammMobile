using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Web;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Core.Services.Security
{
    public class DownloadDeviceSecurityKeysTask : TrnTask<TammMobileDeviceSecurityKeysV1>
    {
        private readonly MdmServiceKind _service;
        private readonly DeviceSecurityKeysV1WfmFilters _deviceSecurityKeysFilter;
        private readonly TammMobileDeviceSecurityKeysRequestV1 _deviceSecurityKeysRequest;
        private readonly IMdmWebApiService _svcMdmWebApi;

        public DownloadDeviceSecurityKeysTask(MdmServiceKind service, DeviceSecurityKeysV1WfmFilters deviceSecurityKeysFilter, TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest, IMdmWebApiService svcMdmWebApi)
            : base("General_Synchronization".GetClientResource(), svcMdmWebApi.UnitOfWork.Logger)
        {
            _service = service;
            _deviceSecurityKeysFilter = deviceSecurityKeysFilter;
            _deviceSecurityKeysRequest = deviceSecurityKeysRequest;
            _svcMdmWebApi = svcMdmWebApi;
        }

        //TMBL Security Keys Download Task
        protected override async Task<TrnTaskOutcome<TammMobileDeviceSecurityKeysV1>> DoWorkAsync()
        {
            try
            {
                var outcome = await _svcMdmWebApi.PerformWebApiCallOrLogout((repoWebApi, ct) => repoWebApi.LoadDeviceSecurityKeysAsync(_service, _deviceSecurityKeysFilter, _deviceSecurityKeysRequest, ct), CancellationToken)
                                        .ConfigureAwait(false);

                if (!outcome.IsSuccess)
                {
                    if (outcome.IsCanceled)
                    {
                        return new TrnTaskOutcome<TammMobileDeviceSecurityKeysV1>(new TrnCanceledException());
                    }
                    else
                    {
                        return new TrnTaskOutcome<TammMobileDeviceSecurityKeysV1>(outcome.ErrorOutcome.ToHttpClientException());
                    }
                }
                else
                {
                    var mdmDeviceSecurityKeys = outcome.Outcome.Data;
                    var workOrderDeviceSecurityKeys = new TammMobileDeviceSecurityKeysV1();

                    foreach (var key in mdmDeviceSecurityKeys)
                    {
                        switch (key.Kind)
                        {
                            case MdmSecurityKeyKind.Installer:
                                workOrderDeviceSecurityKeys.InstallerKey = key.Value;
                                break;

                            case MdmSecurityKeyKind.Management:
                                workOrderDeviceSecurityKeys.ManagementKey = key.Value;
                                break;

                            case MdmSecurityKeyKind.Password:
                                workOrderDeviceSecurityKeys.Password = key.Value;
                                break;

                            case MdmSecurityKeyKind.Token:
                                workOrderDeviceSecurityKeys.Token = key.Value;
                                break;

                            case MdmSecurityKeyKind.K1:
                                workOrderDeviceSecurityKeys.K1 = key.Value;
                                break;

                            case MdmSecurityKeyKind.K2:
                                workOrderDeviceSecurityKeys.K2 = key.Value;
                                break;

                            case MdmSecurityKeyKind.Guarantor:
                                workOrderDeviceSecurityKeys.Garante = key.Value;
                                break;
                        }
                    }

                    return new TrnTaskOutcome<TammMobileDeviceSecurityKeysV1>(workOrderDeviceSecurityKeys);
                }
            }
            catch (Exception ex)
            {
                _svcMdmWebApi.UnitOfWork.Logger.WriteError(ex);
                return new TrnTaskOutcome<TammMobileDeviceSecurityKeysV1>(ex);
            }
        }
    }
}