using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public static class TammMobileDeviceEventRawDataV1MappingHelper
    {
        public static M_UEVET MapToM_UEVET(InternalTammMobileDeviceEventRawDataV1 item, IMdmUnitOfWork uow)
        {
            var sinfokey = TrnModelKey.FromId<SINFOKEY>(item.CompanyId, uow.Encryptor);

            return new M_UEVET()
            {
                CODMSE = item.DeviceSerialNumber,
                CODUTE = item.SupplyPointCode,
                DTE = item.Timestamp.Value,
                DTR = item.ReceivingDate,
                DTS = DateTime.Now,
                EGID = item.Info.Value.Value,
                EQUE = item.Info.Queue.Value,
                FINFO = item.FurtherInfo,
                IDN = sinfokey.IDN,
                IDTLT = item.RemoteReadingId,
                KS = item.Service,
                MCODE = item.Info.RawCode,
                MDES = item.Info.RawDescription,
                PROG = item.Info.ProgressiveValue,
                PTAG = null,
                RSRC = item.Source,
                TDEST = MdmDeviceDataDestinationType.MDM2,
                TMG = item.Info.Timing.Value,
                UCD = DateTime.Now
            };
        }
    }
}
