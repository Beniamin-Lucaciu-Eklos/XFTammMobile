using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.General
{
    public class ResetMetrologicalLogbookForMetersitDLMSNBIoTMethod : DLMSMethod<byte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET_METERSIT_NBIOT };

        private uint _convertedValue = Convert.ToUInt32("0x0F00", 16);

        public ResetMetrologicalLogbookForMetersitDLMSNBIoTMethod(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 1, 255 }, 7, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ResetMetrologicalLogbookForMetersitDLMSNBIoTMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsInteger(BitConverter.GetBytes(_convertedValue)); } }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            // nothing to do here
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MetrologicalEventDownloadableRecords.SetValue(0, ValueException);
        }
    }
}
