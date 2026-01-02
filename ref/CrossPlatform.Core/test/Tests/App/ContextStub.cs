using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.Users;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Tests.App;

namespace Terranova.CrossPlatform.Core.Tests
{
    public interface IContextStub : ITrnContext
    {
        new IApplicationStub Application { get; }

        new IMetricsFactoryStub MetricsFactory { get; }

        new IUserStub User { get; }
    }

    public class ContextStub : TrnContext, IContextStub
    {
        public ContextStub(IApplicationStub application,
                            ITrnDILazy<IUserStub> user,
                            ITrnDILazy<ITrnResourcesService> resources,
                            ITrnDILazy<ITrnTextEncryptor> encryptor,
                            IMetricsFactoryStub metricsFactory,
                            ITracesFactoryStub tracesFactory,
                            IHealthFactoryStub healthFactory,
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

        public new IApplicationStub Application => (IApplicationStub)base.Application;

        ITrnApplication ITrnContext.Application => Application;

        public new IMetricsFactoryStub MetricsFactory => (IMetricsFactoryStub)base.MetricsFactory;

        public new IUserStub User => (IUserStub)base.User;

        ITrnUser ITrnContext.User => User;

        //public string UserNameOrApplicationName => User?.Name.IfNullOrWhiteSpace(() => Options?.Name);
    }
}