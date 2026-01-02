using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers.Attachments
{
    public interface ICustomerAttachmentV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(CustomerAttachmentInfoV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(CustomerAttachmentInfoV1Filters filters, TrnReportSettingsV1 settings);

        void ValidateSearchFilters(CustomerAttachmentInfoV1Filters filters);

        TrnDataOutcome<AttachmentV1> DownloadAttachmentForApi(string id);
    }
}