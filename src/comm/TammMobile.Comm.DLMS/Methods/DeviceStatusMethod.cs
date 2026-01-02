using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods
{
    public abstract class DeviceStatusMethod : DLMSMethod<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CHANGE_UNITS_STATUS };

        public DeviceStatusMethod(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ActualStatus = DeviceStatus.InError;
            NewStatus = DeviceStatus.InError;
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsLongUnsigned(Value); } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForReading.Status.Value, valuesForWriting.Status.Value);
        }

        private void SetValue(DeviceStatus actualStatus, DeviceStatus newStatus)
        {
            if (actualStatus == DeviceStatus.InError)
                throw new ArgumentException("Actual Value not specified");

            if (newStatus == DeviceStatus.InError)
                throw new ArgumentException("New Value not specified");

            ushort scriptID = 0;

            if (newStatus == DeviceStatus.Normal)
            {
                if (actualStatus == DeviceStatus.NotConfigured)
                    scriptID = 1;
                else if (actualStatus == DeviceStatus.Maintenance)
                    scriptID = 3;
                else
                    throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));

            }
            else if (newStatus == DeviceStatus.Maintenance)
            {
                if (actualStatus == DeviceStatus.Normal)
                    scriptID = 2;
                else
                    throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));
            }
            else if (newStatus == DeviceStatus.NotConfigured)
            {
                if (actualStatus == DeviceStatus.Normal || actualStatus == DeviceStatus.Maintenance)
                    scriptID = 128;
                else
                    throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));
            }
            else
            {
                throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));
            }

            ActualStatus = actualStatus;
            NewStatus = newStatus;
            SetValue(scriptID);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(NewStatus, ValueException);
        }

        private DeviceStatus ActualStatus { get; set; }

        private DeviceStatus NewStatus { get; set; }
    }
}