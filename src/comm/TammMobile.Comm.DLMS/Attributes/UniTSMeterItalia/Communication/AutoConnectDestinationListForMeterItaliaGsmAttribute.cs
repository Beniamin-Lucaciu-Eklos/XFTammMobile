using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.Communication
{
    public class AutoConnectDestinationListForMeterItaliaGsmAttribute : AutoConnectDestinationListForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP_METERITALIA };

        public AutoConnectDestinationListForMeterItaliaGsmAttribute(ITMDevice device) : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForMeterItaliaGsmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var destinations = new List<string>();

            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object)value) as Tsm.Dlms.Type.DlmsData[];

            DlmsOctetString dlmsStruct = (DlmsOctetString)dlmsData[0];

            var destination = System.Text.Encoding.UTF8.GetString(dlmsStruct.Value);

            if (!destination.IsNullOrWhiteSpace())
                destinations.Add(destination.RemoveNullTerminator());

            Value = destinations;
        }
    }
}
