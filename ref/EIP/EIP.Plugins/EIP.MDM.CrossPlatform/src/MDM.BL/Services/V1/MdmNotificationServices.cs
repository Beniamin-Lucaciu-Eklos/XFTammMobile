using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmNotificationServices : IMdmNotificationServices
    {
        private Lazy<ISupplyPointMeterNotificationsV1Service> _svcSupplyPointMeterNotificationsV1;
        private Lazy<IErpNotificationsV1Service> _svcErpNotificationsV1;

        public ErpNotificationMainInfoV1 Create(ErpNotificationRequestV1 dto)
        {
            var dtoCreated = _svcErpNotificationsV1.Value.Create(dto);
            return dtoCreated;
        }

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            var repoErpNotifications = new Lazy<IErpNotificationV1Repository>(() => new ErpNotificationV1DbRepository());
            var repoSupplyPointMeterCommissioningMdmm = new Lazy<ISupplyPointMeterCommissioningV1Repository>(() => new SupplyPointMeterCommissioningV1MdmMRepository());
            var repoCompanySettings = new Lazy<ICompanySettingV1Repository>(() => new CompanySettingV1DbRepository());
            var repoSupplyPointMeter2GEnablingMdmW = new Lazy<ISupplyPointMeter2GEnablingV1Repository>(() => new SupplyPointMeter2GEnablingV1MdmWRepository());
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
            var repoTerranovaReadings = new Lazy<ITerranovaReadingsV1Repository>(() => new TerranovaReadingsV1Repository(wacTerranovaReadings));

            _svcSupplyPointMeterNotificationsV1 = new Lazy<ISupplyPointMeterNotificationsV1Service>(() =>
            {
                var service = new SupplyPointMeterNotificationsV1Service(repoErpNotifications.Value, repoSupplyPointMeterCommissioningMdmm.Value, repoCompanySettings.Value, repoSupplyPointMeter2GEnablingMdmW.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcErpNotificationsV1 = new Lazy<IErpNotificationsV1Service>(() =>
            {
                var service = new ErpNotificationsV1Service(repoErpNotifications.Value, repoTerranovaReadings.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }
    }
}