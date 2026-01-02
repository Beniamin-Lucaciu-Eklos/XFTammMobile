using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;

namespace TammMobile.Core.Data
{
    public interface ITMRepository : ITrnRepository
    {
    }

    public interface ITMRepository<TUnitOfWork> : ITrnRepository<TUnitOfWork>, ITMRepository
        where TUnitOfWork : class, ITMUnitOfWork
    {
    }

    public abstract class TMRepository<TUnitOfWork> : TrnRepository<TUnitOfWork>, ITMRepository<TUnitOfWork>
        where TUnitOfWork : class, ITMUnitOfWork
    {
    }
}
