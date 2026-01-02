using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwNotifications
{
    public class SwNotificationV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwNotificationV1Filters>
    {
        public SwNotificationV1ReportContentInfo(string pluginCode)
        {
            PluginCode = pluginCode;
        }

        public override string DataType => MdmOperationDataType.SwNotifications;

        public string PluginCode { get; set; }

        public ISwNotificationV1Service SwNotificationsService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SwNotificationsService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}