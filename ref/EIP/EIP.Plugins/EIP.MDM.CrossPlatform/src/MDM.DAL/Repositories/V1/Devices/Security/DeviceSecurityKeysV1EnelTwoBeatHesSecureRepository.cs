using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public class DeviceSecurityKeysV1EnelTwoBeatHesSecureRepository : EnelTwoBeatMeterKeySecureClientProxyLogger, IDeviceSecurityKeysV1Repository
    {
        private readonly static string HTTP_HEADER_PARAM_NAME_TOKEN = "tk";

        public DeviceSecurityKeysV1EnelTwoBeatHesSecureRepository(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
            : base(settings, uow)
        {
            // UnitOfWork = uow;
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

                EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponse hesKeys = null;

                string mdmRequestId = Guid.NewGuid().ToString(); //.Substring(0, 32);

                var queryMeterRequest = new EnelTwoBeatQueryKeyService1_1.queryMeterKeyRequest()
                {
                    company = securityParameters?.Company,
                    meterSerialNumber = remoteReadingId,
                    requestId = mdmRequestId
                };

                try
                {
                    using (new OperationContextScope(Client.InnerChannel))
                    {
                        // Add the token to the HTTP Header
                        HttpRequestMessageProperty requestMessage = new HttpRequestMessageProperty();

                        requestMessage.Headers[HTTP_HEADER_PARAM_NAME_TOKEN] = securityParameters?.GetTokenOutcome?.Token ?? string.Empty;

                        OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name]
                           = requestMessage;

                        bool outcome = true;
                        string errorMessage = null;
                        try
                        {
                            // hesKeys = Client.queryMeterKey(queryMeterRequest);
                            hesKeys = InvokeQueryMeterKey(queryMeterRequest);
                        }
                        catch (Exception ex)
                        {
                            outcome = false;
                            errorMessage = ex.Message;
                            throw;
                        }
                        finally
                        {
                            var url = Client.Endpoint?.Address?.ToString();
                            var method = EnelTwoBeatMeterKeySecureClientProxyMethods.queryMeterKey;
                            var contentType = MapMdmCommunicationsTraceContentType(method);
                            var logTraceOutcome = UnitOfWork.CommunicationsTraceBuffer.TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, outcome, errorMessage, contentType, url, method.ToString(), null, rawRequest, rawResponse);
                        }
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound, additionalInformations: () => $"Cannot complete the queryMeterKey request to EnelTwoBeat: {ex.Message}");
                }

                List<SecurityKeyV1> keys = new List<SecurityKeyV1>();

                bool hasKeys = hesKeys != null && hesKeys.result == EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponseResult.OK;

                DeviceSecurityKeysV1HesHelper.LogForCompletedRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, hasKeys, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, remoteReadingId, EnelLogTags.WebService);

                if (hasKeys)
                {
                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Installer))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(hesKeys.encryptedMeterSecurityKey2, MdmSecurityKeyKind.Installer)); //Mantenere per retrocompatibilità con versioni Tamm Mobile inferiori alla  4.1.37.0

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.K2))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(hesKeys.encryptedMeterSecurityKey2, MdmSecurityKeyKind.K2));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.K1))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(hesKeys.encryptedMeterSecurityKey1, MdmSecurityKeyKind.K1));

                    var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForSuccessOutcome(keys, rawRequest, rawResponse);
                    return outcome;
                }
                else
                {
                    string message = $"No data retrieved for {remoteReadingId} from {Client.Endpoint?.Address}. Ws Error Code: {hesKeys?.errorCode}. Ws Error Message: {hesKeys?.errorReason}";
                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.NoDataRetrieved, Message = message };
                    var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                    return outcome;
                }

            }
            catch (TrnResourceNotFoundException ex)
            {
                DeviceSecurityKeysV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, remoteReadingId, EnelLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
            catch (Exception ex)
            {
                DeviceSecurityKeysV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, remoteReadingId, EnelLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
        }

        public DeviceSecurityKeysImportOnHesOutcomeV1 Import(DeviceSecurityKeysFileColumns rowFile)
        {
            throw new NotImplementedException();
        }

        public void Setup(IMdmUnitOfWork parent)
        {
            UnitOfWork = parent ?? throw new ArgumentNullException(nameof(parent));
        }

        // public IMdmUnitOfWork UnitOfWork { get; set; }

        ITrnUnitOfWork ITrnRepository.UnitOfWork => UnitOfWork;

        public void CheckResourceAuthorization(string id)
        {
            throw new NotImplementedException();
        }

        public void CheckResourceAuthorization(IEnumerable<string> idItems)
        {
            throw new NotImplementedException();
        }

        public string ExtractCode(string id, ITrnTextEncryptor encryptor)
        {
            string code = TrnModelKey.ExtractCode(id, encryptor);
            return code;
        }

        public string ComputeRemoteReadingId(DeviceSecurityKeysV1Filters filters)
        {
            return DeviceSecurityKeysV1EnelTwoBeatMappingHelper.MapToRemoteReadingId(filters);
        }

        public string ComputeRemoteReadingId(string deviceSerialNumber, string protocolCode)
        {
            return DeviceSecurityKeysV1EnelTwoBeatMappingHelper.MapToRemoteReadingId(deviceSerialNumber, protocolCode);
        }

        private MdmCommunicationsTraceContentType MapMdmCommunicationsTraceContentType(EnelTwoBeatMeterKeySecureClientProxyMethods method)
        {
            switch (method)
            {
                case EnelTwoBeatMeterKeySecureClientProxyMethods.queryMeterKey:
                    return MdmCommunicationsTraceContentType.DeviceKey;

                default:
                    return MdmCommunicationsTraceContentType.Other; // as default
            }
        }
    }
}
