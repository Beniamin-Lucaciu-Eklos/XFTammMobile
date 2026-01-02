using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnDIDependent<TDependency>
    {
        void Use(Lazy<TDependency> dependency);
        void Use(TDependency dependency);
    }

    public interface ITrnDI<TDependent, TDependency>
        where TDependent : ITrnDIDependent<TDependency>
    {
        Lazy<TDependent> Use(Func<TDependency> dependency);
    }

    [ExcludeFromCodeCoverage]
    public class TrnDI<TDependent, TDependency> : ITrnDI<TDependent, TDependency>
        where TDependent : ITrnDIDependent<TDependency>
    {
        private readonly Lazy<TDependent> _dependent;
        private Func<TDependency> _dependency;

        public TrnDI(IServiceProvider serviceProvider)
        {
            _dependent = new Lazy<TDependent>(() =>
            {
                TDependent dependent = serviceProvider.GetRequiredService<TDependent>();
                dependent.Use(new Lazy<TDependency>(() => _dependency()));
                return dependent;
            });
        }

        public Lazy<TDependent> Use(Func<TDependency> dependency)
        {
            _dependency = dependency ?? throw new ArgumentNullException(nameof(dependency));
            return _dependent;
        }
    }

    [ExcludeFromCodeCoverage]
    public class TrnDIFunc<TDependent, TDependency> : ITrnDI<TDependent, TDependency>
        where TDependent : ITrnDIDependent<TDependency>
    {
        private readonly Lazy<TDependent> _dependent;
        private Func<TDependency> _dependency;

        public TrnDIFunc(Func<TDependent> getDependent)
        {
            _dependent = new Lazy<TDependent>(() =>
            {
                TDependent dependent = getDependent();
                dependent.Use(new Lazy<TDependency>(() => _dependency()));
                return dependent;
            });
        }

        public Lazy<TDependent> Use(Func<TDependency> dependency)
        {
            _dependency = dependency ?? throw new ArgumentNullException(nameof(dependency));
            return _dependent;
        }
    }
}