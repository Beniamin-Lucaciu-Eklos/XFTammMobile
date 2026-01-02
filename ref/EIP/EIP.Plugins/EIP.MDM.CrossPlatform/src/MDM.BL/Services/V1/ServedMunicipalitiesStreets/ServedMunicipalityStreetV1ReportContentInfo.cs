using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalitiesStreets
{
    public class ServedMunicipalityStreetV1ReportContentInfo : TrnReportContentInfo<ServedMunicipalityStreetV1Constraints, ServedMunicipalityStreetV1Filters>
    {
        public override string DataType => MdmOperationDataType.ServedMunicipalitiesStreets;

        public IServedMunicipalityStreetV1Service ServedMunicipalityStreetService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = ServedMunicipalityStreetService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}