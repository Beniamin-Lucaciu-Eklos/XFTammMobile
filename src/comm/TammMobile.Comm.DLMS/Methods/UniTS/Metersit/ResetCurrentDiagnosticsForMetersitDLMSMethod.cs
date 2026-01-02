using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.Metersit
{
    internal class ResetCurrentDiagnosticsForMetersitDLMSMethod : DLMSMethod<sbyte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET };

        private uint _convertedValue = Convert.ToUInt32("0x0F00", 16);

        public ResetCurrentDiagnosticsForMetersitDLMSMethod(ITMDevice device)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ResetCurrentDiagnosticsForMetersitDLMSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsInteger(BitConverter.GetBytes(_convertedValue)); } }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(0);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), ValueException);
        }
    }
}
