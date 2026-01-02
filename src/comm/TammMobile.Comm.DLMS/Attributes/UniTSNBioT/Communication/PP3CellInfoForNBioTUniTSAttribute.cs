using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class PP3CellInfoForNBIoTUniTSAttribute : PP3CellInfoForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NBIOT_SIGNAL_DBM };

        public PP3CellInfoForNBIoTUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3CellInfoForNBIoTUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSCellInfo cellInfo = new DLMSCellInfo();

            object[] cellInfoStructure = (object[])value;
            cellInfo.CellID = ((Tsm.Dlms.Type.DlmsDoubleLongUnsigned)cellInfoStructure[0]).Value;
            cellInfo.LocationID = ((Tsm.Dlms.Type.DlmsLongUnsigned)cellInfoStructure[1]).Value;
            cellInfo.SignalQuality = ((Tsm.Dlms.Type.DlmsUnsigned)cellInfoStructure[2]).Value; ;
            cellInfo.Ber = ((Tsm.Dlms.Type.DlmsUnsigned)cellInfoStructure[3]).Value;

            Value = cellInfo;
        }
    }
}

