using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public sealed class TrnLoggingBuilder : ILoggingBuilder
    {
        public TrnLoggingBuilder(IServiceCollection services)
        {
            Services = services;
        }

        public IServiceCollection Services { get; }
    }
}
