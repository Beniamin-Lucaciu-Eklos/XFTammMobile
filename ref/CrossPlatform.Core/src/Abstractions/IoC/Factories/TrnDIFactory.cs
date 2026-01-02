using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnDIFactory<TDependency, TBuilder>
    {
        Lazy<TDependency> Create();
        Lazy<TDependency> Create(Action<TBuilder> build);
    }

    [ExcludeFromCodeCoverage]
    ///<inheritdoc/>
    public abstract class TrnDIFactory<TDependency, TBuilder> : ITrnDIFactory<TDependency, TBuilder>
    {
        protected TrnDIFactory(IServiceProvider serviceProvider)
        {
            ServiceProvider = serviceProvider;
        }

        public virtual Lazy<TDependency> Create()
        {
            return new Lazy<TDependency>(() =>
            {
                TDependency entity = OnCreate();
                return entity;
            });
        }

        public virtual Lazy<TDependency> Create(Action<TBuilder> build)
        {
            return new Lazy<TDependency>(() =>
            {
                TDependency entity = OnCreate(build);
                return entity;
            });
        }

        protected abstract TDependency OnCreate();

        protected abstract TDependency OnCreate(Action<TBuilder> build);

        protected IServiceProvider ServiceProvider { get; }
    }
}