using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged
{
    public class CommunicationsTraceLoggedV1UnitOfWork : ReportV1UnitOfWork<CommunicationsTraceLoggedV1Constraints, CommunicationsTraceLoggedV1Filters>, ICommunicationsTraceLoggedV1UnitOfWork
    {
        private readonly Lazy<ICommunicationsTraceLoggedV1Service> _svcCommunicationsTraceLoggedV1;

        public CommunicationsTraceLoggedV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcCommunicationsTraceLoggedV1 = InitializeCommunicationTraceService();
        }

        public CommunicationsTraceLoggedV1UnitOfWork(IMdmUnitOfWork uow)
            : base(uow)
        {
            _svcCommunicationsTraceLoggedV1 = InitializeCommunicationTraceService();
        }

        private Lazy<ICommunicationsTraceLoggedV1Service> InitializeCommunicationTraceService()
        {
            var result = new Lazy<ICommunicationsTraceLoggedV1Service>(() =>
            {
                var repo = new CommunicationsTraceLoggedV1DbRepository() { UnitOfWork = this };
                var service = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = this };
                return service;
            });

            return result;
        }

        public ICommunicationsTraceLoggedV1Service CommunicationsTraceLoggedV1Service => _svcCommunicationsTraceLoggedV1.Value;

        protected override ITrnReportContentInfo GetReportContentInfo(CommunicationsTraceLoggedV1Constraints constraints, CommunicationsTraceLoggedV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new CommunicationsTraceLoggedV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                CommunicationsTraceLoggedV1Service = CommunicationsTraceLoggedV1Service
            };

            return contentInfo;
        }

        protected override void ValidateSearchConstraints(CommunicationsTraceLoggedV1Constraints constraints)
        {
            CommunicationsTraceLoggedV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(CommunicationsTraceLoggedV1Filters filters)
        {
            CommunicationsTraceLoggedV1Service.ValidateSearchFilters(filters);
        }

    }
}
