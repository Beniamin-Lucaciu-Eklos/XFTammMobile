//using System;

//namespace Terranova.EIP.Plugin.MDM.App
//{
//    public interface IUnitOfWorkFactory<T>
//        where T : IUnitOfWork
//    {
//        T Create(string idn);
//    }

//    public class UnitOfWorkFactory<T> : IUnitOfWorkFactory<T>
//        where T : IUnitOfWork
//    {
//        private readonly Lazy<T> _uow;

//        public UnitOfWorkFactory(Lazy<T> uow)
//        {
//            _uow = uow;
//        }

//        public virtual T Create(string idn)
//        {
//            var uow = _uow.Value;
//            return uow;
//        }
//    }

//    public interface IUnitOfWork : IDependency
//    {
//        IContext Context { get; }
//    }

//    public interface IUnitOfWork<TContext> : IUnitOfWork
//        where TContext : IContext
//    {
//        new TContext Context { get; }
//    }

//    public abstract class UnitOfWork<TContext> : IUnitOfWork<TContext>
//        where TContext : IContext
//    {
//        public TContext Context { get; protected set; }

//        IContext IUnitOfWork.Context => Context;
//    }

//    public interface IPluginUnitOfWork : IUnitOfWork
//    {
//        new IPluginContext Context { get; }
//    }

//    public abstract class PluginUnitOfWork : UnitOfWork<IPluginContext>, IPluginUnitOfWork
//    {
//    }

//    public interface ISampleUnitOfWork : IPluginUnitOfWork
//    {
//        ISampleService SampleService { get; }
//    }

//    public class SampleUnitOfWork : PluginUnitOfWork, ISampleUnitOfWork
//    {
//        private readonly Lazy<ISampleService> _svcSample;

//        public SampleUnitOfWork(IDIFactory<ISampleService, IPluginUnitOfWork> svcSampleFactory)
//        {
//            _svcSample = svcSampleFactory.Create(() => this);
//        }

//        public ISampleService SampleService => _svcSample.Value;
//    }


//    public interface ISampleUnitOfWork2 : IPluginUnitOfWork
//    {
//        ISampleService SampleService { get; }
//    }

//    public class SampleUnitOfWork2 : PluginUnitOfWork, ISampleUnitOfWork2
//    {
//        private readonly Lazy<ISampleService> _svcSample;

//        public SampleUnitOfWork2(IDIFactory<ISampleService, IPluginUnitOfWork> svcSampleFactory)
//        {
//            _svcSample = svcSampleFactory.Create(() => this);
//        }

//        public ISampleService SampleService => _svcSample.Value;
//    }
//}