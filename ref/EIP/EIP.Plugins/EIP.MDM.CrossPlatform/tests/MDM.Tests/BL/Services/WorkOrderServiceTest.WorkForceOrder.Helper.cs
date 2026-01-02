using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public partial class WorkOrderServiceTest
    {
        void ValidateOutcome(TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>> outcome)
        {
            AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
            AssertTrue(outcome.Data.Count() == 2);
        }

        string ValidateAndExtractEnqueueOutcome(TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>> outcome)
        {
            AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
            AssertTrue(outcome.Data.Count() == 1);

            return outcome.Data.First().Id;
        }

        string ValidateAndExtractUpdateOutcome(TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>> outcome)
        {
            AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
            AssertTrue(outcome.Data.Count() == 1);

            return outcome.Data.First().Id;
        }

        InternalWorkForceOrderV1 SearchWorkForceOrder(IWorkOrderV1Service serviceWo, string id)
        {
            var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
            var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

            Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

            var item = wfoItemsFromSearch.First();
            return item;
        }

        void ValidateDate(DateTime date1, DateTime date2)
        {
            AssertTrue(date1.Year == date2.Year);
            AssertTrue(date1.Month == date2.Month);
            AssertTrue(date1.Day == date2.Day);
            AssertTrue(date1.Hour == date2.Hour);
            AssertTrue(date1.Minute == date2.Minute);
            AssertTrue(date1.Second == date2.Second);
        }

        void ValidateWorkForceOrder(InternalWorkForceOrderV1 wfo, WebWorkForceOrderRequestV1 wfoRequest, MdmWorkForceOrderStatus? expectedStatus)
        {
            if (!expectedStatus.HasValue)
            {
                if (wfoRequest.WorkForceOperatorId.IsNullOrEmpty())
                    AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Draft);
                else
                    AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Assigned);
            }
            else
                AssertTrue(wfo.Status == expectedStatus.Value);

            AssertTrue(wfo.Code == wfoRequest.Code);
            AssertTrue(wfo.Service == wfoRequest.Service);
            AssertTrue(wfo.SupplyPointCode == wfoRequest.SupplyPointCode);
            AssertTrue(wfo.Company.Id == wfoRequest.CompanyId);
            AssertTrue(wfo.WorkForceOperator.Id == wfoRequest.WorkForceOperatorId);
            AssertTrue(!wfo.ExternalId.IsNullOrEmpty());
            AssertTrue(wfo.OperatorAssignmentDate.HasValue);
            AssertTrue(wfo.DueDate.HasValue);
            AssertTrue(wfo.RequestOperatorNote == wfoRequest.RequestOperatorNote);
        }

        void ValidateWorkForceOrder(InternalWorkForceOrderV1 wfo, WebWorkForceOrderRequestV1 request, bool isNullOrEmptyDeviceSerialNumber)
        {
            AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Assigned);
            AssertTrue(wfo.Code == request.Code);
            AssertTrue(wfo.Service == request.Service);
            if (!isNullOrEmptyDeviceSerialNumber)
                AssertTrue(wfo.DeviceSerialNumber == request.DeviceSerialNumber);
            else
                AssertTrue(wfo.DeviceSerialNumber.IsNullOrEmpty());
            AssertTrue(wfo.SupplyPointCode == request.SupplyPointCode);
            AssertTrue(wfo.Company.Id == request.CompanyId);
            AssertTrue(wfo.WorkForceOperator.Id == request.WorkForceOperatorId);
            AssertTrue(!wfo.IsWorkForceRequest);
        }

        void ValidateWfmOrder(WorkForceOrderV1 wfOrder, WebWorkForceOrderRequestV1 wfoRequest)
        {
            AssertTrue(wfOrder.Status == MdmWorkForceOrderStatus.Assigned);
            AssertTrue(wfOrder.Code == wfoRequest.Code);
            AssertTrue(wfOrder.Service == wfoRequest.Service);
            AssertTrue(wfOrder.SupplyPointCode == wfoRequest.SupplyPointCode);
            AssertTrue(wfOrder.Company.Id == wfoRequest.CompanyId);
            AssertTrue(wfOrder.WorkForceOperator.Id == wfoRequest.WorkForceOperatorId);
            AssertTrue(!wfOrder.ExternalId.IsNullOrEmpty());
            AssertTrue(wfOrder.DueDate.HasValue);
            if (wfoRequest.RequestOperatorNote.IsNullOrEmpty())
                AssertTrue(wfOrder.Note.IsNullOrEmpty());
            else
                AssertTrue(wfOrder.Note == wfoRequest.RequestOperatorNote);
        }

        void ValidateLog(List<WorkForceOrderLogV1> webApiLogs, MdmWorkForceOrderPhaseKind phase, bool expectedResult)
        {
            var log = webApiLogs.Where(x => x.PhaseKind.Value == phase).First();
            AssertTrue(log.Result == expectedResult);
            AssertTrue(!log.Description.IsNullOrEmpty());
            if (expectedResult)
                AssertTrue(log.FailureInfo == null || log.FailureInfo.Message.IsNullOrEmpty());
        }

        WebWorkForceOrderExtendedV1 LoadWebForkForceOrderExtended(IWorkOrderV1Service serviceWo, string id)
        {
            var res = serviceWo.LoadForWorkForceOrderExtendedWebApi(id, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
            var dto = res.Data.ConvertTo<WebWorkForceOrderExtendedV1>();

            return dto;
        }

        WorkForceOrderV1 DownloadWfmWorkForceOrder(IWorkOrderV1Service serviceWo, string id, string wfmOperatorId)
        {
            var res = serviceWo.SearchForWorkForceOrderWfmApi(wfmOperatorId, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>;
            var dto = res.Data.ConvertTo<IEnumerable<WorkForceOrderV1>>();

            return dto.Where(x => x.Id == id).FirstOrDefault();
        }
    }
}
