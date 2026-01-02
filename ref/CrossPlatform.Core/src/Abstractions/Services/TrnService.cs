using System;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.CrossPlatform.Core.Abstractions.Services
{
    public interface ITrnService
    {
        ITrnUnitOfWork UnitOfWork { get; }
    }

    public interface ITrnService<TUnitOfWork> : ITrnService, ITrnDIDependent<TUnitOfWork>
        where TUnitOfWork : ITrnUnitOfWork
    {
        new TUnitOfWork UnitOfWork { get; }
    }

    public abstract class TrnService<TUnitOfWork> : ITrnService<TUnitOfWork>
        where TUnitOfWork : ITrnUnitOfWork
    {
        private Lazy<TUnitOfWork> _uow;

        public virtual void Use(Lazy<TUnitOfWork> uow)
        {
            _uow = uow;
        }

        public virtual void Use(TUnitOfWork uow)
        {
            Use(uow.AsLazy());
        }

        public static int CalculateMaxItemsForComputingCompletedResults(int? desiredMaxItems)
        {
            return desiredMaxItems is not null && desiredMaxItems > 0 ? desiredMaxItems.Value + 1 : 0;
        }

        ITrnUnitOfWork ITrnService.UnitOfWork => UnitOfWork;

        public TUnitOfWork UnitOfWork => _uow.Value;
    }
}