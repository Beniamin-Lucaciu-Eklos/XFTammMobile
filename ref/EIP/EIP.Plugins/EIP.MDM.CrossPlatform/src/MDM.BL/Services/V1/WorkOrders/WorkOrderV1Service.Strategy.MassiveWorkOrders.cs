using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private InternalMassiveWorkOrderV1 RetrieveExistingIfNeeded(CompanyV1 company, MassiveWorkOrderRequestV1 request)
        {
            InternalMassiveWorkOrderV1 imwo = null;

            try
            {
                var filters = new InternalMassiveWorkOrderV1Filters()
                {
                    ExternalId = new TrnStringArrayFilter(request.ExternalId),
                    ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(request.ExecutionMode.Value),
                    Code = new TrnStringArrayFilter(request.Code),
                    ErpCode = new TrnStringArrayFilter(request.ErpCode),
                    CompanyId = new TrnStringArrayFilter(company.Id),
                    Service = new TrnEnumFilter<MdmServiceKind>(request.Service),
                    Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                };
                var imwoItems = _repoMassiveWorkOrders.Search(filters, new TrnSearchSettingsV1() { MaxItems = 2 });

                if (imwoItems != null && imwoItems.Count() == 1)
                {
                    imwo = imwoItems.First();
                }

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                imwo = null;
            }

            return imwo;
        }

        private InternalMassiveWorkOrderV1 InitializeNewMassiveWorkOrder(CompanyV1 company, MassiveWorkOrderRequestV1 request, AutomaticMassiveWorkOrderElectricSettingsV1Extended automaticMassiveWorkOrderElectricSetting)
        {
            try
            {
                var requestedMassiveWorkOrder = new InternalMassiveWorkOrderV1()
                {
                    Code = request.Code,
                    Company = company,
                    CreationDate = DateTime.Now,
                    ExternalId = request.ExternalId,
                    DueDate = request.DueDate,
                    ErpCode = request.ErpCode,
                    ExecutionMode = request.ExecutionMode.Value,
                    ExternalContent = new MassiveWorkOrderExternalContentV1() { RequestBaseInfo = request },
                    LastEditingDate = DateTime.Now,
                    LinkedId = request.LinkedId,
                    CreationOperatorDescription = request.OperatorDescription,
                    Service = request.Service.Value,
                    Status = MdmMassiveWorkOrderStatus.InProgress,
                    StartDate = ComputeStartDateByRequest(request.StartDate),
                    IsCreatedByAutomaticProcedure = automaticMassiveWorkOrderElectricSetting == null ? false : true,
                    ConfigurationAutomaticMassiveWorkOrder = automaticMassiveWorkOrderElectricSetting

                };

                FillWithDefaultDataIfNeeded(requestedMassiveWorkOrder);

                return requestedMassiveWorkOrder;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to initialize new massive work order { request?.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger) }");
                throw;
            }
        }

        private void FillWithDefaultDataIfNeeded(InternalMassiveWorkOrderV1 imwo)
        {
            try
            {
                if (!imwo.StartDate.HasValue)
                {
                    if (imwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote && imwo.Code == MdmWorkOrderCode.DataReading)
                    {
                        var content = imwo.ExternalContent.RequestBaseInfo.Content.Raw.DeserializeJson<WorkOrderDataReadingContentV1>(UnitOfWork.Context);

                        if (content.Criteria == MdmDataReadingFilterMode.First)
                            imwo.StartDate = content.FromPeriod;
                        else if (content.Criteria == MdmDataReadingFilterMode.Last)
                            imwo.StartDate = content.ToPeriod ?? content.FromPeriod;
                    }

                    if (!imwo.StartDate.HasValue)
                    {
                        imwo.StartDate = DateTime.Now;
                    }
                }

                if (imwo.ExternalId.IsNullOrEmpty())
                    imwo.ExternalId = Guid.NewGuid().ToString("N");

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);

                imwo.StartDate = DateTime.Now;
            }
        }
    }
}
