using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmHealthFactory : IMdmHealthFactory
    {
        private static readonly Lazy<IMdmHealthFactory> _instance = new Lazy<IMdmHealthFactory>(() => new MdmHealthFactory());
        public static IMdmHealthFactory Instance => _instance.Value;

        protected readonly object _lock = new object();

        protected IMdmHealth _health;

        private bool _forcingReload = false;

        protected MdmHealthFactory()
        {
        }

        public virtual IMdmHealth Build()
        {
            if (_health == null)
            {
                lock (_lock)
                {
                    if (_health == null)
                    {
                        try
                        {
                            var settings = GetSettings();

                            MdmHealthSettingsBuilder settingsBuilder = new MdmHealthSettingsBuilder(settings);

                            var builtSettings = settingsBuilder.Build();

                            MdmHealthBuilder healthBuilder = new MdmHealthBuilder(builtSettings);

                            // When forcing settings reload, initialize the tasks execution timing so that the health is initially OK. This avoids health problem notifications when virtual services are reconfigured
                            _health = healthBuilder.Build(_forcingReload);

                            _forcingReload = false;
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            _health = null;
                        }
                    }
                }
            }

            return _health;
        }

        ITrnHealth ITrnHealthFactory.Build()
        {
            return Build();
        }

        public virtual void ForceReload()
        {
            lock (_lock)
            {
                _health?.Dispose();
                _health = null;
                _forcingReload = true;
            }
        }

        protected virtual MdmHealthSettings GetSettings()
        {
            string eipIdn = Model.Common.EIPEnvironment.IDNs.First();

            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(MdmApplication.Current.ContextFactory.Create(eipIdn));

            MdmHealthSettings settings = uow.Framework.LoadHealthSettings();

            try
            {
                TrnHealthGuard.ThrowIfInvalid(settings, nameof(MdmHealthSettings));
            }
            catch
            {
                settings = new MdmHealthSettings
                {
                    HostId = MdmConstants.AllHostsId,
                    ServiceName = MdmConstants.TracesMdmServiceName,
                    ServiceVersion = MdmConstants.TracesMdmServiceVersion1,
                    StartValidityDate = DateTime.MinValue,
                    TaskDelayThresholdDeltaSec = MdmHealthSettings.DefaultTaskDelayThresholdDeltaSec,
                };
            }

            return settings;
        }
    }
}
