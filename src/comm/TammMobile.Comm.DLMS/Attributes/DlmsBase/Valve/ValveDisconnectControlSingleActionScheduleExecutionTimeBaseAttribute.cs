using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Valve
{
    public abstract class ValveDisconnectControlSingleActionScheduleExecutionTimeBaseAttribute : DLMSAttribute<DateTime>
    {
        public ValveDisconnectControlSingleActionScheduleExecutionTimeBaseAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 0, 0, 15, 0, 1, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.ValveState.Value)
            {
                valuesForReading.ValveControlState.SetValue(ValveControlStateValue.ReadyForReconnection);
            }
            else
            {
                valuesForReading.ValveState.SetValue(false);
                valuesForReading.ValveControlState.SetValue(ValveControlStateValue.Disconnected);
            }

        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }

        public override DateTime Value { get; protected set; }
    }
}
