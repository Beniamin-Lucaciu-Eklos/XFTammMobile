//using System;

//namespace Terranova.EIP.Plugin.MDM.App
//{
//    public interface IDependency
//    {
//    }

//    public interface IDIInjectable<TDependency>
//        where TDependency : IDependency
//    {
//        void Inject(Lazy<TDependency> dependency);
//    }

//    public interface IDIFactory<TInjectable, TDependency>
//        where TDependency : IDependency
//        where TInjectable : IDIInjectable<TDependency>
//    {
//        Func<Func<TDependency>, Lazy<TInjectable>> Create { get; }
//    }

//    public class DIFactory<TInjector, TDependency> : IDIFactory<TInjector, TDependency>
//        where TDependency : IDependency
//        where TInjector : IDIInjectable<TDependency>
//    {
//        public DIFactory(Lazy<TInjector> injector)
//        {
//            Create = dependency => new Lazy<TInjector>(() =>
//            {
//                injector.Value.Inject(new Lazy<TDependency>(() => dependency()));
//                return injector.Value;
//            });
//        }

//        public Func<Func<TDependency>, Lazy<TInjector>> Create { get; protected set; }
//    }

//    public interface IService
//    {
//        IUnitOfWork UnitOfWork { get; }
//    }

//    public interface IService<TUnitOfWork> : IService, IDIInjectable<TUnitOfWork>
//        where TUnitOfWork : IUnitOfWork
//    {
//        new TUnitOfWork UnitOfWork { get;  }
//    }

//    public abstract class Service<TUnitOfWork> : IService<TUnitOfWork>
//        where TUnitOfWork : class, IUnitOfWork
//    {
//        private Lazy<TUnitOfWork> _unitOfWork;

//        public TUnitOfWork UnitOfWork => _unitOfWork.Value;

//        IUnitOfWork IService.UnitOfWork => UnitOfWork;

//        public virtual void Inject(Lazy<TUnitOfWork> uow)
//        {
//            _unitOfWork = uow;
//        }
//    }

//    public interface IPluginService : IService
//    {
//    }

//    public interface IPluginService<TUnitOfWork> : IPluginService
//        where TUnitOfWork : class, IPluginUnitOfWork
//    {
//    }

//    public abstract class PluginService<TUnitOfWork> : Service<TUnitOfWork>, IPluginService<TUnitOfWork>
//        where TUnitOfWork : class, IPluginUnitOfWork
//    {
//    }

//    public interface ISampleService : IService<IPluginUnitOfWork>
//    {
//        ISampleRepository SampleRepository { get; }

//        void DoIt();
//    }

//    public class SampleService : PluginService<IPluginUnitOfWork>, ISampleService
//    {
//        private readonly Lazy<ISampleRepository> _repoSample;

//        public SampleService(IDIFactory<ISampleRepository, IPluginUnitOfWork> repoSampleFactory)
//        {
//            _repoSample = repoSampleFactory.Create(() => UnitOfWork);
//        }

//        public ISampleRepository SampleRepository => _repoSample.Value;

//        public void DoIt()
//        {
//            SampleRepository.DoIt();
//        }
//    }
//}