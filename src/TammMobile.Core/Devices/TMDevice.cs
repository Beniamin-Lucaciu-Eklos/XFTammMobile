using System.Collections.Generic;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Devices
{
    public interface ITMDevice : IDeviceValues, ITrnClearService<ITMDevice>, ITrnAcquireService<ITMDevice>
    {
        bool MustBeRefreshedFor(IDeviceSequence sequence);
        new ITMDevice Clear();
        new ITMDevice Acquire(ITMDevice other);
    }

    public class TMDevice : DeviceValues, ITMDevice
    {
        public TMDevice(string id, IDeviceModel model, ITrnLogger logger)
            : base(id, model, logger)
        {
        }

        public bool MustBeRefreshedFor(IDeviceSequence sequence)
        {
            throw new System.NotImplementedException();
        }

        public new ITMDevice Clear()
        {
            base.Clear();
            return this;
        }

        public ITMDevice Acquire(ITMDevice other)
        {
            base.Acquire(other);
            return this;
        }

#if DEBUG_TEST_FEATURES
        public Dictionary<string, object> RawData { get; } = new Dictionary<string, object>();
#endif
    }
}