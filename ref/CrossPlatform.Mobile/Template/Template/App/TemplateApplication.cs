using Prism.Events;
using System;
using System.IO;
using Terranova.CrossPlatform.Core.Abstractions.Services;
using Terranova.CrossPlatform.Mobile.Core;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Template.Data;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplateApplication : ITrnMobileApplication
    {
        new ITrnMobilePlatformInitializer Initializer { get; }

        new ITrnPlatformService PlatformService { get; }

        ITemplateAppConfiguration Configuration { get; }

        SubscriptionToken SubscribeAppEvent(Action<TemplateAppEventPayload> action);
        void UnSubscribeAppEvent(SubscriptionToken subscriptionToken);
        void PublishAppEvent(TemplateAppEventPayload payload);

        ITrnMobileContext BuildContext();
    }

    public abstract class TemplateApplication : TrnMobileApplication<ITemplatePlatformInitializer, ITemplateApplicationEnvironment>, ITemplateApplication
    {
        protected TemplateApplication()
            : this(null)
        {
        }

        protected TemplateApplication(ITemplatePlatformInitializer initializer)
            : base(initializer)
        {
        }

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

        protected override string GetLocalizedTitle() => TemplateResourceManager.Instance.GetResource("General_AppTitle");

        public ITemplateContext BuildContext()
        {
            var databaseName = Initializer.DatabaseName;
            var databasePathFileName = Path.Combine(Environment.StorageInfo.DatabasePath.FullPath, databaseName);
            var connectionString = $"Data Source={databasePathFileName}";

            var dataContext = new TemplateDataContext(connectionString, databaseName);
            var context = new TemplateContext(this, dataContext);
            return context;
        }

        ITrnMobileContext ITemplateApplication.BuildContext()
        {
            throw new NotImplementedException();
        }

        public ITemplateAppConfiguration Configuration => Initializer.Configuration;

        ITrnMobilePlatformInitializer ITemplateApplication.Initializer => throw new NotImplementedException();
    }
}