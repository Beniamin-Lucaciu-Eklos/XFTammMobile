using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers.Attachments
{
    public class CustomerAttachmentV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, CustomerAttachmentInfoV1Filters>
    {
        public override string DataType => MdmOperationDataType.CustomerAttachments;

        public ICustomerAttachmentV1Service CustomerAttachmentService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = CustomerAttachmentService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}