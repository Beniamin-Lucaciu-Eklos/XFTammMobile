using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public static class UnknownDeviceEventExportedV1MappingHelper
    {
        public static InternalUnknownDeviceEventExportedV1 MapInternalUnknownDeviceEventExportedV1(M_UEVET muevet, ITrnContext context)
        {
            InternalUnknownDeviceEventExportedV1 result = new InternalUnknownDeviceEventExportedV1()
            {
                Id = muevet.ID,
                DestinationType = muevet.TDEST,
                StartSendingDate = muevet.DTS,
                Service = muevet.KS,
                InternalCompanyId = muevet.IDN,
                DeviceSerialNumber = muevet.CODMSE,
                RemoteReadingId = muevet.IDTLT,
                SupplyPointCode = muevet.CODUTE,
                Timestamp = muevet.DTE,
                FurtherInfo = muevet.FINFO,
                ReceivingDate = muevet.DTR,
                Source = muevet.RSRC,
                CreationDate = muevet.UCD,
                Value = muevet.EGID,
                RawCode = muevet.MCODE,
                RawDescription = muevet.MDES,
                Timing = muevet.TMG,
                Queue = muevet.EQUE,
                ProgressiveValue = muevet.PROG,
            };

            return result;
        }

        public static M_UEVETH MapUnknownDeviceEventExported(M_UEVET muevet, DateTime processingExportedDate, ITrnContext context)
        {
            M_UEVETH result = new M_UEVETH()
            {
                DTP = processingExportedDate,
                TDEST = muevet.TDEST,
                DTS = muevet.DTS,
                KS = muevet.KS,
                IDN = muevet.IDN,
                CODMSE = muevet.CODMSE,
                IDTLT = muevet.IDTLT,
                CODUTE = muevet.CODUTE,
                DTE = muevet.DTE,
                EGID = muevet.EGID,
                MCODE = muevet.MCODE,
                EQUE = muevet.EQUE,
                MDES = muevet.MDES,
                TMG = muevet.TMG,
                FINFO = muevet.FINFO,
                PROG = muevet.PROG,
                DTR = muevet.DTR,
                RSRC = muevet.RSRC,
            };

            return result;
        }
    }
}