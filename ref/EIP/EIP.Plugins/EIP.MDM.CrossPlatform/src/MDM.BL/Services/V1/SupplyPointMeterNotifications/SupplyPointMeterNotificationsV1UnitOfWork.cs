using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterCommissioning
{
    public class SupplyPointMeterNotificationsV1UnitOfWork : MdmV1UnitOfWork, IMdmUnitOfWork
    {
        private readonly Lazy<ISupplyPointMeterNotificationsV1Service> _svcSupplyPointMeterNotificationsV1;
        private readonly Lazy<ISwModuleActivationInfoV1Service> _svcSwModuleActivationV1;

        public SupplyPointMeterNotificationsV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointMeterNotificationsV1 = new Lazy<ISupplyPointMeterNotificationsV1Service>(() =>
             {
                 var repoErpNotifications = new ErpNotificationV1DbRepository() { UnitOfWork = this };
                 var repoSupplyPointMeterCommissioningMdmm = new SupplyPointMeterCommissioningV1MdmMRepository() { UnitOfWork = this };
                 var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = this };
                 var repoSupplyPointMeter2GEnablingMdmW = new SupplyPointMeter2GEnablingV1MdmWRepository() { UnitOfWork = this };

                 var service = new SupplyPointMeterNotificationsV1Service(repoErpNotifications, repoSupplyPointMeterCommissioningMdmm, repoCompanySettings, repoSupplyPointMeter2GEnablingMdmW)
                 { UnitOfWork = this };
                 return service;
             });

            _svcSwModuleActivationV1 = new Lazy<ISwModuleActivationInfoV1Service>(() =>
            {
                var repository = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = this };
                var service = new SwModuleActivationInfoV1Service(repository) { UnitOfWork = this };
                return service;
            });
        }
    }
}
