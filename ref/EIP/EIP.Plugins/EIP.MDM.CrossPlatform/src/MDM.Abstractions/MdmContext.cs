using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.App;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.WebApi;
using Terranova.WebApi.App;
using Terranova.WebApi.Users;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public interface IMdmContext : ITrnWebApiContext
    {
        new IMdmApplication Application { get; }

        new MdmAppSettings Settings { get; }

        new IMdmMetricsFactory MetricsFactory { get; }

        new IMdmMetaMetricsFactory MetaMetricsFactory { get; }

        new IMdmUser User { get; }
    }

    public class MdmContext : TrnWebApiContext, IMdmContext, ITrnDIDependent<MdmAppSettings>
    {
        public MdmContext(IMdmApplication application,
                            ITrnDILazy<IMdmUser> user,
                            ITrnDILazy<ITrnResourcesService> resources,
                            ITrnDILazy<ITrnTextEncryptor> encryptor,
                            IMdmMetricsFactory metricsFactory,
                            IMdmMetaMetricsFactory metaMetricsFactory,
                            IMdmTracesFactory tracesFactory,
                            IMdmHealthFactory healthFactory,
                            ITrnLogger logger)
         : base(application,
                user,
                resources,
                encryptor,
                metricsFactory,
                metaMetricsFactory,
                tracesFactory,
                healthFactory,
                logger)
        {
        }

        public void Use(Lazy<MdmAppSettings> dependency)
        {
            Use(dependency);
        }

        public void Use(MdmAppSettings dependency)
        {
            Use(dependency);
        }

        public new IMdmApplication Application => (IMdmApplication)base.Application;

        ITrnWebApiApplication ITrnWebApiContext.Application => Application;

        public new MdmAppSettings Settings => (MdmAppSettings)base.Settings;

        public new IMdmMetricsFactory MetricsFactory => (IMdmMetricsFactory)base.MetricsFactory;

        public new IMdmMetaMetricsFactory MetaMetricsFactory => (IMdmMetaMetricsFactory)base.MetaMetricsFactory;

        public override TrnClientAppInfo Client { get; protected set; }

        public new IMdmUser User => (IMdmUser)base.User;

        ITrnWebApiUser ITrnWebApiContext.User => User;
    }
}