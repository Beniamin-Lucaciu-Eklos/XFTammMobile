using Prism.Events;
using Prism.Services.Dialogs;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Extensions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Users;

namespace Terranova.CrossPlatform.Mobile.Template.UnitsOfWork
{
    public interface ITemplateUnitOfWork : ITrnMobileUnitOfWork<ITemplateContext>
    {
        Task<TrnTaskOutcome<TrnBoolOutcome>> Waiting(IDialogService dialogService, string title, string progressDescription, int secondsDuration);

        Task AcquireUserAsync(ITrnMobileUser user);
    }

    public abstract class TemplateUnitOfWork : TrnMobileUnitOfWork<ITemplateContext>, ITemplateUnitOfWork
    {
        private readonly SubscriptionToken _appEventSubscriptionToken;

        protected TemplateUnitOfWork(ITemplateContext context)
            : base(context)
        {
        }

        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId)
        {
            //nothing to do here
        }

        public Task<TrnTaskOutcome<TrnBoolOutcome>> Waiting(IDialogService dialogService, string title, string progressDescription, int secondsDuration)
        {
            var outcome = dialogService.ShowProgressAsync(new TrnDelayTask(title, progressDescription, secondsDuration), this);
            return outcome;
        }

        public Task AcquireUserAsync(ITrnMobileUser user)
        {
            Context.User.Acquire(user);
            Context.User.EipMode = Context.Configuration.EipMode;

            Context.Application.SetLanguage(Context.User.LanguageTag.IfNullOrWhiteSpace(() => Context.Application.Environment.LanguageTag));

            //await SecureStorage.SaveUserToStorageAsync(user).ConfigureAwait(false);
            return Task.CompletedTask;
        }

        protected override void Dispose(bool disposing)
        {
            if (!Disposed)
            {
                base.Dispose(disposing);

                if (disposing)
                {
                    Context?.Application?.UnSubscribeAppEvent(_appEventSubscriptionToken);
                }
            }
        }
    }
}