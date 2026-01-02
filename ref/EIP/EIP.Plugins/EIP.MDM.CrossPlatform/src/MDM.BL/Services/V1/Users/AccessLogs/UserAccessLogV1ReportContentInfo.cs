using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.AccessLogs
{
    public class UserAccessLogV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, UserAccessLogV1Filters>
    {
        public override string DataType => MdmOperationDataType.Companies;

        public IUserAccessLogV1Service UserAccessLogService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = UserAccessLogService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}