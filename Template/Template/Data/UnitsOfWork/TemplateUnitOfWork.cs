using Prism.Events;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.Template.Data;

namespace Terranova.CrossPlatform.Mobile.Template.UnitsOfWork
{
    public interface ITemplateUnitOfWork : ITrnMobileUnitOfWork<ITemplateContext>
    {
        Task<TrnTaskOutcome<TrnBoolOutcome>> Waiting(ITrnNavigationService navigationService, string title, string progressDescription, int secondsDuration);

        Task AcquireAndNormalizeUserAsync(ITrnMobileUser user);

        IDbService DbService { get; }

        ISecureStorageRepository SecureStorage { get; }
    }

    public abstract class TemplateUnitOfWork : TrnMobileUnitOfWork<ITemplateContext>, ITemplateUnitOfWork
    {
        private readonly SubscriptionToken _appEventSubscriptionToken;

        private readonly Lazy<IDbService> _svcDb;
        public IDbService DbService => _svcDb.Value;

        private readonly Lazy<ISecureStorageRepository> _repoSecureStorage;
        public ISecureStorageRepository SecureStorage => _repoSecureStorage.Value;

        protected TemplateUnitOfWork(ITemplateContext context,
             ITrnDIFactory<IDbService, ITemplateUnitOfWork> svcDb,
             ITrnDIFactory<ISecureStorageRepository, ITemplateUnitOfWork> repoSecureStorage)
            : base(context)
        {
            _svcDb = svcDb.CreateLazy(() => this);

            _repoSecureStorage = repoSecureStorage.CreateLazy(() => this);

            //TMBL App Events
            _appEventSubscriptionToken = context.SubscribeAppEvent(payload => ManageApplicationEvents(payload));
        }

        private void ManageApplicationEvents(TemplateAppEventPayload payload)
        {
        }

        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId)
        {
            //nothing to do here
        }

        public Task<TrnTaskOutcome<TrnBoolOutcome>> Waiting(ITrnNavigationService navigationService, string title, string progressDescription, int secondsDuration)
        {
            var outcome = navigationService.ShowProgressAsync(new TrnDelayTask(title, progressDescription, secondsDuration), this);
            return outcome;
        }

        public async Task AcquireAndNormalizeUserAsync(ITrnMobileUser user)
        {
            Context.User.Acquire(user);

            Context.User.LanguageTag.SetAsAppDomainCultures();

            await SecureStorage.SaveUserToStorageAsync(user).ConfigureAwait(false);
        }


        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                try
                {
                    Context?.UnSubscribeAppEvent(_appEventSubscriptionToken);
                }
                catch
                {
                    //nothing to do here
                }
            }
        }


    }
}