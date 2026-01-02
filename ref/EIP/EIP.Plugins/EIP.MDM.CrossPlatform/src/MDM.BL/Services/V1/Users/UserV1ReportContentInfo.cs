using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users
{
    public class UserV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, UserV1Filters>
    {
        public override string DataType => MdmOperationDataType.Users;

        public IUserV1Service UserService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = UserService.SearchForReport(Filters, null, Settings);
            return data;
        }
    }
}