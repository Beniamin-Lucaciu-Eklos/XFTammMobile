using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private void ValidateExternalMassiveRequest(MassiveWorkOrderRequestV1 request, string companyId)
        {
            ValidateMassiveRequestBase(request, companyId);
        }

        private CompanyV1 ValidateAndLoadCompanyFromExternalMassiveRequest(MassiveWorkOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MassiveWorkOrderRequest);

            if (request.ExternalCompanyCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode);

            var company = SearchCompany(request);
            if (company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode.ToKvp(request.ExternalCompanyCode));

            return company;
        }

        private void ValidateWebMassiveRequest(WebMassiveWorkOrderRequestV1 request, string companyId)
        { 
            ValidateMassiveRequestBase(request, companyId);
        }

        private CompanyV1 ValidateAndLoadCompanyFromWebMassiveRequest(WebMassiveWorkOrderRequestV1 request, bool checkAccessByCompanyId = true)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MassiveWorkOrderRequest);

            if (request.CompanyId.IsNullOrWhiteSpace() && request.ExternalCompanyCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.CompanyId, MdmProperty.ExternalCompanyCode });

            if (checkAccessByCompanyId) {
                UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(request.CompanyId ?? request.ExternalCompanyCode);
            }

            var company = SearchCompany(request);
            if (company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode.ToKvp(request.ExternalCompanyCode), MdmProperty.CompanyId.ToKvp(request.CompanyId));

            return company;
        }
        private void ValidateMassiveRequestBase(MassiveWorkOrderRequestV1 request, string companyId)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MassiveWorkOrderRequest);

            if (request.WorkOrderRequests == null || request.WorkOrderRequests.Count == 0)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrderRequests);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!request.Code.IsKnownWorkOrderCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (!request.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (!request.ExecutionMode.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExecutionMode);

            if (request.ExecutionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (request.Code == MdmWorkOrderCode.Installation
                    || request.Code == MdmWorkOrderCode.Removal
                    || request.Code == MdmWorkOrderCode.Substitution
                    || request.Code == MdmWorkOrderCode.EmergencySubstitution
                    || request.Code == MdmWorkOrderCode.UnplannedSubstitution
                    || request.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                    || request.Code == MdmWorkOrderCode.Shifting)
                    throw new TrnWrongParameterException(UnitOfWork.Resources, new TrnPropertyKvp[] { MdmProperty.ExecutionMode.ToKvp(request.ExecutionMode), MdmProperty.Code.ToKvp(request.Code) });
            }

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

            if (request.ErpCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ErpCode);

            if (!AllowedErpCodes.Contains(request.ErpCode))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ErpCode.ToKvp(request.ErpCode));

            if (request.Content == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Content);

            if (request.Content.Raw.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Raw);

            object workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(request.Service.Value, request.Code, request.Content, UnitOfWork.Context);

            var targetInfo = GetTargetInfo(request.Service.Value, request.Code, null, companyId);

            ValidateContent(request.Code, request.Service.Value, request.ExecutionMode.Value, workOrderContent, targetInfo.Item1, targetInfo.Item2);
        }

        private void ValidateMassiveRequestMainInfo(WorkOrderRequestMainInfoV1 request, string workOrderCode)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrderRequests);

            if (request.SupplyPointCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

            if (workOrderCode != MdmWorkOrderCode.Installation && request.DeviceSerialNumber.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber);

        }
    }
}
