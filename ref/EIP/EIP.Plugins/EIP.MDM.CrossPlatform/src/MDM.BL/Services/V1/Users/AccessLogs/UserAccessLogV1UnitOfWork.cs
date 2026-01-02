using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.AccessLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.AccessLogs;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.AccessLog
{
    public class UserAccessLogV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, UserAccessLogV1Filters>, IUserAccessLogV1UnitOfWork
    {
        private readonly Lazy<IUserAccessLogV1Service> _svcUserAccessLogV1;

        public UserAccessLogV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcUserAccessLogV1 = new Lazy<IUserAccessLogV1Service>(() =>
            {
                var repoUserAccessLogs = new UserAccessLogV1EIPRepository() { UnitOfWork = this };
                var repoUsers = new UserV1DbRepository() { UnitOfWork = this };
                var service = new UserAccessLogV1Service(repoUserAccessLogs, repoUsers) { UnitOfWork = this };
                return service;
            });
        }

        public IUserAccessLogV1Service UserAccessLogV1Service => _svcUserAccessLogV1.Value;


        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(UserAccessLogV1Filters filters)
        {
            UserAccessLogV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, UserAccessLogV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new UserAccessLogV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                UserAccessLogService = UserAccessLogV1Service
            };

            return contentInfo;
        }
    }
}
