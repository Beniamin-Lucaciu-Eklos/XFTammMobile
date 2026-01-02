using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices
{
    public static class WarehouseDeviceV1MappingHelper
    {
        public static WarehouseDeviceV1 MapWarehouseDeviceV1(MSEEx mseEx, ITrnContext context)
        {
            WarehouseDeviceV1 dto = new WarehouseDeviceV1();

            FillWarehouseDeviceV1(dto, mseEx, context);

            dto.Description = mseEx.BRAND_MODEL;
            dto.SizeClass = (mseEx.KS == MdmServiceKind.Electric ? SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.TTM, mseEx.CODMTE) : SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.CLM)).Wrap(context);
            dto.HesProtocol = mseEx.PROTOCOL.ToDeviceHesProtocolV1();
            dto.CommunicationParameters = SupplyPointMeterV1MappingHelper.MapDeviceCommunicationParametersV1(mseEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(mseEx, context);

            return dto;
        }
        public static WarehouseDeviceExtendedV1 MapWarehouseDeviceExtendedV1(MSEEx mseEx, ITrnContext context)
        {
            WarehouseDeviceExtendedV1 dto = new WarehouseDeviceExtendedV1();

            FillWarehouseDeviceV1(dto, mseEx, context);

            dto.Description = mseEx.BRAND_MODEL;
            dto.SizeClass = (mseEx.KS == MdmServiceKind.Electric ? SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.TTM, mseEx.CODMTE) : SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mseEx.CLM)).Wrap(context);
            dto.HesProtocol = mseEx.PROTOCOL.ToDeviceHesProtocolV1();
            dto.CommunicationParameters = SupplyPointMeterV1MappingHelper.MapDeviceCommunicationParametersV1(mseEx, context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(mseEx, context);
            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(mseEx, context);
            return dto;
        }
        
        public static WarehouseDeviceV1 MapWarehouseDeviceV1(MSE mse, ITrnContext context)
        {
            WarehouseDeviceV1 dto = new WarehouseDeviceV1();

            FillWarehouseDeviceV1(dto, mse, context);

            return dto;
        }

        public static void FillWarehouseDeviceV1(WarehouseDeviceV1 dto, MSE mse, ITrnContext context)
        {
            if (mse.IsValid())
            {
                dto.Id = mse.GetId(context.Encryptor);
                dto.SerialNumber = mse.CODMSE;
                dto.Brand = mse.MAM;
                dto.Model = mse.MOM;
                dto.Service = mse.KS.Wrap(context);
                dto.Digits = mse.NCM;
                dto.MinimumSize = mse.POI;
                dto.MaximumSize = mse.POM;
                dto.Status = mse.FMS.Wrap(context);
                dto.RemoteReadingId = mse.IDTLT;

                dto.Kind = null; //default value
                if (mse.TYP.IsNullOrWhiteSpace() && mse.FTYM.IsNullOrWhiteSpace())
                    dto.Kind = MdmDeviceKind.Meter.Wrap(context);
                if (mse.TYP.IsNullOrWhiteSpace() && mse.FTYM == "C")
                    dto.Kind = MdmDeviceKind.SmartMeter.Wrap(context);
                else
                    dto.Kind = SupplyPointConnectedEquipmentV1MappingHelper.MapMdmDeviceKind(mse.TYP).Wrap(context);

                dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(mse, context);
            }
        }

        public static InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> MapForTammExtendedSynchronization(M_MSEEX_MMU orm, ITrnContext context)
        {
            InternalWarehouseDeviceForTammSynchronizationV1 actualFields = null;
            if (!orm.MSEIDN.IsNullOrEmpty())
            {
                actualFields = new InternalWarehouseDeviceForTammSynchronizationV1()
                {
                    Service = orm.KS,
                    HesProtocolCode = orm.PRT_VCHECK,
                    RemoteReadingId = orm.IDTLT,
                    DisableClockSynchronization = orm.NCLK,
                    SerialNumber = orm.CODMSE,
                    DeviceStatus = orm.FMS,
                    InstallationDate = orm.DMON,
                    CommunicationModeForElectricDevices = orm.FCM,
                };
            }

            var item = new InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>()
            {  
                ActualFields = actualFields,
                Id = orm.GetId(context.Encryptor),
                SupplyPointCode = orm.CODUTE,
                CompanyId = (new SINFOKEY() { IDN = orm.IDN }).GetId(context.Encryptor),
                LastUpdate = orm.UPD.ToString().TryUnPackDateTimeyyyyMMddHHmmss(),
                StoredFields = orm.VCHECK.DeserializeJson<InternalWarehouseDeviceForTammSynchronizationV1>(context),
            };

            return item;
        }

        public static InternalExpectedDeviceComunication MapForInternalExpectedDeviceComunication(M_MSEEX_MMU orm, ITrnContext context)
        {
            return new InternalExpectedDeviceComunication()
            {
                ActualFields = new InternalWarehouseDeviceForTammSynchronizationV1() { HesProtocolCode = orm.PRT_VCHECK, RemoteReadingId = orm.IDTLT, DisableClockSynchronization = orm.NCLK, SerialNumber = orm.CODMSE },
                Id = orm.GetId(context.Encryptor),
                CompanyId = (new SINFOKEY() { IDN = orm.IDN }).GetId(context.Encryptor),               
                LastUpdate = orm.UPD.ToString().TryUnPackDateTimeyyyyMMddHHmmss(),
                StoredFields = orm.VCHECK.DeserializeJson<InternalWarehouseDeviceForTammSynchronizationV1>(context),
                ServiceKind = orm.KS,
                LastDayComputation = orm.DTXLYCOMD,
                SupplyPointMeterInstallationDate = orm.DMON,
                SupplyPointMeterRemovalDate = orm.DMOF
            };
        }
    }
}