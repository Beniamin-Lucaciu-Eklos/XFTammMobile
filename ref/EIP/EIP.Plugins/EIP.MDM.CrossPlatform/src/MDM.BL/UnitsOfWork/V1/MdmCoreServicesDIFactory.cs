using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;

namespace Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1
{
    public class MdmCoreServicesDIFactory : IMdmCoreServicesDIFactory
    {
        public Lazy<IMdmCoreServices> Use(Func<IMdmUnitOfWork> uow)
        {
            return new Lazy<IMdmCoreServices>(() =>
            {
                IMdmDI<IMdmSwSettingsServices> settings = new MdmDIFunc<IMdmSwSettingsServices>(() =>
                {
                    var repoSwSetting = new Lazy<ISwSettingV1Repository>(() => new SwSettingV1DbRepository());
                    return new SwSettingV1Service(repoSwSetting.Value);
                });

                IMdmDI<IMdmFrameworkServices> framework = new MdmDIFunc<IMdmFrameworkServices>(() => new MdmFrameworkServices());
                IMdmDI<IMdmDeviceDiagnosticServices> deviceDiagnostic = new MdmDIFunc<IMdmDeviceDiagnosticServices>(() => new MdmDeviceDiagnosticServices());
                IMdmDI<IMdmNotificationServices> notifications = new MdmDIFunc<IMdmNotificationServices>(() => new MdmNotificationServices());
                IMdmDI<IMdmMasterfilesServices> masterfiles = new MdmDIFunc<IMdmMasterfilesServices>(() => new MdmMasterfilesServices());
                IMdmDI<IMdmAccountNotificationServices> accountNotification = new MdmDIFunc<IMdmAccountNotificationServices>(() => new MdmAccountNotificationServices());
                IMdmDI<IMdmSupplyPointInformationsServices> supplyPointInformations = new MdmDIFunc<IMdmSupplyPointInformationsServices>(() => new MdmSupplyPointInformationsServices());
                IMdmDI<ITammMobileServices> tammMobile = new MdmDIFunc<ITammMobileServices>(() => new TammMobileServices());
                IMdmDI<IMdmTelemanagementServices> telemanagement = new MdmDIFunc<IMdmTelemanagementServices>(() => new MdmTelemanagementServices());
                IMdmDI<IRetiEnergiaServices> retiEnergia = new MdmDIFunc<IRetiEnergiaServices>(() => new RetiEnergiaServices());
                IMdmDI<IMdmCommunicationsTracesServices> communicationsTraceBuffer = new MdmDIFunc<IMdmCommunicationsTracesServices>(() => new MdmCommunicationsTracesServices());

                var coreServices = new MdmCoreServices(settings, framework, deviceDiagnostic, notifications, masterfiles, accountNotification, supplyPointInformations, tammMobile, telemanagement, retiEnergia, communicationsTraceBuffer);
                coreServices.Use(new Lazy<IMdmUnitOfWork>(() => uow()));
                return coreServices;
            });
        }
    }
}
