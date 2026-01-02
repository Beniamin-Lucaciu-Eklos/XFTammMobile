using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints
{
    public class SupplyPointV1UnitOfWork : ReportV1UnitOfWork<SupplyPointV1Constraints, SupplyPointV1Filters>, ISupplyPointV1UnitOfWork
    {
        private Lazy<ISupplyPointV1Service> _svcSupplyPointV1;

        public SupplyPointV1UnitOfWork(IMdmUnitOfWork parent)
                : base(parent)
        {
        }
        public SupplyPointV1UnitOfWork(IMdmContext context)
            : base(context)
        {
           
        }
        protected override void Initialize()
        {
            base.Initialize();
            _svcSupplyPointV1 = new Lazy<ISupplyPointV1Service>(() =>
            {
                var repoSupplyPoint = new SupplyPointV1DbRepository() { UnitOfWork = this };
                var repoServedMunicipality = new ServedMunicipalityV1DbRepository() { UnitOfWork = this };
                var repoServedMunicipalityStreet = new ServedMunicipalityStreetV1DbRepository() { UnitOfWork = this };
                var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var service = new SupplyPointV1Service(repoSupplyPoint, repoServedMunicipality, repoServedMunicipalityStreet, repoEventTrigger)
                { UnitOfWork = this };
                return service;
            });
        }
        public ISupplyPointV1Service SupplyPointV1Service => _svcSupplyPointV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointV1Constraints constraints)
        {
            SupplyPointV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(SupplyPointV1Filters filters)
        {
            SupplyPointV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointService = SupplyPointV1Service
            };

            return contentInfo;
        }
    }
}
