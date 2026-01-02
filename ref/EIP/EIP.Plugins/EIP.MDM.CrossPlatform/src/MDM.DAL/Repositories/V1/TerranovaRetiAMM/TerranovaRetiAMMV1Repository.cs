using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Filters;
using TammTerranova;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged.TammTerranova;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaRetiAMM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM
{
    public class TerranovaRetiAMMV1Repository : TammTerranovaClientProxyLogger, ITerranovaRetiAMMV1Repository
    {
        public TerranovaRetiAMMV1Repository(RetiAmmProxySettingsV1 proxySettings, IMdmUnitOfWork uow)
            : base(proxySettings, uow)
        {
            UnitOfWork = uow;
        }

        ITrnUnitOfWork ITrnRepository.UnitOfWork => UnitOfWork;

        public string ExtractCode(string id, ITrnTextEncryptor encryptor)
        {
            string code = TrnModelKey.ExtractCode(id, encryptor);
            return code;
        }

        public void CheckResourceAuthorization(string id)
        {
            throw new NotImplementedException();
        }

        public void CheckResourceAuthorization(IEnumerable<string> idItems)
        {
            throw new NotImplementedException();
        }

        public void Setup(IMdmUnitOfWork parent)
        {
            UnitOfWork = parent ?? throw new ArgumentNullException(nameof(parent));
        }

        public virtual Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1> PushErpReadings(List<InternalUnknownReadingExportedV1> unknownReadingsExported)
        {
            try
            {
                var outcome = new Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1>();

                var request = TerranovaRetiAMMV1MappingHelper.MapTammRawReading(unknownReadingsExported);

                if (request != null && request.Count > 0)
                {
                    TammUploadOutcome[] tammResponse = InvokePushErpReadingsAndLogTrace(request.Keys.ToArray());

                    outcome = TerranovaRetiAMMV1MappingHelper.MapInternalUnknownReadingExportedSentToMDM2V1(tammResponse, request);
                }

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public virtual Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1> PushErpHourlyTraces(List<InternalUnknownHourlyLoadProfileExportedV1> unknownHourlyLoadProfilesExported)
        {
            try
            {
                var outcome = new Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1>();

                var request = TerranovaRetiAMMV1MappingHelper.MapTammRawHourlyTrace(unknownHourlyLoadProfilesExported);

                if (request != null && request.Count > 0)
                {
                    TammUploadOutcome[] tammResponse = InvokePushErpHourlyTracesAndLogTrace(request.Keys.ToArray());

                    outcome = TerranovaRetiAMMV1MappingHelper.MapInternalUnknownHourlyLoadProfileExportedSentToMDM2V1(tammResponse, request);
                }

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public virtual Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1> PushErpDeviceEvents(List<InternalUnknownDeviceEventExportedV1> unknownDeviceEventsExported)
        {
            try
            {
                var outcome = new Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1>();

                var request = TerranovaRetiAMMV1MappingHelper.MapTammRawDeviceEvent(unknownDeviceEventsExported);

                if (request != null && request.Count > 0)
                {
                    TammUploadOutcome[] tammResponse = InvokePushErpDeviceEventsAndLogTrace(request.Keys.ToArray());

                    outcome = TerranovaRetiAMMV1MappingHelper.MapInternalUnknownDeviceEventExportedSentToMDM2V1(tammResponse, request);
                }

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceSecurityKeysSearchOnHesOutcomeV1 SearchKeys(string companyId, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestExtendedV1 deviceSecurityKeysRequest)
        {
            string rawRequest = null;
            string rawResponse = null;

            TrnEnumArrayFilter<MdmSecurityKeyKind> keyKinds = wfmFilters?.Kind;

            try
            {
                OnBeforeSendRequest = message => rawRequest = message;
                OnAfterReceiveReply = message => rawResponse = message;

                wfmFilters = wfmFilters ?? new DeviceSecurityKeysV1WfmFilters();

                string idn = UnitOfWork.Framework.GetCompanyInternalIdFromId(companyId)
                    ?? throw new TrnValidationException("External company ID is not valid");
                string remoteReadingId = (wfmFilters.RemoteReadingId.IsApplicable()
                    ? wfmFilters.RemoteReadingId.Value
                    : deviceSecurityKeysRequest?.RemoteReadingId)
                    ?? throw new TrnValidationException("Remote reading ID is not valid");

                TammTerranovaGetDeviceSecurityKeysRequestV1 keysRequest = new(idn, remoteReadingId, wfmFilters.HesProtocolCode, wfmFilters.Profile);

                TammDeviceSecurityKey[] tammKeys = InvokeGetDeviceSecurityKeysAndLogTrace(keysRequest);
                TammDeviceSecurityKey tammKey = tammKeys?.FirstOrDefault();

                if (tammKey == null)
                {
                    string message = $"Error retrieving keys from RetiAMM: no data retrieved for {remoteReadingId} from {Client.Endpoint?.Address}";
                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.NoDataRetrieved, Message = message };
                    return DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                }

                List<SecurityKeyV1> keys = new();
                if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Broadcast))
                {
                    keys.Add(TerranovaRetiAMMV1MappingHelper.MapSecurityKey(MdmSecurityKeyKind.Broadcast, tammKey.BroadcastKey, UnitOfWork));
                }
                if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Guarantor))
                {
                    keys.Add(TerranovaRetiAMMV1MappingHelper.MapSecurityKey(MdmSecurityKeyKind.Guarantor, tammKey.AuthorityKey, UnitOfWork));
                }
                if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Installer))
                {
                    keys.Add(TerranovaRetiAMMV1MappingHelper.MapSecurityKey(MdmSecurityKeyKind.Installer, tammKey.InstallerKey, UnitOfWork));
                }
                if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Management))
                {
                    keys.Add(TerranovaRetiAMMV1MappingHelper.MapSecurityKey(MdmSecurityKeyKind.Management, tammKey.ManagementKey, UnitOfWork));
                }
                if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Network))
                {
                    keys.Add(TerranovaRetiAMMV1MappingHelper.MapSecurityKey(MdmSecurityKeyKind.Network, tammKey.NetworkKey, UnitOfWork));
                }
                if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Password))
                {
                    keys.Add(TerranovaRetiAMMV1MappingHelper.MapSecurityKey(MdmSecurityKeyKind.Password, tammKey.UserZeroPassword, UnitOfWork));
                }

                return DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForSuccessOutcome(keys, rawRequest, rawResponse);
            }
            catch (TrnNotFoundException ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                return DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }
            catch (Exception ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                return DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }

        }
    }
}
