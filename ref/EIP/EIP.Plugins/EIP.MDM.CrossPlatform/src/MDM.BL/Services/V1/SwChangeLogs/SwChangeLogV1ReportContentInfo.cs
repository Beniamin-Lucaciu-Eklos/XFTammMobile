using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwChangeLogs
{
    public class SwChangeLogV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwChangeLogV1Filters>
    {
        public override string DataType => MdmOperationDataType.SwChangeLog;

        public ISwChangeLogV1Service SwChangeLogService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var language = new TrnEnumArrayFilter<TrnLanguage>(SwChangeLogService.UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault());
            var data = SwChangeLogService.SearchForReport(Filters, language, Settings);
            return data;
        }
    }
}