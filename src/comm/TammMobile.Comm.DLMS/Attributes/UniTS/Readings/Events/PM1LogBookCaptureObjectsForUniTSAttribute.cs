using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class PM1LogbookCaptureObjectsForUniTSAttribute : DLMSAttribute<List<DLMSPM1LogbookCaptureObjects>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOAD_RECORDS };

        public PM1LogbookCaptureObjectsForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 6, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new List<DLMSPM1LogbookCaptureObjects>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1LogbookCaptureObjectsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.Clear();
            DLMSPM1LogbookCaptureObjects capture = new DLMSPM1LogbookCaptureObjects((object[])value);
            Value.Add(capture);

        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //EX999            return value is not null ? string.Format(ClientResources.GetResourceString("PM1LogbookResultMask"), DLMSSystemTitle.ToLDN(value.PeerMacAddress), value.ReceivedRSSI.PowerdBm, value.PhyTransmittingERPower.PowerdBm) : string.Empty;
            return null;
        }

        public override List<DLMSPM1LogbookCaptureObjects> Value { get; protected set; }
    }
}