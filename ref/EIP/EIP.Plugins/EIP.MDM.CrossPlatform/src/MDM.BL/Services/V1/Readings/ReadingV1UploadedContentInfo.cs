using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings
{
    public class ReadingV1UploadedContentInfo : TrnReportContentInfo<ReadingV1Constraints, ReadingImportV1Filters>
    {
        public override string DataType => MdmOperationDataType.Readings;

        public IReadingV1Service ReadingService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = ReadingService.SearchReadingUploadedForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}