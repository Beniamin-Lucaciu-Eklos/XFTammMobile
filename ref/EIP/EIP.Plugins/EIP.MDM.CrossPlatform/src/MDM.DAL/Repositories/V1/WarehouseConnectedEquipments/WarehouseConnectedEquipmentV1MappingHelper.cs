using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseConnectedEquipments
{
    public static class WarehouseConnectedEquipmentV1MappingHelper
    {
        public static WarehouseConnectedEquipmentV1 MapWarehouseConnectedEquipmentV1(MSEEx mseEx, ITrnContext context)
        {
            WarehouseConnectedEquipmentV1 dto = new WarehouseConnectedEquipmentV1();

            if (!mseEx.IsValid())
                return dto;

            MapWithBaseWarehouseConnectedEquipmentV1(dto, mseEx, context);

            return dto;
        }

        public static void MapWithBaseWarehouseConnectedEquipmentV1(WarehouseConnectedEquipmentV1 dto, MSEEx mseEx, ITrnContext context)
        {
            dto.Id = mseEx.GetId(context.Encryptor);
            dto.SerialNumber = mseEx.CODMSE;
            dto.Brand = mseEx.MAM;
            dto.Model = mseEx.MOM;
            dto.Description = mseEx.BRAND_MODEL;
            dto.Service = mseEx.KS.Wrap(context);
            dto.SizeClass = (mseEx.KS == MdmServiceKind.Electric ? SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.TTM, mseEx.CODMTE) : SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.CLM)).Wrap(context);
            //dto.MeasurementConversion = null; //mmuEx.FSL o TBD;
            dto.Digits = mseEx.NCM;
            dto.MinimumSize = mseEx.POI;
            dto.MaximumSize = mseEx.POM;
            dto.Status = mseEx.FMS.Wrap(context);
            dto.Kind = SupplyPointConnectedEquipmentV1MappingHelper.MapMdmDeviceKind(mseEx.TYP).Wrap(context);
            dto.ConnectedEquipmentKind = SupplyPointConnectedEquipmentV1MappingHelper.MapMdmConnectedEquipmentKind(mseEx.TYP).Wrap(context);

            dto.Detail1 = null;
            dto.Detail2 = null;
            dto.Detail3 = null;
            if (dto.ConnectedEquipmentKind == MdmConnectedEquipmentKind.Sim)
            {
                dto.Brand = mseEx.OPE;
                dto.Model = null;
                dto.Detail1 = mseEx.TEL;
                dto.Detail2 = mseEx.PIN;
                dto.Detail3 = mseEx.PUK;
            }
            dto.HesProtocol = mseEx.PROTOCOL.ToDeviceHesProtocolV1();
            dto.RemoteReadingId = mseEx.IDTLT;
            dto.CommunicationParameters = SupplyPointMeterV1MappingHelper.MapDeviceCommunicationParametersV1(mseEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(mseEx, context);
        }

        public static MSE MapSimWarehouseConnectedEquipmentV1(WarehouseConnectedEquipmentV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            MSE mse = new MSE();

            MapSimWithWarehouseConnectedEquipmentV1(mse, dto, ups, upd, context);

            return mse;
        }

        public static void MapSimWithWarehouseConnectedEquipmentV1(MSE mse, WarehouseConnectedEquipmentV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(dto.Id, context.Encryptor);

            mse.IDN = keyMse.IDN ?? null;
            mse.KSE = keyMse.KSE ?? null;
            mse.CODMSE = dto.SerialNumber;
            mse.KS = dto.Service.Value.Value;
            mse.TYP = dto.ConnectedEquipmentKind.GetDbValue();
            mse.OPE = dto.Brand;
            mse.TEL = dto.Detail1;
            mse.PIN = dto.Detail2;
            mse.PUK = dto.Detail3;
            mse.FMS = dto.Status.Value.Value;
            mse.UPS = ups;
            mse.UPD = upd;
        }

        public static void MapSimWithWarehouseConnectedEquipmentV1(MMC mmc, WarehouseConnectedEquipmentV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            MMCKEY keyMmc = TrnModelKey.FromId<MMCKEY>(dto.Id, context.Encryptor);

            mmc.IDN = keyMmc.IDN ?? null;
            mmc.KMC = keyMmc.KMC ?? null;
            mmc.CODMMC = dto.SerialNumber;
            mmc.TYC = dto.ConnectedEquipmentKind.Value.Value;
            mmc.OPE = dto.Brand;
            mmc.TEL = dto.Detail1;
            mmc.PIN = dto.Detail2;
            mmc.PUK = dto.Detail3;
            mmc.UPS = ups;
            mmc.UPD = upd;
        }
    }
}