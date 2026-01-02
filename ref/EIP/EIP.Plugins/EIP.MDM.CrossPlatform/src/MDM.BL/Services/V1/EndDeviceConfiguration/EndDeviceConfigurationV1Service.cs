using Microsoft.AspNet.SignalR.Hosting;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.EndDeviceConfiguration
{
    public class EndDeviceConfigurationV1Service : MdmV1Service<IMdmUnitOfWork>, IEndDeviceConfigurationV1Service, IDeviceWSSenderService
    {
        private readonly IRegisteredMeterV1Repository _repoRegisteredMeters;
        private readonly IHesPluginV1Repository _repoPlugins;
        private readonly IEndDeviceConfigurationRepositoryFactory _endDeviceConfigurationRepositoryFactory;
        private readonly IDeviceSecurityTokenRepositoryFactory _securityTokenRepositoryFactory;

        private Dictionary<string, InternalHesPluginV1> _plugins = new Dictionary<string, InternalHesPluginV1>();

        public EndDeviceConfigurationV1Service(IRegisteredMeterV1Repository repoRegisteredMeters, IHesPluginV1Repository repoPlugins,
            IEndDeviceConfigurationRepositoryFactory endDeviceConfigurationRepositoryFactory, IDeviceSecurityTokenRepositoryFactory securityTokenRepositoryFactory)
        {
            _repoRegisteredMeters = repoRegisteredMeters;
            _repoPlugins = repoPlugins;
            _endDeviceConfigurationRepositoryFactory = endDeviceConfigurationRepositoryFactory;
            _securityTokenRepositoryFactory = securityTokenRepositoryFactory;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoRegisteredMeters.UnitOfWork = UnitOfWork;
            _repoPlugins.UnitOfWork = UnitOfWork;
        }

        public virtual string GetServerFeatures(string hesPluginId)
        {
            var plugin = GetPlugin(hesPluginId);
            var result = plugin?.WSServerFeatures;

            return result;
        }

        public virtual string GetWSAddress(string hesPluginId)
        {
            var plugin = GetPlugin(hesPluginId);
            var result = plugin?.WSUrl;

            return result;
        }

        public void SendToWS(QueueCommandV1 queueCommand, string address, string messageToSend, string hesPluginId, List<MdmHesPluginKind> allowedHesPluginKind)
        {
            var plugin = GetPlugin(hesPluginId);
            if (plugin == null)
                throw new Exception($"Cannot load Hes plugin with Id: {hesPluginId}");

            if (allowedHesPluginKind.IsNullOrEmpty() || !allowedHesPluginKind.Contains(plugin.Kind))
                throw new Exception($"Plugin kind {plugin.Kind} not allowed for calls to WriteMeterRegisters");

            var outcome = WriteMeterRegisters(messageToSend, plugin);

            if (outcome == null)
            {
                var errorMessage = "Could not execute WriteMeterRegisters: null outcome";
                throw new TrnCommunicationException(errorMessage);
            }
            else if (!outcome.Result)
            {
                var errorMessage = $"WriteMeterRegisters error: [{outcome?.FailureInfo?.Code}] {outcome?.FailureInfo?.Message}\nToken Request: {outcome?.RawTokenRequest}\nToken Response: {outcome?.RawTokenResponse}\nRequest: {outcome?.RawRequest}\nResponse: {outcome?.RawResponse}";
                throw new TrnCommunicationException(errorMessage);
            }
            else 
            {
                queueCommand.EnqueuingResponse.Status = MdmCommandRequestedStatus.Completed;
                queueCommand.EnqueuingResponse.RequestAnswerDate = DateTime.Now;
                queueCommand.EnqueuingResponse.RequestAnswerContent = new CommandAnswerContentV1() {
                    Source = MdmCommandAnswerSource.EnelTwoBeatWriteMeterRegistersResponse,
                    Raw = outcome?.ResponseBody,
                    Address = address
                };
                queueCommand.EnqueuingResponse.OutcomeContent = new CommandOutcomeContentV1 { 
                    Source = MdmCommandOutcomeSource.EnelTwoBeatWriteMeterRegistersResponse, 
                    Raw = outcome?.ResponseBody, 
                    Address = address 
                };
                queueCommand.EnqueuingResponse.OutcomeDate = DateTime.Now;
            }
        }

        public virtual EndDeviceConfigurationWriteMeterRegistersOutcomeV1 WriteMeterRegisters(string messageToSend, InternalHesPluginV1 plugin)
        {
            EndDeviceConfigurationWriteMeterRegistersOutcomeV1 writeMeterRegistersOutcome;

            try
            {
                IEndDeviceConfigurationV1Repository endDeviceConfigurationRepository = _endDeviceConfigurationRepositoryFactory.Create(plugin, UnitOfWork);

                var securityInfo = GetSecuritySearchParameters(plugin);

                if (securityInfo?.GetTokenOutcome?.Result ?? false)
                {
                    writeMeterRegistersOutcome = endDeviceConfigurationRepository.WriteMeterRegisters(messageToSend, plugin.AccessTokenUserId, securityInfo);
                }
                else
                {
                    var securityFailureInfo = securityInfo?.GetTokenOutcome?.FailureInfo;
                    if (securityFailureInfo == null) {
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

            return writeMeterRegistersOutcome;
        }

        private InternalHesPluginV1 GetPlugin(string hesPluginId)
        {
            InternalHesPluginV1 plugin;
            if (!_plugins.ContainsKey(hesPluginId))
            {
                plugin = _repoPlugins.Load(hesPluginId);
                if (plugin == null)
                    return null;

                _plugins.Add(hesPluginId, plugin);
            }
            plugin = _plugins[hesPluginId];

            return plugin;
        }

        private DeviceSecurityKeysSearchParameters GetSecuritySearchParameters(InternalHesPluginV1 plugin)
        {
            DeviceSecurityKeysSearchParameters result = null;

            try
            {
                result = new DeviceSecurityKeysSearchParameters();
                result.GetTokenOutcome = GetSecurityToken(plugin);
                result.Company = UnitOfWork.Framework.LoadDefaultCommandSettings(plugin.CompanyId)?.CompanyCode;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot get security parameters needed to write meter registers: {ex.Message}");
                throw;
            }

            return result;
        }

        private DeviceSecurityTokenOnHesOutcomeV1 GetSecurityToken(InternalHesPluginV1 plugin)
        {
            try
            {
                IDeviceSecurityTokenV1Repository securityTokenRepository = _securityTokenRepositoryFactory.Create(plugin, UnitOfWork);

                var tokenResponse = securityTokenRepository.GetToken(plugin.AccessTokenUserId);

                if (tokenResponse == null)
                {
                    throw new Exception("Null security token response");
                }

                return tokenResponse;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot get EnelTwoBeat security token: {ex.Message}");
                throw;
            }
        }
    }
}