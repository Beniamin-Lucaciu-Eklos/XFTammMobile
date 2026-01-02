using EnelTwoBeatSecureTokenService;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public abstract class DeviceSecurityTokenE2BRepositoryMock : IDeviceSecurityTokenV1Repository
    {
        public static readonly string Pin = "abcd1234";
        public static readonly string WrongPinMessage = "Wrong PIN";

        public DeviceSecurityTokenE2BRepositoryMock(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
        {
            UnitOfWork = uow;
        }

        public abstract getSecurityTokenResponseData BuildTokenResponse();

        public DeviceSecurityTokenOnHesOutcomeV1 GetToken(string pin)
        {
            string rawRequest = null;
            string rawResponse = null;

            try
            {
                getSecurityTokenResponseData tokenResponse = null;

                string mdmRequestId = Guid.NewGuid().ToString(); //.Substring(0, 32);

                var getSecurityTokenRequest = new getSecurityTokenRequestData()
                {
                    user = pin,
                    requestId = mdmRequestId
                };

                rawRequest = "<soap>Mocked token request</soap>";
                rawResponse = "<soap>Mocked token response</soap>";

                if (pin != Pin)
                {
                    string message = WrongPinMessage;
                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.NoDataRetrieved, Message = message };
                    var outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                    return outcome;
                }

                tokenResponse = BuildTokenResponse();

                bool hasToken = tokenResponse != null && tokenResponse.responseStatus == getSecurityTokenResponseDataResponseStatus.OK;

                if (hasToken)
                {
                    var outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForSuccessOutcome(tokenResponse.securityToken, rawRequest, rawResponse);
                    return outcome;
                }
                else
                {
                    string message = $"No token retrieved from <mocked address>. Ws Error Code: {tokenResponse?.errorCode}. Ws Error Message: {tokenResponse?.errorMessage}";
                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.NoDataRetrieved, Message = message };
                    var outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                    return outcome;
                }
            }
            catch (Exception ex)
            {
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                var outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
        }

        public void Setup(IMdmUnitOfWork parent)
        {
            UnitOfWork = parent ?? throw new ArgumentNullException(nameof(parent));
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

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
    }

    public class DeviceSecurityTokenE2BRepositorySuccessMock : DeviceSecurityTokenE2BRepositoryMock
    {
        public static readonly string TestToken = "abcdefgfedcba";

        public DeviceSecurityTokenE2BRepositorySuccessMock(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow) : base(settings, uow)
        {
            UnitOfWork = uow;
        }

        public override getSecurityTokenResponseData BuildTokenResponse()
        {
            return new getSecurityTokenResponseData()
            {
                responseStatus = getSecurityTokenResponseDataResponseStatus.OK,
                securityToken = TestToken
            };
        }
    }

    public class DeviceSecurityTokenE2BRepositoryFailureMock : DeviceSecurityTokenE2BRepositoryMock
    {
        public DeviceSecurityTokenE2BRepositoryFailureMock(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow) : base(settings, uow)
        {
            UnitOfWork = uow;
        }

        public override getSecurityTokenResponseData BuildTokenResponse()
        {
            return new getSecurityTokenResponseData()
            {
                responseStatus = getSecurityTokenResponseDataResponseStatus.KO,
                errorCode = "TRN00",
                errorMessage = "Mocked repository set to response with KO"
            };
        }
    }
}
