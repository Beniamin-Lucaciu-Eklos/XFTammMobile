using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes
{
    public class DLMSDateTimeAttribute : DLMSAttribute<Tsm.Dlms.Type.DlmsDateTime>
    {
        public DLMSDateTimeAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device)
        {
        }

        public DLMSDateTimeAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsDateTime(this.Value.Value.Year, this.Value.Value.Month, this.Value.Value.DayOfMonth, this.Value.Value.DayOfWeek,
                                                      this.Value.Value.Hour, this.Value.Value.Minute, this.Value.Value.Second, this.Value.Value.Hundred,
                                                      this.Value.Value.Deviation, this.Value.Value.Status);
            }
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] content = (byte[])value;
            SetValue(new Tsm.Dlms.Type.DlmsDateTime(content));
        }

        public override Tsm.Dlms.Type.DlmsDateTime Value { get; protected set; }
    }
}