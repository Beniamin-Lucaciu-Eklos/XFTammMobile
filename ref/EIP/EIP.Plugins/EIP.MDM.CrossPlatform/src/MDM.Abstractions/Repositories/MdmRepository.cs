using System;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Repositories
{
    public interface IMdmRepository : ITrnRepository
    {
    }

    public interface IMdmRepository<TUnitOfWork> : ITrnRepository<TUnitOfWork>, IMdmRepository
        where TUnitOfWork : class, IMdmUnitOfWork
    {
        new TUnitOfWork UnitOfWork { get; set; }
    }

    public abstract class MdmV1Repository<TUnitOfWork> : TrnRepository<TUnitOfWork>, IMdmRepository<TUnitOfWork>
        where TUnitOfWork : class, IMdmUnitOfWork
    {
        public override void Use(Lazy<TUnitOfWork> dependency)
        {
            base.Use(dependency);

            OnUnitOfWorkChange();
        }

        protected virtual void OnUnitOfWorkChange()
        {
        }

        public new TUnitOfWork UnitOfWork
        {
            get => base.UnitOfWork;
            set => Use(new Lazy<TUnitOfWork>(() => value));
        }
    }
}