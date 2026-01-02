using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Security;
using Terranova.CrossPlatform.Mobile.Core;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.Template.Data;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplateContext : ITrnMobileContext<ITemplateApplication, ITemplateDataContext, ITrnMobileUser>
    {
        ITemplateAppConfiguration Configuration { get; }

        bool IsWorkOrderMode { get; set; }

        void Reset();
    }

    public class TemplateContext : TrnMobileContext<ITemplateApplication, ITemplateDataContext, ITrnMobileUser>, ITemplateContext
    {
        public TemplateContext(ITemplateApplication application, ITemplateDataContext dataContext)
            : base(application,
                    dataContext,
                    TemplateResourceManager.Instance,
                    TrnUnsecureClearTextEncryptor.Instance,
                    TrnLogger.Instance)
        {
            User.LanguageTag = application.LanguageTag;
        }

        public void Reset()
        {
            User.Reset();
        }

        protected override ITrnMobileUser CreateUser()
        {
            return new TrnMobileUser();
        }

        public ITemplateAppConfiguration Configuration => Application.Configuration;

        public bool IsWorkOrderMode { get; set; }
    }
}