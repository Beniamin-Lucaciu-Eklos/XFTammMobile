using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.Rejected
{
    public class LoadProfileRejectedV1ReportContentInfo : TrnReportContentInfo<LoadProfileRejectedV1Constraints, LoadProfileRejectedV1Filters>
    {
        public override string DataType => MdmOperationDataType.LoadProfileRejected;

        public ILoadProfileRejectedV1Service LoadProfileRejectedService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = LoadProfileRejectedService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}