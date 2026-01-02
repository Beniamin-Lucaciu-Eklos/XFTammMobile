using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplateRepository : ITrnRepository
    {
    }

    public interface ITemplateRepository<TUnitOfWork> : ITrnRepository<TUnitOfWork>, ITemplateRepository
        where TUnitOfWork : class, ITemplateUnitOfWork
    {
    }

    public abstract class TemplateRepository<TUnitOfWork> : TrnRepository<TUnitOfWork>, ITemplateRepository<TUnitOfWork>
        where TUnitOfWork : class, ITemplateUnitOfWork
    {
    }
}
