using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnDILazy<out TDependency>
    {
        TDependency Value { get; }

        bool IsValueCreated { get; }
    }

    [ExcludeFromCodeCoverage]
    public class TrnDILazy<TDependency> : ITrnDILazy<TDependency>
    {
        private readonly Lazy<TDependency> _dependency;

        public TrnDILazy(IServiceProvider serviceProvider)
        {
            _dependency = new Lazy<TDependency>(() =>
            {
                TDependency dependency = serviceProvider.GetRequiredService<TDependency>();
                return dependency;
            });
        }

        public TDependency Value => _dependency.Value;

        public bool IsValueCreated => _dependency.IsValueCreated;
    }
}