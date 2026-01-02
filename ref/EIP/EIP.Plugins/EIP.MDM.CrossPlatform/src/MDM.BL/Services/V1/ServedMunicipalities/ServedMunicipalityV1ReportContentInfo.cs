using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalities
{
    public class ServedMunicipalityV1ReportContentInfo : TrnReportContentInfo<ServedMunicipalityV1Constraints, ServedMunicipalityV1Filters>
    {
        public override string DataType => MdmOperationDataType.ServedMunicipalities;

        public IServedMunicipalityV1Service ServedMunicipalityService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = ServedMunicipalityService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}