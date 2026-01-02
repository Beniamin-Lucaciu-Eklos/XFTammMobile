using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData
{
    public static class SupplyPointDataV1MappingHelper
    {
        public static InternalSupplyPointDataV1 MapInternalSupplyPointDataV1(M_IUTD item, ITrnContext context)
        {
            M_IUTDKEY key = new M_IUTDKEY() { IDN = item.IDN, KUT = item.KUT, CODE = item.CODE, DTA = item.DTA };
            SINFOKEY keySinfo = new SINFOKEY() { IDN = item.IDN };
            MSEKEY keyMse = new MSEKEY() { IDN = item.IDN, KSE = item.KSE };
            UTEKEY keyUte = new UTEKEY() { IDN = item.IDN, KUT = item.KUT };

            var defaultSettings = SupplyPointRawDataV1MappingHelper.MapSupplyPointDataCodeToSupplyPointDataDefaults(item.CODE);

            return new InternalSupplyPointDataV1()
            {
                Id = key.GetId(context.Encryptor),
                Code = item.CODE,
                CompanyId = keySinfo.GetId(context.Encryptor),
                DeviceCommunicationDate = item.DTC,
                PeriodFrom = item.DTA,
                PeriodTo = item.DTU,
                ReceivingDate = item.DTE,
                Source = item.RSRC,
                DataSourceKind = item.TSRC,
                SupplyPointId = keyUte.GetId(context.Encryptor),
                RawValue = item.VAL,
                DeviceId = keyMse.GetId(context.Encryptor),
                StorageKind = defaultSettings.StorageKind,
                Category = item.CAT,
            };
        }

        public static M_IUTD MapInternalSupplyPointDataV1(InternalSupplyPointRawDataV1 dto, MdmSupplyPointDataCategory category, ITrnContext context)
        {
            MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(dto.DeviceId, context.Encryptor);
            UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPointId, context.Encryptor);

            return new M_IUTD
            {
                IDN = keyUte.IDN,
                CODE = dto.Code,
                DTA = dto.PeriodFrom ?? DateTime.Now,
                DTU = dto.PeriodFrom ?? DateTime.Now,
                KUT = keyUte.KUT,
                DTC = dto.DeviceCommunicationDate,
                DTE = dto.ReceivingDate ?? DateTime.Now,
                KSE = keyMse?.KSE,
                RSRC = dto.Source,
                TSRC = dto.DataSourceKind,
                VAL = dto.RawValue,
                CAT = category,
            };
        }

        public static M_IUTD MapInternalSupplyPointDataV1(InternalSupplyPointDataV1 dto, ITrnContext context)
        {
            M_IUTD miutd = MapInternalSupplyPointDataV1(dto, dto.Category, context);
            M_IUTDKEY key = TrnModelKey.FromId<M_IUTDKEY>(dto.Id, context.Encryptor);

            if (key.IsValid())
            {
                miutd.IDN = key.IDN;
                miutd.CODE = key.CODE;
                miutd.DTA = key.DTA;
                miutd.KUT = key.KUT;
            }

            miutd.DTU = dto.PeriodTo ?? miutd.DTA;

            return miutd;
        }

        public static M_IUTD Clone(M_IUTD m_iutd, ITrnContext context)
        {
            return m_iutd.SerializeAsJson(context).DeserializeJson<M_IUTD>(context);
        }

        public static SupplyPointTariffConfigurationV1 MapSupplyPointTariffConfigurationV1(M_IUTD item, string supplyPointCode, ITrnContext context)
        {
            var weekTariffConfiguration = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(item.VAL, context);

            var dto = new SupplyPointTariffConfigurationV1
            {
                SupplyPointCode = supplyPointCode,
                TariffCode = weekTariffConfiguration?.TariffCode,
                TariffConfigurations = weekTariffConfiguration?.TariffConfigurations,
            };

            return dto;
        }
        
    }
}
