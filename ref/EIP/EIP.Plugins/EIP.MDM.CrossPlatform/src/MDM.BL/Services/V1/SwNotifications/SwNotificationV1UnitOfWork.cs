using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwNotifications
{
    public class SwNotificationV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwNotificationV1Filters>, ISwNotificationV1UnitOfWork
    {
        private readonly Lazy<ISwNotificationV1Service> _svcSwNotificationV1;
        private readonly string _pluginCode;

        //DISPOSING avoid DI
        public SwNotificationV1UnitOfWork(string pluginCode, IMdmContext context)
            : base(context)
        {
            _pluginCode = pluginCode;

            _svcSwNotificationV1 = new Lazy<ISwNotificationV1Service>(() =>
             {
                 var repository = new SwNotificationV1DbRepository() { UnitOfWork = this };
                 var service = new SwNotificationV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwNotificationV1Service SwNotificationV1Service => _svcSwNotificationV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwNotificationV1Filters filters)
        {
            SwNotificationV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwNotificationV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwNotificationV1ReportContentInfo(_pluginCode)
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwNotificationsService = SwNotificationV1Service
            };

            return contentInfo;
        }
    }
}