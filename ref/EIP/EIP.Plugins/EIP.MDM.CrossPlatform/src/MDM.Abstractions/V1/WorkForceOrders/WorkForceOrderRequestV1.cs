using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkForceOrderRequestV1 : WebWorkForceOrderRequestV1
    {
        /// <summary>
        /// Work force operator note
        /// </summary>
        public string WorkForceOperatorNote { get; set; }

        /// <summary>
        /// Work force order source
        /// </summary>
        public MdmWorkForceOrderSource? Source { get; set; }

        /// <summary>
        /// Work order External Id
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Request Operator Id
        /// </summary>
        public string RequestOperatorId { get; set; }


        public WorkForceOrderRequestV1() { }

        public WorkForceOrderRequestV1(WebWorkForceOrderRequestV1 webRequest, string requestOperatorId)
        {
            Source = MdmWorkForceOrderSource.Web;
            Id = webRequest.Id;
            Code = webRequest.Code;
            SupplyPointCode = webRequest.SupplyPointCode;
            DeviceSerialNumber = webRequest.DeviceSerialNumber;
            Service = webRequest.Service;
            WorkForceOperatorId = webRequest.WorkForceOperatorId;
            CompanyId = webRequest.CompanyId;
            RequestOperatorId = requestOperatorId;
            Content = webRequest.Content;
            CreationStrategy = webRequest.CreationStrategy;
            DueDate = webRequest.DueDate;
            RequestOperatorNote = webRequest.RequestOperatorNote;
        }

        public WorkForceOrderRequestV1(WfmWorkForceOrderRequestV1 wfmRequest)
        {
            Source = MdmWorkForceOrderSource.Mobile;
            ExternalId = wfmRequest.ExternalId;
            Code = wfmRequest.Code;
            SupplyPointCode = wfmRequest.SupplyPointCode;
            DeviceSerialNumber = wfmRequest.DeviceSerialNumber;
            Service = wfmRequest.Service;
            WorkForceOperatorId = wfmRequest.WorkForceOperatorId;
            CompanyId = wfmRequest.CompanyId;
            WorkForceOperatorNote = wfmRequest.Note;
        }
    }
}
