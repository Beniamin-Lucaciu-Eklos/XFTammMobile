using Microsoft.Extensions.DependencyInjection;
using System;

namespace TammMobile.Core.Services.Db
{
    public interface IDbServiceFactory
    {
        IDbService Create();
    }

    public class DbServiceFactory : IDbServiceFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public DbServiceFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IDbService Create()
        {
#if !DEBUG_TEST_FEATURES
            return _serviceProvider.GetRequiredService<DbService>();
#else
            return _serviceProvider.GetRequiredService<DbServiceFake>();
#endif
        }
    }
}
