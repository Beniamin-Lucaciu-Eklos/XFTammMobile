using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.CrossPlatform.Core.Abstractions.Repositories
{
    public interface ITrnRepository
    {
        ITrnUnitOfWork UnitOfWork { get; }
    }

    public interface ITrnRepository<TUnitOfWork> : ITrnRepository, ITrnDIDependent<TUnitOfWork>
        where TUnitOfWork : ITrnUnitOfWork
    {
        new TUnitOfWork UnitOfWork { get; }

        string ExtractCode(string id, ITrnTextEncryptor encryptor);

        void CheckResourceAuthorization(string id);
        void CheckResourceAuthorization(IEnumerable<string> idItems);
    }

    public abstract class TrnRepository<TUnitOfWork> : ITrnRepository<TUnitOfWork>
        where TUnitOfWork : ITrnUnitOfWork
    {
        private Lazy<TUnitOfWork> _uow;

        public virtual void Use(Lazy<TUnitOfWork> dependency)
        {
            _uow = dependency;
        }

        public virtual void Use(TUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }

        public virtual string ExtractCode(string id, ITrnTextEncryptor encryptor)
        {
            string code = TrnModelKey.ExtractCode(id, encryptor);
            return code;
        }

        public virtual void CheckResourceAuthorization(string id)
        {
            throw new NotImplementedException();
        }

        public virtual void CheckResourceAuthorization(IEnumerable<string> idItems)
        {
            throw new NotImplementedException();
        }

        ITrnUnitOfWork ITrnRepository.UnitOfWork => UnitOfWork;

        public TUnitOfWork UnitOfWork => _uow.Value;
    }

    public abstract class TrnRepository<TDto, TUnitOfWork> : TrnRepository<TUnitOfWork>
        where TDto : ITrnDto
        where TUnitOfWork : class, ITrnUnitOfWork
    {
    }
}