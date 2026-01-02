using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceDataReadingOrders;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOrders
{
    public class MassiveWorkForceDataReadingOrderV1UnitOfWork : ReportV1UnitOfWork<TrnConstraints, MassiveWorkForceDataReadingOrderV1Filters>, IMassiveWorkForceDataReadingOrderV1UnitOfWork
    {
        private Lazy<IMassiveWorkForceDataReadingOrderV1Service> _svcWorkForceDataReadingOrderV1;

        public MassiveWorkForceDataReadingOrderV1UnitOfWork(IMdmUnitOfWork parent)
        : base(parent)
        {
        }

        public MassiveWorkForceDataReadingOrderV1UnitOfWork(IMdmContext context) : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcWorkForceDataReadingOrderV1 = new Lazy<IMassiveWorkForceDataReadingOrderV1Service>(() =>

            {
                var repo = new MassiveWorkForceDataReadingOrderV1DbRepository() { UnitOfWork = this };
                var repoReadingRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                var service = new MassiveWorkForceDataReadingOrderV1Service(repo, repoReadingRawData) { UnitOfWork = this };
                return service;
            });
        }

        public IMassiveWorkForceDataReadingOrderV1Service WorkForceDataReadingOrderV1Service => _svcWorkForceDataReadingOrderV1.Value;

        protected override void ValidateSearchConstraints(TrnConstraints constraints)
        {
            WorkForceDataReadingOrderV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(MassiveWorkForceDataReadingOrderV1Filters filters)
        {
            WorkForceDataReadingOrderV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(TrnConstraints constraints, MassiveWorkForceDataReadingOrderV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new MassiveWorkForceDataReadingOrderV1ContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                WorkForceDataReadingOrderV1Service = WorkForceDataReadingOrderV1Service
            };

            return contentInfo;
        }
    }
}