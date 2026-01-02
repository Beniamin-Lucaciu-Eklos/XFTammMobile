using System;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;

namespace Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork
{
    public interface IMdmUnitOfWork : ITrnUnitOfWork<IMdmContext>
    {
        new IMdmContext Context { get; }
        new IMdmMetrics Metrics { get; }
        IMdmMetaMetrics MetaMetrics { get; }
        new IMdmTraces Traces { get; }
        new IMdmHealth Health { get; }

        IMdmSwSettingsServices Settings { get; }
        IMdmFrameworkServices Framework { get; }
        IMdmDeviceDiagnosticServices DeviceDiagnostic { get; }
        IMdmMasterfilesServices Masterfiles { get; }
        IMdmNotificationServices Notifications { get; }
        IMdmAccountNotificationServices AccountNotification { get; }
        IMdmSupplyPointInformationsServices SupplyPointInformations { get; }
        ITammMobileServices TammMobile { get; }
        IMdmTelemanagementServices Telemanagement { get; }
        IRetiEnergiaServices RetiEnergia { get; }
        IMdmCommunicationsTracesServices CommunicationsTraceBuffer { get; }
    }

    public abstract class MdmUnitOfWork : TrnUnitOfWork<IMdmContext>, IMdmUnitOfWork
    {
        private readonly Lazy<IMdmCoreServices> _coreServices;

        protected MdmUnitOfWork(IMdmUnitOfWork parent,
                                IMdmCoreServicesDIFactory coreServices)
        {
            Use(parent);

            _coreServices = coreServices.Use(() => this);
        }

        protected MdmUnitOfWork(IMdmContext context,
                                IMdmCoreServicesDIFactory coreServices)
        {
            Use(context);

            _coreServices = coreServices.Use(() => this);
        }

        public IMdmSwSettingsServices Settings => _coreServices.Value.Settings;

        public IMdmFrameworkServices Framework => _coreServices.Value.Framework;

        public IMdmDeviceDiagnosticServices DeviceDiagnostic => _coreServices.Value.DeviceDiagnostic;

        public IMdmNotificationServices Notifications => _coreServices.Value.Notifications;

        public IMdmMasterfilesServices Masterfiles => _coreServices.Value.Masterfiles;

        public IMdmAccountNotificationServices AccountNotification => _coreServices.Value.AccountNotification;

        public IMdmSupplyPointInformationsServices SupplyPointInformations => _coreServices.Value.SupplyPointInformations;

        public ITammMobileServices TammMobile => _coreServices.Value.TammMobile;

        public IMdmTelemanagementServices Telemanagement => _coreServices.Value.Telemanagement;

        public IRetiEnergiaServices RetiEnergia => _coreServices.Value.RetiEnergia;

        public IMdmCommunicationsTracesServices CommunicationsTraceBuffer => _coreServices.Value.CommunicationsTraces;

        IMdmContext IMdmUnitOfWork.Context => Context;

        public new IMdmMetrics Metrics => (IMdmMetrics)base.Metrics;

        public new IMdmMetaMetrics MetaMetrics => (IMdmMetaMetrics)base.MetaMetrics;

        public new IMdmTraces Traces => (IMdmTraces)base.Traces;

        public new IMdmHealth Health => (IMdmHealth)base.Health;
    }
}