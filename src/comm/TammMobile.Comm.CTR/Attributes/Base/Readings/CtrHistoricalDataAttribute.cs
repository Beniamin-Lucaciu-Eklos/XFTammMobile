using SACObjects.Communications.Protocols;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes.Base.Readings
{
    public abstract class CtrHistoricalDataAttribute : CtrDeviceField<DeviceMeasuresSearchResult>
    {
        protected CtrHistoricalDataAttribute(CtrObj objId, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(objId, device, microOpeParam, modelParams)
        {
        }

        public override DeviceMeasuresSearchResult Value { get; protected set; }
    }
}
