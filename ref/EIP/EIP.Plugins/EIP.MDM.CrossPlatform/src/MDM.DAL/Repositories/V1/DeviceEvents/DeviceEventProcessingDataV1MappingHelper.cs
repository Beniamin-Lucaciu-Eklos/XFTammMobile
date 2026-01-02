using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public static class DeviceEventProcessingDataV1MappingHelper
    {
        public static M_IEVEP MapToM_IEVEP(InternalDeviceEventProcessingDataV1 item, IMdmUnitOfWork uow)
        {
            var mIEveP = new M_IEVEP();
            mIEveP.ID = long.Parse(item.Id);
            mIEveP.FST = item.ProcessingStatus;

            var keyMSE = TrnModelKey.FromId<MSEKEY>(item.DeviceId, uow.Encryptor);
            mIEveP.IDN = keyMSE.IDN;
            mIEveP.KSE = keyMSE.KSE;

            mIEveP.RSRC = item.Source;
            mIEveP.FINFO = item.FurtherInfo;
            mIEveP.DTE = item.Timestamp.Value;
            mIEveP.DTR = item.ReceivingDate;
            mIEveP.DTC = item.DeviceCommunicationDate;
            mIEveP.EQUE = item.Info.Queue.Value;
            mIEveP.TMG = item.Info.Timing.Value;
            mIEveP.EGID = item.Info.Value.Value;
            mIEveP.MCODE = item.Info.RawCode;
            mIEveP.MDES = item.Info.RawDescription;
            mIEveP.PROG = item.Info.ProgressiveValue.HasValue ? (long)item.Info.ProgressiveValue : null;

            return mIEveP;
        }
    }
}