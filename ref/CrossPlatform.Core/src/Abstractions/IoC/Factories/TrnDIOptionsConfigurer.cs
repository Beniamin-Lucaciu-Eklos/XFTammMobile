using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    /// <summary>
    /// Represents something that configures the <typeparamref name="TDependency"/>
    /// avoiding captive dependencies <see cref="https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines#captive-dependency"/>
    /// </summary>
    /// <typeparam name="TDependency"></typeparam>
    /// <remarks>These are run before all Microsoft.Extensions.Options.IPostConfigureOptions`1</remarks>
    [ExcludeFromCodeCoverage]
    public abstract class TrnDIOptionsConfigurer<TDependency> : IConfigureOptions<TDependency>
        where TDependency : class
    {
        private readonly IServiceProvider _serviceProvider;

        protected TrnDIOptionsConfigurer(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Resolve the desired scoped services here to avoid captive dependencies
        /// e.g.: var service = scope.ServiceProvider.GetService<DesiredService>();
        /// options.DesiredValue = service.GetValue();
        /// </summary>
        /// <param name="options"></param>
        public void Configure(TDependency options)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                OnConfigure(options, scope.ServiceProvider);
            }
        }

        /// <summary>
        /// Resolve the desired scoped services here to avoid captive dependencies
        /// e.g.: var service = scope.ServiceProvider.GetService<DesiredService>();
        /// </summary>
        /// <param name="options"></param>
        /// <param name="scopedProvider"></param>
        /// <returns></returns>
        protected abstract void OnConfigure(TDependency options, IServiceProvider scopedProvider);
    }
}