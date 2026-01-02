using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.MVVM.Events;

namespace Terranova.CrossPlatform.Mobile.Core;

public interface ITrnMobileContext : ITrnContext
{
    new ITrnMobileApplication Application { get; }

    IEventAggregator EventAggregator { get; }

    new ITrnMobileUser User { get; }

    bool CanGoBack { get; set; }
}

public class TrnMobileContextChangeEventArgs : EventArgs
{
    public TrnMobileContextChangeEventArgs(ITrnMobileContext context)
    {
        Context = context;
    }

    public virtual ITrnMobileContext Context { get; }
}

public abstract class TrnMobileContext : TrnContext, ITrnMobileContext
{
    private readonly ITrnDILazy<IEventAggregator> _eventAggregator;

    protected TrnMobileContext(ITrnMobileApplication application,
                                ITrnDILazy<ITrnMobileUser> user,
                                ITrnDILazy<ITrnResourcesService> resources,
                                ITrnDILazy<ITrnTextEncryptor> encryptor,
                                ITrnMetricsFactory metricsFactory,
                                ITrnTracesFactory tracesFactory,
                                ITrnHealthFactory healthFactory,
                                ITrnDILazy<IEventAggregator> eventAggregator,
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
        _eventAggregator = eventAggregator;

        Initialize();
    }

    protected virtual void Initialize()
    {
        CanGoBack = true;
    }

    public new ITrnMobileApplication Application => (ITrnMobileApplication)base.Application;

    public IEventAggregator EventAggregator => _eventAggregator.Value;

    public new ITrnMobileUser User => (ITrnMobileUser)base.User;

    public virtual bool CanGoBack { get; set; }
}