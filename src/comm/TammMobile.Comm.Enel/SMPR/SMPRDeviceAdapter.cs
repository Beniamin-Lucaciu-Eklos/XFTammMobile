using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.Enel.SMPR
{
    public class SMPRDeviceAdapter : DeviceAdapter<ISMPRIdentityData, SMPRFieldBase, SMPRSettings>
    {
        public SMPRDeviceAdapter(ITMDevice device, ITMContext context)
            : base(device, context)
        {
        }

        public override Task<TrnTaskOutcome<List<SMPRFieldBase>>> ReadAsync(List<SMPRFieldBase> attributes, CancellationToken cancellationToken)
        {
            throw new System.NotImplementedException();
        }

        public override Task<TrnTaskOutcome<List<SMPRFieldBase>>> WriteAsync(List<SMPRFieldBase> attributes, CancellationToken cancellationToken)
        {
            throw new System.NotImplementedException();
        }

        public override Task DisconnectAsync(bool force, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public override TammMobileDeviceProtocolKind Protocol { get { return TammMobileDeviceProtocolKind.EnelSmpr; } }

        public override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, SMPRFieldBase taskProperty, IDeviceValues values)
        {
            return null;
        }
    }
}
