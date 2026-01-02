using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmTracesFactory : IMdmTracesFactory
    {
        private static readonly Lazy<IMdmTracesFactory> _instance = new Lazy<IMdmTracesFactory>(() => new MdmTracesFactory());
        public static IMdmTracesFactory Instance => _instance.Value;

        protected readonly object _lock = new object();

        protected IMdmTraces _traces;

        protected MdmTracesFactory()
        {
        }

        public virtual IMdmTraces Build()
        {
            if (_traces == null)
            {
                lock (_lock)
                {
                    if (_traces == null)
                    {
                        try
                        {
                            var settings = GetSettings();

                            MdmTracesSettingsBuilder settingsBuilder = new MdmTracesSettingsBuilder(settings);

                            var builtSettings = settingsBuilder.Build();

                            MdmTracesBuilder tracesBuilder = new MdmTracesBuilder(builtSettings);
                            _traces = tracesBuilder.Build();
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            _traces = null;
                        }
                    }
                }
            }

            return _traces;
        }

        ITrnTraces ITrnTracesFactory.Build()
        {
            return Build();
        }

        public virtual void ForceReload()
        {
            lock (_lock)
            {
                _traces?.Dispose();
                _traces = null;
            }
        }

        protected virtual MdmTracesSettings GetSettings()
        {
            string eipIdn = Model.Common.EIPEnvironment.IDNs.First();

            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(MdmApplication.Current.ContextFactory.Create(eipIdn));

            MdmTracesSettings settings = uow.Framework.LoadTracesSettings();

            try
            {
                TrnTracesGuard.ThrowIfInvalid(settings, nameof(MdmTracesSettings));
            }
            catch
            {
                settings = new MdmTracesSettings
                {
                    HostId = MdmConstants.AllHostsId,
                    ServiceName = MdmConstants.TracesMdmServiceName,
                    ServiceVersion = MdmConstants.TracesMdmServiceVersion1,
                    StartValidityDate = DateTime.MinValue,
                };
            }

            return settings;
        }
    }
}