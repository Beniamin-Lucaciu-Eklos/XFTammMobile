using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase
{
    public class ScalerUnitAttribute : DLMSAttribute<DLMSScalerUnit>
    {
        public ScalerUnitAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            var items = (object[])value;
            SetValue(new DLMSScalerUnit(((DlmsInteger)items[0]).Value, DLMSUnit.None));
        }

        public override DLMSScalerUnit Value { get; protected set; }
    }
}
