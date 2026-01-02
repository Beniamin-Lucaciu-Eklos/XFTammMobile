using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public static class DeviceEventV1MappingHelper
    {
        public static DeviceEventV1 MapDeviceEventV1(M_IEVEEx ieveEx, ITrnContext context)
        {
            DeviceEventV1 dto = new();

            if (!ieveEx.IsValid())
                return dto;

            dto.Id = ieveEx.GetId(context.Encryptor);
            dto.DeviceCommunicationDate = ieveEx.DTC;
            dto.FurtherInfo = ieveEx.FINFO;
            dto.Queue = ieveEx.EQUE.Wrap(context);
            dto.RawCode = ieveEx.MCODE;
            dto.RawDescription = ieveEx.MDES;
            dto.ReceivingDate = ieveEx.DTR;
            dto.Source = ieveEx.RSRC.Wrap(context);
            dto.Timestamp = ieveEx.DTE;
            dto.Timing = ieveEx.TMG.Wrap(context);
            dto.Value = (uint)ieveEx.EGID;
            dto.Description = context.Resources.GetConstantResource(ieveEx.EGID, context.User.GetCultureInfo());
            dto.ProgressiveValue = ieveEx.PROG;
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(ieveEx, context);
            dto.Device = DeviceV1MappingHelper.MapDeviceMainInfoV1(ieveEx, context);
            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(ieveEx, context);

            return dto;
        }

        public static M_IEVEP MapDeviceEventsForProcessingV1(M_EEVE_IMPORT_REJECTED item, IMdmContext context)
        {
            var now = DateTime.Now;

            var result = new M_IEVEP()
            {
                FST = MdmDeviceEventProcessingStatus.New,
                DTE = item.DTE,
                IDN = item.IDN,
                KSE = item.KSE,
                EGID = (MdmDeviceEvent)item.EGID,
                MCODE = item.MCODE,
                EQUE = item.EQUE,
                MDES = item.MDES,
                TMG = item.TMG,
                PROG = item.PROG,
                KUT = item.KUT,
                DTR = item.DTR,
                RSRC = item.RSRC,
                DTC = item.DTC,
                FINFO = item.FINFO,
                UCD = now
            };

            return result;
        }

        public static InternalDeviceEventToIncludeInAlarmProcessingV1 MapForAlarmProcessing(M_IEVEP_ALM ievepAlm, IMdmContext context)
        {
            InternalDeviceEventToIncludeInAlarmProcessingV1 result = new();
            
            if (!ievepAlm.IsValid())
                return result;

            result.Id = (new M_IEVEPKEY() { ID = ievepAlm.ID }).GetId(context.Encryptor);
            result.CompanyId = (new SINFOKEY() { IDN = ievepAlm.IDN }).GetId(context.Encryptor);
            result.Event = ievepAlm.EGID;
            result.Service = ievepAlm.KS;

            return result;
        }

        public static InternalDeviceEventForAlarmProcessingV1 MapForAlarmProcessing(M_IEVEA_EXT ieveaExt, IMdmContext context)
        {
            InternalDeviceEventForAlarmProcessingV1 result = new();

            if (!ieveaExt.IsValid())
                return result;

            var mseKey = new MSEKEY() { IDN = ieveaExt.IDN, KSE = ieveaExt.KSE };

            result.Id = (new M_IEVEAKEY() { ID = ieveaExt.ID }).GetId(context.Encryptor);
            result.StartDate = ieveaExt.DTS;
            result.Timestamp = ieveaExt.DTE;
            result.CompanyId = (new SINFOKEY() { IDN = ieveaExt.IDN }).GetId(context.Encryptor);
            result.WarehouseDeviceId = mseKey.GetId(context.Encryptor);
            result.AlarmValue = (int)ieveaExt.EGID;
            result.ManufacturerEventCode = ieveaExt.MCODE;
            result.EventQueue = ieveaExt.EQUE;
            result.ManufacturerEventDescription = ieveaExt.MDES;
            result.EventTiming = ieveaExt.TMG;
            result.EventProgressiveValue = ieveaExt.PROG;
            result.UteId = (new UTEKEY() { IDN = ieveaExt.IDN, KUT = ieveaExt.KUT }).GetId(context.Encryptor);
            result.ReceivingDate = ieveaExt.DTR;
            result.ExternalDataSource = ieveaExt.RSRC;
            result.CommunicationDate = ieveaExt.DTC;
            result.FurtherInfo = ieveaExt.FINFO;
            result.Service = ieveaExt.KS;
            result.AlarmType = MdmAlarmType.NotDefined;

            return result;
        }
    }
}