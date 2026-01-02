using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service
    {
        private InternalStandAloneCommandV1 Enqueue(CompanyV1 company, StandAloneCommandRequestV1 request, bool applyModulesValidation)
        {
            ValidateBusinessRules(company.Id, request, applyModulesValidation);

            InternalStandAloneCommandV1 iscmd = RetrieveExistingIfNeeded(company, request);

            if (iscmd == null)
            {
                var newScmd = InitializeNewStandAloneCommand(company, request);

                iscmd = _repoCommands.Create(newScmd);
            }

            return iscmd;
        }

        private InternalStandAloneCommandV1 InitializeNewStandAloneCommand(CompanyV1 company, StandAloneCommandRequestV1 request)
        {
            try
            {
                var commandSettings = CommandExtensions.GetCommandCodeSettings(request.Code);

                var requestedStandAloneCommand = new InternalStandAloneCommandV1()
                {
                    Code = request.Code,
                    Company = company,
                    ExternalCompanyCode = company.ExternalId,
                    CreationDate = DateTime.Now,
                    ExternalId = request.ExternalId,
                    TargetExternalId = request.TargetExternalId,
                    DueDate = request.DueDate.Value,
                    ErpCode = request.ErpCode,
                    Request = request,
                    LastEditingDate = DateTime.Now,
                    RequestId = request.RequestId,
                    Service = request.Service.Value,
                    StartDate = ComputeStartDateByRequest(request.StartDate),
                    SupplyPointCode = request.SupplyPointCode,
                    CreationOperatorDescription = request.OperatorDescription.IfNullOrWhiteSpace(() => UnitOfWork.Context.User.Email),
                    ErpCommunicationStatus = MdmCommandErpCommunicationStatus.Disabled,
                    Status = commandSettings.IsValidationNeeded ? MdmStandAloneCommandStatus.New : MdmStandAloneCommandStatus.Validated,
                    TargetKind = commandSettings.TargetKind,
                    PreparatoryId = request.PreparatoryId,
                };

                FillWithDefaultDataIfNeeded(requestedStandAloneCommand);

                return requestedStandAloneCommand;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to initialize new work order { request?.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger) }");
                throw;
            }
        }

        private void FillWithDefaultDataIfNeeded(InternalStandAloneCommandV1 iscmd)
        {
            try
            {
                if (!iscmd.StartDate.HasValue)
                    iscmd.StartDate = DateTime.Now;

                if (iscmd.RequestId.IsNullOrWhiteSpace())
                    iscmd.RequestId = Guid.NewGuid().ToString();

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }
        }

        private static DateTime ComputeStartDateByRequest(DateTime? requestedStartDate)
        {
            DateTime commandStartDate = requestedStartDate.HasValue && requestedStartDate.Value >= DateTime.Now ? requestedStartDate.Value : DateTime.Now;
            return commandStartDate;
        }

        private InternalStandAloneCommandV1 RetrieveExistingIfNeeded(CompanyV1 company, StandAloneCommandRequestV1 request)
        {
            InternalStandAloneCommandV1 iscmd = null;

            try
            {
                if (request.CreationStrategy.HasValue && request.CreationStrategy.Value == MdmStandAloneCommandCreationStrategy.RetrieveExistingIfAlreadyCreated && !request.ErpCode.IsNullOrWhiteSpace() && !request.RequestId.IsNullOrWhiteSpace())
                {
                    var filters = new InternalStandAloneCommandV1Filters()
                    {
                        Code = new TrnStringArrayFilter(request.Code),
                        ErpCode = new TrnStringArrayFilter(request.ErpCode),
                        RequestId = new TrnStringFilter(request.RequestId),
                        CompanyId = new TrnStringArrayFilter(company.Id),
                        Status = new TrnEnumArrayFilter<MdmStandAloneCommandStatus>(MdmStandAloneCommandStatus.New,
                        MdmStandAloneCommandStatus.ValidationInProgress,
                        MdmStandAloneCommandStatus.Validated, MdmStandAloneCommandStatus.Created, MdmStandAloneCommandStatus.Pending),
                    };
                    var iscmdItems = _repoCommands.SearchStandAloneCommands(filters, new TrnSearchSettingsV1() { MaxItems = 2 });

                    if (iscmdItems != null && iscmdItems.Count() == 1)
                    {
                        iscmd = iscmdItems.First();
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                iscmd = null;
            }

            return iscmd;
        }

        private MdmHesPluginKind? GetHesPluginByDefaultRulesOrEnabledModuleCodes(string code, string companyId)
        {
            MdmHesPluginKind? hesPlugin = null;

            if (!code.IsNullOrWhiteSpace() && !companyId.IsNullOrWhiteSpace())
            {
                var supportedPlugins = code.GetSupportedHesPluginsForCommand();

                if (supportedPlugins != null && supportedPlugins.Count() == 1)
                    hesPlugin = supportedPlugins.First();
                else
                {
                    var toVerifyModules = new List<string>();

                    if (supportedPlugins.Contains(MdmHesPluginKind.EnelTwoBeat))
                        toVerifyModules.AddRange(EnelTwoBeatStandAloneCommandsManagementModuleCodes);

                    if (supportedPlugins.Contains(MdmHesPluginKind.Atlantica))
                        toVerifyModules.AddRange(AtlanticaStandAloneCommandsManagementModuleCodes);

                    if (supportedPlugins.Contains(MdmHesPluginKind.Zecca))
                        toVerifyModules.AddRange(ZeccaStandAloneCommandsManagementModuleCodes);

                    if (supportedPlugins.Contains(MdmHesPluginKind.IBM))
                        toVerifyModules.AddRange(IBMStandAloneCommandsManagementModuleCodes);

                    var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, toVerifyModules.ToArray());

                    var enabledPluginsByModules = new List<MdmHesPluginKind>();

                    if (enabledModules.Any(x => EnelTwoBeatStandAloneCommandsManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.EnelTwoBeat);

                    if (enabledModules.Any(x => AtlanticaStandAloneCommandsManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.Atlantica);

                    if (enabledModules.Any(x => ZeccaStandAloneCommandsManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.Zecca);

                    if (enabledModules.Any(x => IBMStandAloneCommandsManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.IBM);

                    if (enabledPluginsByModules.Count == 1)
                        hesPlugin = enabledPluginsByModules.First();
                }
            }

            return hesPlugin;
        }
    }
}