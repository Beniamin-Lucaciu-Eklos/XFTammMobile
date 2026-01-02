using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.Metersit
{
    public class ResetNonMetrologicalLogbookForMetersitDLMSNBIoTMethod : DLMSMethod<byte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET_METERSIT_NBIOT };

        private uint _convertedValue = Convert.ToUInt32("0x0F00", 16);

        public ResetNonMetrologicalLogbookForMetersitDLMSNBIoTMethod(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ResetNonMetrologicalLogbookForMetersitDLMSNBIoTMethod), SupportedMicroOpeParam, SupportedModelParams);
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
            valuesForReading.NonMetrologicalEventDownloadableRecords.SetValue(0, ValueException);
        }
    }
}
