#if DEBUG_TEST_FEATURES
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Comm;
using Tsm.Comm;

namespace TammMobile.Comm.Physical
{
    public class PhysicalLayerFake : PhysicalLayer
    {
        public PhysicalLayerFake(PhysicalConnectionSettings settings, ITMContext context)
            : base(settings, context)
        {
        }

        protected override Task<ICommDevice> DiscoverCommDeviceAsync(CancellationToken cancellationToken)
        {
            ICommDevice deserializedCommDevice = CommHelper.TryDeserializeICommDevice(Settings.SerializedCommDevice);

            var fakeCommDevice = new TMCommDeviceFake(deserializedCommDevice.Name, deserializedCommDevice.Interface, Context.Logger);

            return Task.FromResult<ICommDevice>(fakeCommDevice);
        }
    }
}
#endif