#if DEBUG_TEST_FEATURES
using System.Collections.Generic;
using System.Threading;
using TammMobile.Comm.IEC21.Attributes;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.IEC21
{
    public class IEC21WriteTaskFake : IEC21WriteTask
    {
        public IEC21WriteTaskFake(IIEC21Layer iec21Layer, List<IEC21TMDeviceField> attributes, ITrnLogger logger, CancellationToken cancellationToken)
            : base(iec21Layer, attributes, cancellationToken, logger)
        {
        }
    }
}
#endif