using Prism.Events;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Security;
using Terranova.CrossPlatform.Mobile.Core;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.Users;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{
    public interface ITemplateContext : ITrnMobileContext, ITrnClearable<ITemplateContext>
    {
        new ITemplateApplication Application { get; }

        new ITemplateAppConfiguration Configuration { get; }


        SubscriptionToken SubscribeAppEvent(Action<TemplateAppEventPayload> action);
        void UnSubscribeAppEvent(SubscriptionToken subscriptionToken);
        void PublishAppEvent(TemplateAppEventPayload payload);

    }

    public class TemplateContext : TrnMobileContext, ITemplateContext
    {

        public TemplateContext(Lazy<ITrnMobileUser> user,
                            Lazy<ITemplateApplication> application,
                            Lazy<ITrnDataSupport> dataSupport,
                            Lazy<ITrnLogger> logger,
                            Lazy<IEventAggregator> eventAggregator)
            : base(new Lazy<ITrnMobileApplication>(() => application.Value),
                    user,
                    dataSupport,
                    new Lazy<ITrnResourceManager>(() => TemplateResourceManager.Instance),
                    new Lazy<ITrnTextEncryptor>(() => TrnUnsecureClearTextEncryptor.Instance),
                    logger,
                    eventAggregator)
        {
            Client = new TrnClientAppInfo();
            //ISchedulerFactory sf = new StdSchedulerFactory();
            //Scheduler = sf.GetScheduler().Result;
            //Scheduler.Start().Wait();
        }

        public new ITemplateApplication Application => (ITemplateApplication)base.Application;

        public new ITemplateAppConfiguration Configuration => (ITemplateAppConfiguration)base.Configuration;

        public override TrnClientAppInfo Client { get; protected set; }

        //public IScheduler Scheduler { get; }

        public virtual SubscriptionToken SubscribeAppEvent(Action<TemplateAppEventPayload> action)
        {
            return EventAggregator.GetEvent<TemplateAppEvent>().Subscribe(action);
        }

        public virtual void UnSubscribeAppEvent(SubscriptionToken subscriptionToken)
        {
            EventAggregator.GetEvent<TemplateAppEvent>().Unsubscribe(subscriptionToken);
        }

        public virtual void PublishAppEvent(TemplateAppEventPayload payload)
        {
            EventAggregator.GetEvent<TemplateAppEvent>().Publish(payload);
        }

        public ITemplateContext Clear()
        {
            User.Clear();

            return this;
        }


    }
}
