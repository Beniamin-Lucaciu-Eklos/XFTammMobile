using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.Users;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Abstractions.App;
using Terranova.Tamm.SharedLibraries.Test.App;

namespace Terranova.Tamm.SharedLibraries.Test
{
    public interface ITslContextStub : ITslContext
    {
        new ITslApplicationFake Application { get; }

        new IMetricsFactoryStub MetricsFactory { get; }

        new ITslUser User { get; }
    }

    public class TslContext : TrnContext, ITslContextStub
    {
        public TslContext(ITslApplicationFake application,
                            ITrnDILazy<ITslUser> user,
                            ITrnDILazy<ITrnResourcesService> resources,
                            ITrnDILazy<ITrnTextEncryptor> encryptor,
                            IMetricsFactoryStub metricsFactory,
                            ITracesFactoryStub tracesFactory,
                            ITslHealthFactory healthFactory,
                            ITrnLogger logger,
                            IServiceProvider serviceProvider)
         : base(application,
                user,
                resources,
                encryptor,
                metricsFactory,
                tracesFactory,
                healthFactory,
                logger,
                serviceProvider)
        {
        }

        public new ITslApplicationFake Application => (ITslApplicationFake)base.Application;

        ITslApplication Tamm.Abstractions.App.ITslContext.Application => Application;

        ITrnApplication ITrnContext.Application => Application;

        public new IMetricsFactoryStub MetricsFactory => (IMetricsFactoryStub)base.MetricsFactory;

        public new ITslUser User => (ITslUser)base.User;

        ITrnUser ITrnContext.User => User;
    }
}