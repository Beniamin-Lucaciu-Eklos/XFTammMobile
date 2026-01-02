using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations
{
    public class SwModuleActivationInfoV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwModuleActivationInfoV1Filters>
    {
        public override string DataType => MdmOperationDataType.SwModuleActivationInfo;

        public ISwModuleActivationInfoV1Service SwModuleActivationInfoService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var language = new TrnEnumArrayFilter<TrnLanguage>(SwModuleActivationInfoService.UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault());
            var data = SwModuleActivationInfoService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}