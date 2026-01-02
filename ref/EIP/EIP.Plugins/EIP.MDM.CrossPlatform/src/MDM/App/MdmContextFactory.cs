using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.App;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmContextFactory : IMdmContextFactory
    {
        protected readonly IMdmApplication _application;
        protected readonly Lazy<ITrnResourcesService> _resources;
        protected readonly Lazy<ITrnTextEncryptor> _encryptor;
        protected readonly Lazy<ITrnLogger> _logger;
        protected readonly IMdmDataSupportFactory _dataSupportFactory;
        protected readonly IMdmMetricsFactory _metricsFactory;
        protected readonly IMdmMetaMetricsFactory _metaMetricsFactory;
        protected readonly IMdmTracesFactory _tracesFactory;
        protected readonly IMdmHealthFactory _healthFactory;
        protected readonly Lazy<IMdmUser> _user;

        public MdmContextFactory(IMdmApplication application,
                                    Lazy<ITrnResourcesService> resources,
                                    Lazy<ITrnTextEncryptor> encryptor,
                                    Lazy<ITrnLogger> logger,
                                    IMdmDataSupportFactory dataSupportFactory,
                                    IMdmMetricsFactory metricsFactory,
                                    IMdmMetaMetricsFactory metaMetricsFactory,
                                    IMdmTracesFactory tracesFactory,
                                    IMdmHealthFactory healthFactory,
                                    Lazy<IMdmUser> user)
        {
            _application = application;
            _resources = resources;
            _encryptor = encryptor;
            _logger = logger;
            _dataSupportFactory = dataSupportFactory;
            _metricsFactory = metricsFactory;
            _metaMetricsFactory = metaMetricsFactory;
            _tracesFactory = tracesFactory;
            _healthFactory = healthFactory;
            _user = user;
        }

        public virtual IMdmContext Create(string eipIdn)
        {
            var dataSupport = _dataSupportFactory.Create(eipIdn);

            var context = BuildContext(_application, _resources, _encryptor, _logger, _metricsFactory, _metaMetricsFactory, _tracesFactory, _healthFactory, _user, dataSupport);

            return context;
        }

        protected virtual IMdmContext CreateCore(ITrnDataSupportSettings dataSupportSettings,
                                                    Lazy<ITrnTextEncryptor> encryptor,
                                                    Lazy<ITrnLogger> logger,
                                                    Lazy<IMdmUser> user)
        {
            var dataSupport = _dataSupportFactory.Create(dataSupportSettings);

            var context = BuildContext(_application, _resources, encryptor, logger, _metricsFactory, _metaMetricsFactory, _tracesFactory, _healthFactory, user, dataSupport);

            return context;
        }

        protected virtual IMdmContext CreateCore(Lazy<ITrnDataSupport> dataSupport,
                                                    Lazy<ITrnTextEncryptor> encryptor,
                                                    Lazy<ITrnLogger> logger,
                                                    Lazy<IMdmUser> user)
        {
            var context = BuildContext(_application, _resources, encryptor, logger, _metricsFactory, _metaMetricsFactory, _tracesFactory, _healthFactory, user, dataSupport);

            return context;
        }

        protected static MdmContext BuildContext(IMdmApplication application,
                                                    Lazy<ITrnResourcesService> resources,
                                                    Lazy<ITrnTextEncryptor> encryptor,
                                                    Lazy<ITrnLogger> logger,
                                                    IMdmMetricsFactory metricsFactory,
                                                    IMdmMetaMetricsFactory metaMetricsFactory,
                                                    IMdmTracesFactory tracesFactory,
                                                    IMdmHealthFactory healthFactory,
                                                    Lazy<IMdmUser> user,
                                                    Lazy<ITrnDataSupport> dataSupport
            )
        {
            var context = new MdmContext
            (
                application,
                resources,
                encryptor,
                logger,
                metricsFactory,
                metaMetricsFactory,
                tracesFactory,
                healthFactory,
                user
            );

            context.Inject(new Lazy<MdmAppSettings>(() => application.Settings.Clone()));
            context.Inject(dataSupport);

            return context;
        }
    }
}