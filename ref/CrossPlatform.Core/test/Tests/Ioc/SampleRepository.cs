//using System;

//namespace Terranova.EIP.Plugin.MDM.App
//{
//    public interface IRepository
//    {
//        IUnitOfWork UnitOfWork { get; }
//    }

//    public interface IRepository<TUnitOfWork> : IRepository, IDIInjectable<TUnitOfWork>
//        where TUnitOfWork : IUnitOfWork
//    {
//        new TUnitOfWork UnitOfWork { get; }
//    }

//    public abstract class Repository<TUnitOfWork> : IRepository<TUnitOfWork>
//        where TUnitOfWork : class, IUnitOfWork
//    {
//        private Lazy<TUnitOfWork> _uow;

//        public TUnitOfWork UnitOfWork => _uow.Value;

//        IUnitOfWork IRepository.UnitOfWork => UnitOfWork;

//        public void Inject(Lazy<TUnitOfWork> uow)
//        {
//            _uow = uow;
//        }
//    }

//    public interface IPluginRepository : IRepository
//    {
//    }

//    public interface IPluginRepository<TUnitOfWork> : IRepository<TUnitOfWork>, IPluginRepository
//        where TUnitOfWork : class, IPluginUnitOfWork
//    {
//    }

//    public abstract class PluginRepository<TUnitOfWork> : Repository<TUnitOfWork>, IPluginRepository<TUnitOfWork>
//        where TUnitOfWork : class, IPluginUnitOfWork
//    {
//    }

//    public interface ISampleRepository : IPluginRepository<IPluginUnitOfWork>
//    {
//        void DoIt();
//    }

//    public class SampleRepository : PluginRepository<IPluginUnitOfWork>, ISampleRepository
//    {
//        public void DoIt()
//        {
//        }
//    }
//}