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
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public abstract class DeviceSecurityKeysE2BRepositoryMock : IDeviceSecurityKeysV1Repository
    {
        public IMdmUnitOfWork UnitOfWork { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        ITrnUnitOfWork ITrnRepository.UnitOfWork => throw new NotImplementedException();

        protected bool _isSecure;

        public DeviceSecurityKeysE2BRepositoryMock(bool isSecure, MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
        {
            _isSecure = isSecure;
        }

        public abstract EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponse GetMockedResponse();

        public DeviceSecurityKeysSearchOnHesOutcomeV1 SearchKeys(string remoteReadingId, TrnEnumArrayFilter<MdmSecurityKeyKind> keyKinds, DeviceSecurityKeysSearchParameters securityParameters = null)
        {
            string rawRequest = null;
            string rawResponse = null;

            try
            {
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
                    rawRequest = "<soap>Mocked SOAP request to E2B</soap>";
                    rawResponse = "<soap>Mocked SOAP response from E2B</soap>";

                    hesKeys = GetMockedResponse();
                }
                catch (Exception ex)
                {
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound, additionalInformations: () => $"Cannot complete the queryMeterKey request to EnelTwoBeat: {ex.Message}");
                }

                List<SecurityKeyV1> keys = new List<SecurityKeyV1>();

                bool hasKeys = hesKeys != null && hesKeys.result == EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponseResult.OK;

                if (hasKeys)
                {
                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.Installer))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(hesKeys.encryptedMeterSecurityKey2, MdmSecurityKeyKind.Installer));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.K2))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(hesKeys.encryptedMeterSecurityKey2, MdmSecurityKeyKind.K2));

                    if (!keyKinds.IsApplicable() || keyKinds.Value.Contains(MdmSecurityKeyKind.K1))
                        keys.Add(DeviceSecurityKeysV1HesHelper.MapSecurityKeyV1(hesKeys.encryptedMeterSecurityKey1, MdmSecurityKeyKind.K1));

                    var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForSuccessOutcome(keys, rawRequest, rawResponse);
                    return outcome;
                }
                else
                {
                    string message = $"No data retrieved for {remoteReadingId} from <mocked address>. Ws Error Code: {hesKeys?.errorCode}. Ws Error Message: {hesKeys?.errorReason}";
                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.NoDataRetrieved, Message = message };
                    var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                    return outcome;
                }

            }
            catch (TrnResourceNotFoundException ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
            catch (Exception ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                var outcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
        }

        public DeviceSecurityKeysImportOnHesOutcomeV1 Import(DeviceSecurityKeysFileColumns rowFile)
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
            filters = filters ?? new DeviceSecurityKeysV1Filters();

            string deviceSerialNumber = filters.DeviceSerialNumber.IsApplicable() && filters.DeviceSerialNumber.Mode == TrnFilterMode.Equal ? filters.DeviceSerialNumber.Value : null;

            return ComputeRemoteReadingId(deviceSerialNumber, null);
        }

        public string ComputeRemoteReadingId(string deviceSerialNumber, string protocolCode)
        {
            return deviceSerialNumber;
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
    }

    public class DeviceSecurityKeysE2BRepositorySuccessMock : DeviceSecurityKeysE2BRepositoryMock
    {
        public static readonly string TestKey1 = "abcd-efghi";
        public static readonly string TestKey2 = "lmno-pqrst";

        public DeviceSecurityKeysE2BRepositorySuccessMock(bool isSecure, MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow) : base(isSecure, settings, uow)
        {
        }

        public override EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponse GetMockedResponse()
        {
            var response = new EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponse()
            {
                company = "TerranovaSoftware",
                encryptedMeterSecurityKey1 = TestKey1,
                encryptedMeterSecurityKey2 = TestKey2,
                result = EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponseResult.OK
            };

            return response;
        }
    }

    public class DeviceSecurityKeysE2BRepositoryFailureMock : DeviceSecurityKeysE2BRepositoryMock
    {
        public DeviceSecurityKeysE2BRepositoryFailureMock(bool isSecure, MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow) : base(isSecure, settings, uow)
        {
        }

        public override EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponse GetMockedResponse()
        {
            var response = new EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponse()
            {
                company = "TerranovaSoftware",
                errorCode = "TRN1",
                errorReason = "Mockup set to response with an error",
                result = EnelTwoBeatQueryKeyService1_1.queryMeterKeyResponseResult.ERROR
            };

            return response;
        }
    }
}
