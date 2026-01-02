using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmCoreServices : IMdmCoreServices
    {
        private IMdmUnitOfWork _uow;

        private Lazy<IMdmSwSettingsServices> _settings;
        private Lazy<IMdmFrameworkServices> _framework;
        private Lazy<IMdmDeviceDiagnosticServices> _deviceDiagnostic;
        private Lazy<IMdmNotificationServices> _notifications;
        private Lazy<IMdmMasterfilesServices> _masterfiles;
        private Lazy<IMdmAccountNotificationServices> _accountNotification;
        private Lazy<IMdmSupplyPointInformationsServices> _supplyPointInformations;
        private Lazy<ITammMobileServices> _tammMobile;
        private Lazy<IMdmTelemanagementServices> _telemanagement;
        private Lazy<IRetiEnergiaServices> _retiEnergia;
        private Lazy<IMdmCommunicationsTracesServices> _communicationsTraceBuffer;

        public MdmCoreServices(IMdmDI<IMdmSwSettingsServices> settings,
                                IMdmDI<IMdmFrameworkServices> framework,
                                IMdmDI<IMdmDeviceDiagnosticServices> deviceDiagnostic,
                                IMdmDI<IMdmNotificationServices> notifications,
                                IMdmDI<IMdmMasterfilesServices> masterfiles,
                                IMdmDI<IMdmAccountNotificationServices> accountNotification,
                                IMdmDI<IMdmSupplyPointInformationsServices> supplyPointInformations,
                                IMdmDI<ITammMobileServices> tammMobile,
                                IMdmDI<IMdmTelemanagementServices> telemanagement,
                                IMdmDI<IRetiEnergiaServices> retiEnergia,
                                IMdmDI<IMdmCommunicationsTracesServices> communicationsTraceBuffer)
        {
            _settings = settings.Use(() => _uow);
            _framework = framework.Use(() => _uow);
            _deviceDiagnostic = deviceDiagnostic.Use(() => _uow);
            _notifications = notifications.Use(() => _uow);
            _masterfiles = masterfiles.Use(() => _uow);
            _accountNotification = accountNotification.Use(() => _uow);
            _supplyPointInformations = supplyPointInformations.Use(() => _uow);
            _tammMobile = tammMobile.Use(() => _uow);
            _telemanagement = telemanagement.Use(() => _uow);
            _retiEnergia = retiEnergia.Use(() => _uow);
            _communicationsTraceBuffer = communicationsTraceBuffer.Use(() => _uow);
        }

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            Use(dependency.Value);
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            _uow = dependency;
        }

        public IMdmSwSettingsServices Settings => _settings.Value;

        public IMdmFrameworkServices Framework => _framework.Value;

        public IMdmDeviceDiagnosticServices DeviceDiagnostic => _deviceDiagnostic.Value;

        public IMdmNotificationServices Notifications => _notifications.Value;

        public IMdmMasterfilesServices Masterfiles => _masterfiles.Value;

        public IMdmAccountNotificationServices AccountNotification => _accountNotification.Value;

        public IMdmSupplyPointInformationsServices SupplyPointInformations => _supplyPointInformations.Value;

        public ITammMobileServices TammMobile => _tammMobile.Value;

        public IMdmTelemanagementServices Telemanagement => _telemanagement.Value;

        public IRetiEnergiaServices RetiEnergia => _retiEnergia.Value;

        public IMdmCommunicationsTracesServices CommunicationsTraces => _communicationsTraceBuffer.Value;
    }
}
