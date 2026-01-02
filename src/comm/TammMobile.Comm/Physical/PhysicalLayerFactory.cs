using Microsoft.Extensions.DependencyInjection;
using System;
using TammMobile.Core.Comm;

namespace TammMobile.Comm.Physical
{
    public class PhysicalLayerFactory : IPhysicalLayerFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public PhysicalLayerFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IPhysicalLayer Create()
        {
#if !DEBUG_TEST_FEATURES
            return _serviceProvider.GetRequiredService<PhysicalLayer>();
#else
            var debugOptions = _serviceProvider.GetRequiredService<Core.Debugging.ITMDebugSettingsService>();

            if (debugOptions.IsCommDemo)
                return _serviceProvider.GetRequiredService<PhysicalLayerFake>();
            else
                return _serviceProvider.GetRequiredService<PhysicalLayer>();
#endif
        }
    }
}
