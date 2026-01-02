using HesTerranova;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices
{
    public class HesDeviceV1TerranovaRepository : IHesDeviceV1Repository
    {
        protected HesTerranovaClientProxyLogger hesTerranovaClientProxy;

        public HesDeviceV1TerranovaRepository(string remoteAddress, IMdmUnitOfWork uow)
        {
            UnitOfWork = uow;
            hesTerranovaClientProxy = new HesTerranovaClientProxyLogger(remoteAddress, uow);
        }

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            Use(dependency.Value);
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            UnitOfWork = dependency;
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

        public HesDeviceSaveOutcomeV1 CreateDevice(HesDeviceMainInfoV1 deviceInfo)
        {
            string rawRequest = null;
            string rawResponse = null;
            CreaPDR2Response hesResponse = new();
            HesDeviceSaveOutcomeV1 outcome = new();

            try
            {
                hesTerranovaClientProxy.OnBeforeSendRequest = message => rawRequest = message;
                hesTerranovaClientProxy.OnAfterReceiveReply = message => rawResponse = message;

                if (!deviceInfo.EndOfConventionalMetrologicalDayHour.HasValue)
                {
                    throw new Exception("Missing EndOfConventionalMetrologicalDayHour to compose the CreaPDRRequest message");
                }

                var request = new CreaPDR2Request()
                {
                    DISCO = deviceInfo.Disco,
                    USERCODE = deviceInfo.RemoteReadingId,
                    IDTLT = deviceInfo.RemoteReadingId,
                    CODMIS = deviceInfo.SerialNumber.IfNullOrWhiteSpace(() => deviceInfo.RemoteReadingId),
                    DTI = deviceInfo.ActivationDate.GetDbValue(StringDateMode.yyyyMMddHHmm),
                    DTF = deviceInfo.RemovalDate?.GetDbValue(StringDateMode.yyyyMMddHHmm) ?? null,
                    COST = deviceInfo.HesProtocolCode,
                    TEL = deviceInfo.PrimaryPhoneNumber,
                    TELD = deviceInfo.SecondaryPhoneNumber,
                    OFGC = deviceInfo.EndOfConventionalMetrologicalDayHour.Value,
                    IIP = deviceInfo.IpAddress,
                    TMZ = deviceInfo.TimeZone,
                    DST = MapDaylightSavingTime(deviceInfo.DaylightSavingTime),
                    mco = null
                };

                try
                {
                    hesResponse = InvokeCreaPDR(request);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound);
                }

                if (hesResponse.CreaPDR2Result != Guid.Empty)
                    outcome = HesDeviceSaveOutcomeV1.BuildForSuccessOutcome(rawRequest, rawResponse);
                else
                {
                    var failureInfo = BuildFailureInfo(hesResponse);
                    outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                }
            }
            catch (TrnResourceNotFoundException ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }
            catch (Exception ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }

            return outcome;
        }

        public virtual CreaPDR2Response InvokeCreaPDR(CreaPDR2Request request)
        {
            // var hesResponse = hesTerranovaClientProxy.HesClient.CreaPDR(request);
            var hesResponse = hesTerranovaClientProxy.InvokeCreaPDRAndLogTrace(request);
            return hesResponse;
        }

        public virtual DeletePDRResponse InvokeDeletePDR(DeletePDRRequest request)
        {
            // var hesResponse = hesTerranovaClientProxy.HesClient.DeletePDR(request);
            var hesResponse = hesTerranovaClientProxy.InvokeDeletePDRAndLogTrace(request);
            return hesResponse;
        }

        public HesDeviceSaveOutcomeV1 UpdateDeviceInfo(HesDeviceUpdateInfoV1 deviceInfo)
        {
            string rawRequest = null;
            string rawResponse = null;
            AggiornaDatiPDR2Response hesResponse = new();
            HesDeviceSaveOutcomeV1 outcome = new();

            try
            {
                Func<bool> isRemoteReadingIdChanged = () => { return !deviceInfo.OldRemoteReadingId.IsNullOrEmpty() && !deviceInfo.RemoteReadingId.IsNullOrEmpty() && deviceInfo.RemoteReadingId != deviceInfo.OldRemoteReadingId; };
                Func<bool> isHesProtocolCodeChanged = () => { return !deviceInfo.OldHesProtocolCode.IsNullOrEmpty() && !deviceInfo.HesProtocolCode.IsNullOrEmpty() && deviceInfo.HesProtocolCode != deviceInfo.OldHesProtocolCode; };
                Func<bool> isSerialNumberChanged = () => { return !deviceInfo.OldSerialNumber.IsNullOrEmpty() && !deviceInfo.SerialNumber.IsNullOrEmpty() && deviceInfo.SerialNumber != deviceInfo.OldSerialNumber; };


                hesTerranovaClientProxy.OnBeforeSendRequest = message => rawRequest = message;
                hesTerranovaClientProxy.OnAfterReceiveReply = message => rawResponse = message;

                var request = new AggiornaDatiPDR2Request()
                {
                    DISCO = deviceInfo.Disco,
                    IDTLT = isRemoteReadingIdChanged() ? deviceInfo.OldRemoteReadingId : deviceInfo.RemoteReadingId,
                    IDTLT_NEW = isRemoteReadingIdChanged() ? deviceInfo.RemoteReadingId : null,
                    DTI = deviceInfo.ActivationDate.GetDbValue(StringDateMode.yyyyMMddHHmm),
                    DTF = deviceInfo.RemovalDate?.GetDbValue(StringDateMode.yyyyMMddHHmm) ?? string.Empty,
                    updateDTF = deviceInfo.RemovalDate.HasValue,
                    TEL = deviceInfo.PrimaryPhoneNumber,
                    TELD = deviceInfo.SecondaryPhoneNumber,
                    IIP = deviceInfo.IpAddress,
                    COST_NEW = isHesProtocolCodeChanged() ? deviceInfo.HesProtocolCode : null,
                    mco = MapOutboundPolicyMode(deviceInfo.CommunicationModeForElectricDevices),
                    disabledClock = deviceInfo.DisableClockSynchronization,
                    tmz = deviceInfo.TimeZone,
                    dst = deviceInfo.DaylightSavingTime.GetDbValue(),
                    PhysicalAddress = deviceInfo.PhysicalAddress,
                    CODMIS_NEW = isSerialNumberChanged() ? deviceInfo.SerialNumber : null
                };

                try
                {
                    hesResponse = InvokeAggiornaDatiPDR(request);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound);
                }

                if (hesResponse.AggiornaDatiPDR2Result == true)
                    outcome = HesDeviceSaveOutcomeV1.BuildForSuccessOutcome(rawRequest, rawResponse);
                else
                {
                    var failureInfo = BuildFailureInfo(hesResponse);
                    outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                }
            }
            catch (TrnResourceNotFoundException ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }
            catch (Exception ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }

            return outcome;
        }

        public virtual HesProtocolCodesUpdateOutcomeV1 SaveHesProtocolCodes(string disco, IEnumerable<string> protocolCodes)
        {
            var outcome = new HesProtocolCodesUpdateOutcomeV1();
            try
            {
                hesTerranovaClientProxy.OnBeforeSendRequest = message => outcome.RawRequest = message;

                var request = BuildHesProtocolCodeUpdateRequest(disco, protocolCodes);

                // SetDriverNamebyDiscoResponse hesResponse = hesTerranovaClientProxy.HesClient.SetDriverNamebyDisco(request);
                SetDriverNamebyDisco2Response hesResponse = hesTerranovaClientProxy.InvokeSetDriverNamebyDiscoAndLogTrace(request);

                if (hesResponse.SetDriverNamebyDisco2Result == null)
                {
                    outcome.Result = false;
                }
                else
                {
                    var orderedRequestList = protocolCodes.OrderBy(x => x);

                    var orderedResponseList = hesResponse.SetDriverNamebyDisco2Result.OrderBy(y => y);

                    bool areEqual = orderedRequestList.SequenceEqual(orderedResponseList);

                    outcome.Result = areEqual;
                }
            }
            catch (TrnResourceNotFoundException ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Cannot send Protocol codes to Terranova Hes");
                throw;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return outcome;
        }

        public virtual HesDeviceDeleteOutcomeV1 DeleteDevice(string remoteReadingId, bool forceDeletion = false)
        {
            string rawRequest = null;
            string rawResponse = null;
            DeletePDRResponse hesResponse = new();
            HesDeviceDeleteOutcomeV1 outcome = new();

            try
            {
                hesTerranovaClientProxy.OnBeforeSendRequest = message => rawRequest = message;
                hesTerranovaClientProxy.OnAfterReceiveReply = message => rawResponse = message;

                var request = new DeletePDRRequest()
                {
                    idtlt = remoteReadingId,
                    forceDelete = forceDeletion
                };

                try
                {
                    hesResponse = InvokeDeletePDR(request);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound);
                }

                if (hesResponse.DeletePDRResult)
                    outcome = HesDeviceDeleteOutcomeV1.BuildForSuccessOutcome(rawRequest, rawResponse);
                else
                {
                    var failureInfo = BuildFailureInfo(hesResponse);
                    outcome = HesDeviceDeleteOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                }
            }
            catch (TrnResourceNotFoundException ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                outcome = HesDeviceDeleteOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }
            catch (Exception ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                outcome = HesDeviceDeleteOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
            }

            return outcome;
        }

        protected SetDriverNamebyDisco2Request BuildHesProtocolCodeUpdateRequest(string disco, IEnumerable<string> protocolCodes)
        {
            var request = new SetDriverNamebyDisco2Request()
            {
                DISCO = disco,
                COSTList = protocolCodes.ToArray()
            };

            return request;
        }

        public virtual AggiornaDatiPDR2Response InvokeAggiornaDatiPDR(AggiornaDatiPDR2Request request)
        {
            // var hesResponse = hesTerranovaClientProxy.HesClient.AggiornaDatiPDR(request);
            var hesResponse = hesTerranovaClientProxy.InvokeAggiornaDatiPDRAndLogTrace(request);
            return hesResponse;
        }

        private FailureInfoV1 BuildFailureInfo(CreaPDRResponse creaPDRResponse)
        {
            return new FailureInfoV1()
            {
                Code = MapErrorCode(creaPDRResponse.errorMsg),
                Message = creaPDRResponse.message
            };
        }

        private FailureInfoV1 BuildFailureInfo(CreaPDR2Response creaPDRResponse)
        {
            return new FailureInfoV1()
            {
                Code = MapErrorCode(creaPDRResponse.errorMsg),
                Message = creaPDRResponse.message
            };
        }

        private FailureInfoV1 BuildFailureInfo(DeletePDRResponse deletePDRResponse)
        {
            return new FailureInfoV1()
            {
                Code = MdmErrorCode.CriticalError,
                Message = deletePDRResponse.message
            };
        }

        private FailureInfoV1 BuildFailureInfo(AggiornaDatiPDRResponse aggiornaDatiPDRResponse)
        {
            return new FailureInfoV1()
            {
                Code = MapErrorCode(aggiornaDatiPDRResponse.errorMsg),
                Message = aggiornaDatiPDRResponse.message
            };
        }

        private FailureInfoV1 BuildFailureInfo(AggiornaDatiPDR2Response aggiornaDatiPDRResponse)
        {
            return new FailureInfoV1()
            {
                Code = MapErrorCode(aggiornaDatiPDRResponse.errorMsg),
                Message = aggiornaDatiPDRResponse.message
            };
        }

        private string MapErrorCode(MultiLineErrorMsg? errorCode)
        {
            if (!errorCode.HasValue)
                return MdmErrorCode.CriticalClientError;

            switch (errorCode)
            {
                case MultiLineErrorMsg.IDTLTNotFound:
                case MultiLineErrorMsg.UserCodeNotFound:
                case MultiLineErrorMsg.DiscoNotFound:
                    return MdmErrorCode.UnknownDevice;

                case MultiLineErrorMsg.IDTLTAlreadyExists:
                case MultiLineErrorMsg.UserCodeAlreadyExists:
                case MultiLineErrorMsg.InternalSacIDTLTAlreadyExists:
                    return MdmErrorCode.AlreadyExistingDevice;

                case MultiLineErrorMsg.InternalSACCreateError:
                default:
                    return MdmErrorCode.CriticalClientError;
            }
        }

        private OutboundPolicyMode? MapOutboundPolicyMode(MdmCommunicationModeForElectricDevices? communicationModeForElectricDevices)
        {
            if (!communicationModeForElectricDevices.HasValue)
                return (OutboundPolicyMode?)null;

            switch (communicationModeForElectricDevices)
            {
                case MdmCommunicationModeForElectricDevices.GPRS:
                    return OutboundPolicyMode.GPRSPrimary;
                case MdmCommunicationModeForElectricDevices.GSM:
                    return OutboundPolicyMode.GSMPrimary;
                case MdmCommunicationModeForElectricDevices.PrimaryGPRSBackupGSM:
                    return OutboundPolicyMode.GPRSPrimary_GSMBackup;
                case MdmCommunicationModeForElectricDevices.AccessServer:
                    return OutboundPolicyMode.ASPrimary;
                default:
                    return (OutboundPolicyMode?)null;
            }
        }

        private DSTValue MapDaylightSavingTime(TrnDaylightSavingTime daylightSavingTime)
        {
            switch (daylightSavingTime)
            {
                case TrnDaylightSavingTime.Disabled:
                    return DSTValue.Disabled;
                case TrnDaylightSavingTime.Europe:
                    return DSTValue.Europe;
                default:
                    return DSTValue.Disabled;
            }
        }
    }
}
