using System;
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
        private CompanyV1 ValidateAndLoadCompanyFromWebRequest(WebStandAloneCommandRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            if (request.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            var company = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters() { CompanyId = new TrnStringArrayFilter(request.CompanyId) }, new TrnSearchSettingsV1() { MaxItems = 1 }).FirstOrDefault();

            if (company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(request.CompanyId));

            UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(company.Id);

            return company;
        }

        private CompanyV1 ValidateAndLoadCompanyFromInternalRequest(InternalStandAloneCommandRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            if (request.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            var company = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters() { CompanyId = new TrnStringArrayFilter(request.CompanyId) }, new TrnSearchSettingsV1() { MaxItems = 1 }).FirstOrDefault();

            if (company == null || company.Id.IsNullOrEmpty())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(request.CompanyId));

            return company;
        }

        private CompanyV1 ValidateAndLoadCompanyFromExternalRequest(StandAloneCommandRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (request.ExternalCompanyCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode);

            var company = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters() { ExternalId = new TrnStringArrayFilter(request.ExternalCompanyCode) }, new TrnSearchSettingsV1() { MaxItems = 1 }).FirstOrDefault();

            if (company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode.ToKvp(request.ExternalCompanyCode));

            return company;
        }

        private void ValidateWebRequest(WebStandAloneCommandRequestV1 request, string companyId)
        {
            ValidateRequestBase(request, companyId);
        }

        private void ValidateExternalRequest(StandAloneCommandRequestV1 request, string companyId)
        {
            if (request.RequestId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RequestId);

            ValidateRequestBase(request, companyId);
        }

        private void ValidateInternalRequest(InternalStandAloneCommandRequestV1 request, string companyId)
        {
            ValidateRequestBase(request, companyId);
        }

        private void ValidateRequestBase(StandAloneCommandRequestV1 request, string companyId)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!request.Code.IsSupportedCommandCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            var commandSettings = request.Code.GetCommandCodeSettings();
            if (commandSettings.IsContentMandatory)
            {
                if (request.Content.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Content);

                if (request.Content.Raw.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Raw);
            }

            if (commandSettings.IsTargetExternalIdMandatory && request.TargetExternalId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TargetExternalId);

            if (commandSettings.IsSupplyPointCodeMandatory && request.SupplyPointCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

            if (!request.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (!request.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(request.Service));

            if (!commandSettings.IsEnabledForService(request.Service.Value))
            {
                string message = "Command not enabled for the requested service";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.Service.ToKvp(request.Service));
            }

            if (request.ErpCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ErpCode);

            if (!request.Code.IsSupportedErpCodeForCommand(request.ErpCode))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ErpCode.ToKvp(request.ErpCode));

            if (!request.DueDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DueDate);

            if (request.DueDate.Value < DateTime.Now)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DueDate.ToKvp(request.DueDate));

            if (request.StartDate.HasValue)
            {
                if (request.StartDate.Value > request.DueDate.Value)
                {
                    string message = $"The Start Date cannot be later than the Due date";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.DueDate.ToKvp(request.DueDate), MdmProperty.StartDate.ToKvp(request.StartDate));
                }
            }

            ICommandContent commandContent = CommandContentV1Helper.DeserializeCommandContent(request.Service.Value, request.Code, request.Content, UnitOfWork.Context);

            var targetInfo = GetTargetInfo(request.Service.Value, request.Code, request.TargetExternalId, companyId);

            CommandContentV1Helper.ValidateContent(request.Code, request.Service.Value, commandContent, targetInfo.Item1, UnitOfWork.Context);
        }

        private Tuple<MdmHesPluginKind?, bool?> GetTargetInfo(MdmServiceKind service, string commandCode, string targetExternalId, string companyId)
        {
            MdmHesPluginKind? hes = null;
            bool? isSemiDirectDevice = null;

            switch (service)
            {
                default:
                case MdmServiceKind.Electric:
                    {
                        hes = GetHesPluginByDefaultRulesOrEnabledModuleCodes(commandCode, companyId);

                        //TODO: attivare dopo -> vedi commento sotto
                        //if (hes != null && hes.Value == MdmHesPluginKind.EnelTwoBeat && target == MdmCommandTargetKind.Meter && !deviceExternalId.IsNullOrWhiteSpace())
                        //   isSemiDirectDevice = deviceExternalId.IsSemiDirectElectricDevice();
                    }
                    break;

                case MdmServiceKind.Gas:
                    {
                        hes = MdmHesPluginKind.Terranova;
                    }
                    break;

            }

            isSemiDirectDevice = null; //TODO: togliere dopo aver concordato con Massimo il rilascio altrimenti tutti i CMO con GISS/GESIS in telegestione vengono scartati

            return new Tuple<MdmHesPluginKind?, bool?>(hes, isSemiDirectDevice);
        }

        private void ValidateBusinessRules(string companyId, StandAloneCommandRequestV1 request, bool applyModulesValidation)
        {
            if (applyModulesValidation)
            {
                var commandSettings = request.Code.GetCommandCodeSettings();

                if (!commandSettings.MandatoryModuleCodes.IsNullOrEmpty())
                {
                    var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, commandSettings.MandatoryModuleCodes.ToArray());

                    if (enabledModules.IsNullOrEmpty())
                    {
                        UnitOfWork.Framework.ThrowForAbsenceOfModule();
                    }
                }
            }
        }
    }
}