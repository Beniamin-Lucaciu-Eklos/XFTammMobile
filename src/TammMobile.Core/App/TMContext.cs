using System;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.MVVM.Events;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core;

public interface ITMContext : ITrnMobileContext, ITrnClearServiceAsync<ITMContext>
{
    new ITMApplication Application { get; }

    SubscriptionToken SubscribeAppEvent(Action<TMAppEventPayload> action);

    void UnSubscribeAppEvent(SubscriptionToken subscriptionToken);

    void PublishAppEvent(TMAppEventPayload payload);

    IDeviceCommContext Comm { get; }

    ITMStage Stage { get; }

    void SwitchStage(TMStageKind kind, TammMobileHandHeldRequestSource requestSource);
}

public class TMContext : TrnMobileContext, ITMContext
{
    public static readonly TrnLanguage DefaultUserLanguage = System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName switch
    {
        "it" => TrnLanguage.IT,
        "es"=> TrnLanguage.ES,
        _ => TrnLanguage.EN
    };

    private readonly TMStage _stage;

    public TMContext(ITMApplication application,
                        ITrnDILazy<ITrnMobileUser> user,
                        ITrnDILazy<ITrnResourcesService> resources,
                        ITrnDILazy<ITrnTextEncryptor> encryptor,
                        ITMMetricsFactory metricsFactory,
                        ITMTracesFactory tracesFactory,
                        ITMHealthFactory healthFactory,
                        ITrnDILazy<IEventAggregator> eventAggregator,
                        IDeviceCommContext commContext,
                        ITrnLogger logger,
                        IServiceProvider serviceProvider)
        : base(application, user, resources, encryptor, metricsFactory, tracesFactory, healthFactory, eventAggregator, logger, serviceProvider)
    {
        Comm = commContext;
        _stage = new TMStage(nameof(TMContext), user.Value, logger);
    }

    public void SwitchStage(TMStageKind kind, TammMobileHandHeldRequestSource requestSource)
    {
        _stage.Switch(kind, requestSource);
    }

    public async Task<ITMContext> ClearAsync()
    {
        User.Clear();

        User.LanguageTag = DefaultUserLanguage.ToLanguageTag();

        User.LanguageTag.SetAsAppDomainCultures();

        _stage.Clear();

        await Comm.ForgetAdaptersAndProxiesAsync().ConfigureAwait(false);

        return this;
    }

    public new ITMApplication Application => (ITMApplication)base.Application;

    public virtual SubscriptionToken SubscribeAppEvent(Action<TMAppEventPayload> action)
    {
        return EventAggregator.GetEvent<TMAppEvent>().Subscribe(action);
    }

    public virtual void UnSubscribeAppEvent(SubscriptionToken subscriptionToken)
    {
        EventAggregator.GetEvent<TMAppEvent>().Unsubscribe(subscriptionToken);
    }

    public virtual void PublishAppEvent(TMAppEventPayload payload)
    {
        EventAggregator.GetEvent<TMAppEvent>().Publish(payload);
    }

    public IDeviceCommContext Comm { get; }

    public ITMStage Stage => _stage;
}