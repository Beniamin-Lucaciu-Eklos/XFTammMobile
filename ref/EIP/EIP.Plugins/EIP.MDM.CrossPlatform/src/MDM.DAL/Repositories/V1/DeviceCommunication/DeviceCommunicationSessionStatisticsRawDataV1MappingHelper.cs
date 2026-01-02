using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public static class DeviceCommunicationSessionStatisticsRawDataV1MappingHelper
    {
        public static M_ECOMD MapDeviceCommunicationSessionStatisticsRawDataV1(InternalDeviceCommunicationSessionStatisticsRawDataV1 dto, ITrnContext context)
        {
            var orm = new M_ECOMD()
            {
                SRC = dto.RawData.Source,
                DTC = dto.RawData.Date.Value,
                FST = dto.RawData.Result.Value,
                GRA = dto.RawData.FailReason,
                MOD = dto.RawData.Mode,
                PRX = (int?)dto.RawData.ReceivedPacketsCount,
                PTX = (int?)dto.RawData.SentPacketsCount,
                BRX = (int?)dto.RawData.ReceivedBytesCount,
                BTX = (int?)dto.RawData.SentBytesCount,
                DUR = (int?)dto.RawData.DurationSecs,
                BMK = dto.RawData.LastHesStrategyStep,
                DTE = dto.ReceivingDate,
                PTAG = null,
                HESTKT = dto.RawData.CommandExternalId
            };

            return orm;
        }

        public static M_COMDT_UPDATE MapToM_COMDT_UPDATE(MdmDeviceCommunicationTestStatus requestedStatus, DateTime receivingDate, IDeviceCommunicationSessionStatisticsInfoRawDataV1 communicationInfo, ITrnContext context)
        {
            var orm = new M_COMDT_UPDATE()
            {
                CSRC = communicationInfo.Source,
                DTC = communicationInfo.Date.Value,
                FST = requestedStatus,
                FSTC = communicationInfo.Result.Value,
                GRA = communicationInfo.FailReason,
                MOD = communicationInfo.Mode,
                PRX = (int?)communicationInfo.ReceivedPacketsCount,
                PTX = (int?)communicationInfo.SentPacketsCount,
                BRX = (int?)communicationInfo.ReceivedBytesCount,
                BTX = (int?)communicationInfo.SentBytesCount,
                DUR = (int?)communicationInfo.DurationSecs,
                BMK = communicationInfo.LastHesStrategyStep,
                DTE = receivingDate,
            };

            return orm;
        }

        public static M_XLYCOMD MapInternalDeviceExpectedCommunicationSessionStatisticsV1(InternalDeviceExpectedCommunicationSessionStatisticsV1 dto, ITrnContext context)
        {
            var mseKey = TrnModelKey.FromId<MSEKEY>(dto.WarehouseDeviceId, context.Encryptor);
            var companyKey = TrnModelKey.FromId<SINFOKEY>(dto.CompanyId, context.Encryptor);

            var orm = new M_XLYCOMD()
            {
                IDN = companyKey.IDN,
                KSE = mseKey.KSE,                
                DAT = dto.InformationsExpectedCommunications.SerializeAsJson(context),
                DTLY = dto.ReceivingDate,
                NEXP = (int)dto.ExpectedDeviceCommunications,
                UPD = long.Parse(DateTime.Now.ToString("yyyyMMddHHmms"))
            };

            return orm;
        }
    }
}