using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers.Attachments
{
    public interface ICustomerAttachmentV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, CustomerAttachmentInfoV1Filters>
    {
        ICustomerAttachmentV1Service CustomerAttachmentV1Service { get; }
        IReportV1Service ReportV1Service { get; }
    }
}
