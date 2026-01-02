using DBEnum;
using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork.Mocks
{
    public class EndDeviceConfigurationV1ServiceMock : EndDeviceConfigurationV1Service
    {
        private EndDeviceConfigurationRepositoryFactoryMock _endDeviceConfigurationRepositoryFactory;

        private bool _failToken;
        private bool _failWriteRegister;

        public EndDeviceConfigurationV1ServiceMock(IRegisteredMeterV1Repository repoRegisteredMeters, IHesPluginV1Repository repoPlugins,
            IEndDeviceConfigurationRepositoryFactory endDeviceConfigurationRepositoryFactory, IDeviceSecurityTokenRepositoryFactory securityTokenRepositoryFactory, bool failWS, bool failToken, bool failWriteRegister) : base(repoRegisteredMeters, repoPlugins, endDeviceConfigurationRepositoryFactory, securityTokenRepositoryFactory)
        {
            _failToken = failToken;
            _failWriteRegister = failWriteRegister;
            _endDeviceConfigurationRepositoryFactory = new EndDeviceConfigurationRepositoryFactoryMock(failWS, _failWriteRegister);
        }

        public override EndDeviceConfigurationWriteMeterRegistersOutcomeV1 WriteMeterRegisters(string messageToSend, InternalHesPluginV1 plugin)
        {
            EndDeviceConfigurationWriteMeterRegistersOutcomeV1 writeMeterRegistersOutcome;

            try
            {
                IEndDeviceConfigurationV1Repository endDeviceConfigurationRepository = _endDeviceConfigurationRepositoryFactory.Create(plugin, UnitOfWork);

                var securityInfo = new DeviceSecurityKeysSearchParameters()
                {
                    Company = "cmp",
                    GetTokenOutcome = new DeviceSecurityTokenOnHesOutcomeV1()
                    {
                        FailureInfo = _failToken ? new FailureInfoV1()
                        {
                            Code = "tknErrCode",
                            Message = "mock token error"
                        } : null,
                        RawRequest = "mocked token raw request",
                        RawResponse = "mocked token raw response",
                        Token = _failToken ? null : "testtoken",
                        Result = !_failToken
                    }
                };

                if (securityInfo?.GetTokenOutcome?.Result ?? false)
                {
                    writeMeterRegistersOutcome = endDeviceConfigurationRepository.WriteMeterRegisters(messageToSend, plugin.AccessTokenUserId, securityInfo);
                }
                else
                {
                    var securityFailureInfo = securityInfo?.GetTokenOutcome?.FailureInfo;
                    if (securityFailureInfo == null)
                    {
                        securityFailureInfo = new FailureInfoV1
                        {
                            Code = MdmErrorCode.NoDataRetrieved,
                            Message = "Could not get security info to request Write Meter Registers"
                        };
                    }
                    writeMeterRegistersOutcome = EndDeviceConfigurationWriteMeterRegistersOutcomeV1.BuildForFailedOutcome(null, securityFailureInfo, null, null);
                }

                writeMeterRegistersOutcome.RawTokenRequest = securityInfo?.GetTokenOutcome?.RawRequest;
                writeMeterRegistersOutcome.RawTokenResponse = securityInfo?.GetTokenOutcome?.RawResponse;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, EnelLogTags.EndDeviceConfiguration, EnelLogTags.WebService);
                var failureInfo = new FailureInfoV1
                {
                    Code = MdmErrorCode.NoDataRetrieved,
                    Message = ex.Message
                };

                writeMeterRegistersOutcome = EndDeviceConfigurationWriteMeterRegistersOutcomeV1.BuildForFailedOutcome(null, failureInfo, null, null);
            }

            ((EnelTwoBeatWSUnitOfWorkMock)UnitOfWork).OnWriteMeterRegisterPerformed();

            return writeMeterRegistersOutcome;
        }
    }
}
