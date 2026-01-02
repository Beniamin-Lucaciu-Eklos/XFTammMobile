using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModules
{
    public class SwModuleV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwModuleV1Filters>
    {
        public override string DataType => MdmOperationDataType.SwModules;

        public ISwModuleV1Service SwModuleService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var language = new TrnEnumArrayFilter<TrnLanguage>(SwModuleService.UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault());
            var data = SwModuleService.SearchForReport(Filters, language, Settings);
            return data;
        }
    }
}