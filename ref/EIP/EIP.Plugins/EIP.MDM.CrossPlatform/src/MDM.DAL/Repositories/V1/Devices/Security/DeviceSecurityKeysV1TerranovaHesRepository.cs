using HesTerranova;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;
using Terranova.Tamm.Abstractions.Helpers;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public class DeviceSecurityKeysV1TerranovaHesRepository : HesTerranovaClientProxy, IDeviceSecurityKeysV1Repository
    {
        public DeviceSecurityKeysV1TerranovaHesRepository(string remoteAddress, IMdmUnitOfWork uow)
            : base(new MdmWCFHesMeterKeyClientSettings() { Address = remoteAddress, SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None })
        {
            UnitOfWork = uow;
        }

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            Use(dependency.Value);
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            UnitOfWork = dependency;
        }

        public DeviceSecurityKeysSearchOnHesOutcomeV1 SearchKeys(string remoteReadingId, TrnEnumArrayFilter<MdmSecurityKeyKind> keyKinds, DeviceSecurityKeysSearchParameters securityParameters = null)
        {
            string rawRequest = null;
            string rawResponse = null;

            try
            {
                OnBeforeSendRequest = message => rawRequest = message;
                OnAfterReceiveReply = message => rawResponse = message;

                var getKeysResponse = new GetKeysResponse();

                var getKeysRequest = new GetKeysRequest(null, remoteReadingId, null, null);

                try
                {
                    getKeysResponse = Client.GetKeys(getKeysRequest);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound);
                }

                List<SecurityKeyV1> keys = new List<SecurityKeyV1>();

                bool hasKeys = getKeysResponse != null && getKeysResponse.GetKeysResult != null && getKeysResponse.GetKeysResult.Length > 0;

                DeviceSecurityKeysV1HesHelper.LogForCompletedRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, hasKeys, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, remoteReadingId, TerranovaHesLogTags.WebService);

                if (hasKeys)
                {
                    var key = getKeysResponse.GetKeysResult[0];

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Installer))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(key.KEY_INSTALLER, MdmSecurityKeyKind.Installer));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Management))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(key.KEY_MANAGEMENT, MdmSecurityKeyKind.Management));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Password))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(key.PSW0, MdmSecurityKeyKind.Password));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Network))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(key.KEY_NETWORK, MdmSecurityKeyKind.Network));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Guarantor))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(key.KEY_GARANTE, MdmSecurityKeyKind.Guarantor));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Broadcast))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(key.KEY_BROADCAST, MdmSecurityKeyKind.Broadcast));

                    var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForSuccessOutcome(keys, rawRequest, rawResponse);
                    return outcome;
                }
                else
                {
                    string message = $"Sac error: no data retrieved for {remoteReadingId} from {Client.Endpoint?.Address}";
                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.NoDataRetrieved, Message = message };
                    var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                    return outcome;
                }
            }
            catch (TrnResourceNotFoundException ex)
            {
                DeviceSecurityKeysV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, remoteReadingId, TerranovaHesLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
            catch (Exception ex)
            {
                DeviceSecurityKeysV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, remoteReadingId, TerranovaHesLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
        }

        public DeviceSecurityKeysImportOnHesOutcomeV1 Import(DeviceSecurityKeysFileColumns rowFile)
        {
            var result = new DeviceSecurityKeysImportOnHesOutcomeV1();

            static int EnumValueToInt(string input) { int.TryParse(input, out int result); return result; }

            SetKeysRequest request = new()
            {
                keys = new PROPE()
                {
                    IDTLT = rowFile.IDTLT.Value,
                    KEY_BROADCAST = rowFile.KEY_BROADCAST.Value,
                    KEY_INSTALLER = rowFile.KEY_INSTALLER.Value,
                    KEY_GARANTE = rowFile.KEY_GARANTE.Value,
                    KEY_MANAGEMENT = rowFile.KEY_MANAGEMENT.Value,
                    KEY_NETWORK = rowFile.KEY_NETWORK.Value,
                    PROF = EnumValueToInt(rowFile.PROF.Value),
                    USN0 = EnumValueToInt(rowFile.USN0.Value),
                    PSW0 = rowFile.PSW0.Value,
                    USN1 = EnumValueToInt(rowFile.USN1.Value),
                    PSW1 = rowFile.PSW1.Value,
                }
            };

            try
            {
                SetKeysResponse response = Client.SetKeys(request);
                result.Result = response.SetKeysResult;

                if (!result.Result)
                    result.FailureInfo = new FailureInfoV1() { Message = "Sac error: " + response.message };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                string message = UnitOfWork.Resources.GetResource("HesCallToHesFailed", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            return result;
        }

        public DeviceSecurityKeysV1 Create(DeviceSecurityKeysV1 dto)
        {
            return CreateOrUpdate(dto);
        }

        public DeviceSecurityKeysV1 Update(DeviceSecurityKeysV1 dto)
        {
            return CreateOrUpdate(dto);
        }

        private DeviceSecurityKeysV1 CreateOrUpdate(DeviceSecurityKeysV1 dto)
        {
            try
            {
                throw new TrnNotSupportedException();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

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

        public string ComputeRemoteReadingId(DeviceSecurityKeysV1Filters filters)
        {
            filters = filters ?? new DeviceSecurityKeysV1Filters();
            string remoteReadingId = filters.RemoteReadingId.IsApplicable() && filters.RemoteReadingId.Mode == TrnFilterMode.Equal ? filters.RemoteReadingId.Value : null;

            return remoteReadingId;
        }

        public string ComputeRemoteReadingId(string deviceSerialNumber, string protocolCode)
        {
            return DeviceHesProtocolCodeHelper.TryComputeRemoteReadingIdFromDeviceInfo(deviceSerialNumber, protocolCode);
        }
    }
}