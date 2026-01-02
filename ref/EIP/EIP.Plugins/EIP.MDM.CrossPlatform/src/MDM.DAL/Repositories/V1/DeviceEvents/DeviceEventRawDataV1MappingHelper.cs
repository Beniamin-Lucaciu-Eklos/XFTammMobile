using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public static class DeviceEventRawDataV1MappingHelper
    {
        public static M_EEVE MapToM_EEVE(InternalDeviceEventRawDataV1 item)
        {
            var mEve = new M_EEVE();
            mEve.CODMSE = item.DeviceSerialNumber;
            mEve.IDTLT = item.RemoteReadingId;
            mEve.RSRC = item.Source;
            mEve.FINFO = item.FurtherInfo;
            mEve.DTE = item.Timestamp.Value;
            mEve.DTR = item.ReceivingDate;
            mEve.DTC = item.DeviceCommunicationDate;
            mEve.EQUE = item.Info.Queue.Value;
            mEve.TMG = item.Info.Timing.Value;
            mEve.EGID = (int)item.Info.Value;
            mEve.MCODE = item.Info.RawCode;
            mEve.MDES = item.Info.RawDescription;
            mEve.PROG = item.Info.ProgressiveValue.HasValue ? (long)item.Info.ProgressiveValue : null;
            return mEve;
        }
    }
}