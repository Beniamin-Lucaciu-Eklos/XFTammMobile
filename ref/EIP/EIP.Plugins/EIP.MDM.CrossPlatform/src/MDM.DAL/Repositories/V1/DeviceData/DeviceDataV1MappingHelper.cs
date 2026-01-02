using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.Tamm.Abstractions.Devices;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData
{
    public static class DeviceDataV1MappingHelper
    {
        public static DeviceDataV1 MapDeviceDataV1(M_IDEDEx midedEx, ITrnContext context)
        {
            DeviceDataV1 dto = new DeviceDataV1();

            if (!midedEx.IsValid())
                return dto;

            dto.Id = midedEx.GetId(context.Encryptor);
            dto.Code = midedEx.CODE;
            dto.Description = MapCodeDescription(midedEx.CODE, context);
            dto.Value = midedEx.VAL;
            dto.ValueDescription = MapValueDescription(midedEx.VAL);
            dto.PeriodFrom = midedEx.DTA;
            dto.PeriodTo = midedEx.DTU;
            dto.DeviceCommunicationDate = midedEx.DTC;
            dto.ReceivingDate = midedEx.DTE;
            dto.UnitOfMeasurement = MapUnitOfMeasurement(midedEx.UOM, context);
            dto.Source = midedEx.RSRC.Wrap(context);
            dto.DataSourceKind = midedEx.TSRC.Wrap(context);
            dto.Category = midedEx.CAT.Wrap(context);
            dto.StorageKind = MapMdmDeviceDataStorageKind(midedEx.CODE, context).Wrap(context);
            dto.Device = MapWarehouseDeviceV1(midedEx, context);
            dto.Kind = MapMdmDeviceRawDataKind(midedEx.CODE, context);

            return dto;
        }

        public static InternalDeviceRawDataToExportV1 MapDeviceDataToExport(M_IDEDT_Ext midedtExt, IMdmContext context)
        {
            var dto = new InternalDeviceRawDataToExportV1();

            if (!midedtExt.IsValid())
                return dto;

            dto.Id = midedtExt.GetId(context.Encryptor);
            dto.Destination = midedtExt.TDEST;
            dto.StartDate = midedtExt.DTS;
            dto.Idn = midedtExt.IDN;
            dto.Kse = midedtExt.KSE;
            dto.DataCode = midedtExt.CODE;
            dto.AcquisitionDate = midedtExt.DTA;
            dto.ReceivingDate = midedtExt.DTE;
            dto.CommunicationDate = midedtExt.DTC;
            dto.Source = midedtExt.RSRC;
            dto.SourceKind = midedtExt.TSRC;
            dto.DataCategory = midedtExt.CAT;
            dto.Raw = midedtExt.VAL;
            dto.UnitOfMeasure = midedtExt.UOM;
            dto.CodUte = midedtExt.CODUTE;
            dto.CodMse = midedtExt.CODMSE;

            return dto;
        }

        public static List<M_IDEDTH> MapExportedDeviceDataList(List<InternalSentErpDeviceDataV1> sentErpDeviceData, IMdmContext context)
        {
            List<M_IDEDTH> items = sentErpDeviceData.Select(x => MapSentErpDeviceData(x, context)).ToList();
            return items;
        }

        public static M_IDEDTH MapSentErpDeviceData(InternalSentErpDeviceDataV1 sentData, ITrnContext context)
        {
            return new M_IDEDTH()
            {
                DTP = sentData.SendDate ?? DateTime.Now,
                TDEST = sentData.DeviceData.Destination,
                DTS = sentData.DeviceData.StartDate,
                IDN = sentData.DeviceData.Idn,
                KSE = sentData.DeviceData.Kse,
                CODE = sentData.DeviceData.DataCode,
                DTA = sentData.DeviceData.AcquisitionDate,
                DTE = sentData.DeviceData.ReceivingDate,
                DTC = sentData.DeviceData.CommunicationDate,
                RSRC = sentData.DeviceData.Source,
                TSRC = sentData.DeviceData.SourceKind,
                CAT = sentData.DeviceData.DataCategory,
                VAL = sentData.DeviceData.Raw,
                UOM = sentData.DeviceData.UnitOfMeasure,
                DATRS = sentData.RequestSent,
                DATOR = sentData.OutcomeReceived,
            };
        }

        public static DeviceDataExtendedV1 MapDeviceDataExtendedV1(M_IDEDExEx midedEx, ITrnContext context)
        {
            DeviceDataExtendedV1 dto = new DeviceDataExtendedV1();

            if (!midedEx.IsValid())
                return dto;

            dto.Id = midedEx.GetId(context.Encryptor);
            dto.Code = midedEx.CODE;
            dto.Description = MapCodeDescription(midedEx.CODE, context);
            dto.Value = midedEx.VAL;
            dto.ValueDescription = MapValueDescription(midedEx.VAL);
            dto.PeriodFrom = midedEx.DTA;
            dto.PeriodTo = midedEx.DTU;
            dto.DeviceCommunicationDate = midedEx.DTC;
            dto.ReceivingDate = midedEx.DTE;
            dto.UnitOfMeasurement = MapUnitOfMeasurement(midedEx.UOM, context);
            dto.Source = midedEx.RSRC.Wrap(context);
            dto.DataSourceKind = midedEx.TSRC.Wrap(context);
            dto.Category = midedEx.CAT.Wrap(context);
            dto.StorageKind = MapMdmDeviceDataStorageKind(midedEx.CODE, context).Wrap(context);
            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(midedEx, context);
            dto.Customer = MapCustomerMainInfoV1(midedEx, context);
            dto.Device = MapWarehouseDeviceV1(midedEx, context);
            dto.Kind = MapMdmDeviceRawDataKind(midedEx.CODE, context);

            return dto;
        }

        public static DeviceDataExtendedV1 MapCurrentDeviceDataExtendedV1(M_IDEDCEx midedcEx, ITrnContext context)
        {
            DeviceDataExtendedV1 dto = new DeviceDataExtendedV1();

            if (!midedcEx.IsValid())
                return dto;

            dto.Id = midedcEx.GetId(context.Encryptor);
            dto.Code = midedcEx.CODE;
            dto.Description = MapCodeDescription(midedcEx.CODE, context);
            dto.Value = midedcEx.VAL;
            dto.ValueDescription = MapValueDescription(midedcEx.VAL);
            dto.PeriodFrom = midedcEx.DTA;
            dto.PeriodTo = midedcEx.DTA;
            dto.DeviceCommunicationDate = midedcEx.DTC;
            dto.ReceivingDate = midedcEx.DTE;
            dto.UnitOfMeasurement = MapUnitOfMeasurement(midedcEx.UOM, context);
            dto.Source = midedcEx.RSRC.Wrap(context);
            dto.DataSourceKind = midedcEx.TSRC.Wrap(context);
            dto.Category = midedcEx.CAT.Wrap(context);
            dto.StorageKind = MapMdmDeviceDataStorageKind(midedcEx.CODE, context).Wrap(context);
            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(midedcEx, context);
            dto.Customer = MapCustomerMainInfoV1(midedcEx, context);
            dto.Device = MapWarehouseDeviceV1(midedcEx, context);
            dto.Kind = MapMdmDeviceRawDataKind(midedcEx.CODE, context);

            return dto;
        }

        public static InternalDeviceDataForAlarmProcessingV1 MapForAlarmProcessing(M_IDEDA_KS ideda, IMdmContext context)
        {
            if (!ideda.IsValid())
                return null;

            var result = new InternalDeviceDataForAlarmProcessingV1();

            result.Id = ideda.ID;
            result.DeviceId = (new MSEKEY() { IDN = ideda.IDN, KSE = ideda.KSE }).GetId(context.Encryptor);
            result.DataCode = ideda.CODE;
            result.AcquisitionDate = ideda.DTA;
            result.RawValue = ideda.VAL;
            result.UnitOfMeasure = ideda.UOM;
            result.ServiceKind = ideda.KS;

            return result;
        }

        private static string MapCodeDescription(string deviceDataCode, ITrnContext context)
        {
            try
            {
                var resource = MdmDeviceDataCodeExtensions.GetDeviceDataCodeResource(deviceDataCode, context.Resources, context.User.GetCultureInfo());

                return !resource.IsNullOrEmpty() ? resource : deviceDataCode;
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);

                return deviceDataCode;
            }
        }

        private static string MapValueDescription(string deviceDataVal)
        {
            return string.Empty;
        }

        private static MdmDeviceDataStorageKind? MapMdmDeviceDataStorageKind(string deviceDataCode, ITrnContext context)
        {
            try
            {
                var deviceRawDataKind = DeviceRawDataV1MappingHelper.MapDeviceDataCodeToDeviceRawDataKind(deviceDataCode);

                if (deviceRawDataKind == MdmDeviceRawDataKind.Custom)
                    return null;

                var deviceDataDefaults = DeviceRawDataV1MappingHelper.MapDeviceRawDataKindToDeviceDataDefaults(deviceRawDataKind);

                return deviceDataDefaults?.StorageKind;
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                return null;
            }
        }

        private static MdmDeviceRawDataKind? MapMdmDeviceRawDataKind(string deviceDataCode, ITrnContext context)
        {
            try
            {
                var deviceRawDataKind = DeviceRawDataV1MappingHelper.MapDeviceDataCodeToDeviceRawDataKind(deviceDataCode);

                return deviceRawDataKind;
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                return null;
            }
        }

        private static CustomerMainInfoV1 MapCustomerMainInfoV1(M_IDEDExEx midedDDEx, ITrnContext context)
        {
            var dto = new CustomerMainInfoV1();

            var keyUfi = new UFIKEY() { IDN = midedDDEx.IDN, KUF = midedDDEx.KUF };
            var keyUtu = new UTUKEY() { IDN = midedDDEx.IDN, KUU = midedDDEx.KUU };

            if (!keyUfi.IsValid() && !keyUtu.IsValid())
                return dto;

            dto.Id = keyUfi.IsValid() ? keyUfi.GetId(context.Encryptor) : keyUtu.GetId(context.Encryptor);
            dto.Code = midedDDEx.CODUU;
            dto.Description = midedDDEx.DESCR;

            return dto;
        }

        private static CustomerMainInfoV1 MapCustomerMainInfoV1(M_IDEDCEx midedcEx, ITrnContext context)
        {
            var dto = new CustomerMainInfoV1();

            var keyUfi = new UFIKEY() { IDN = midedcEx.IDN, KUF = midedcEx.KUF };
            var keyUtu = new UTUKEY() { IDN = midedcEx.IDN, KUU = midedcEx.KUU };

            if (!keyUfi.IsValid() && !keyUtu.IsValid())
                return dto;

            dto.Id = keyUfi.IsValid() ? keyUfi.GetId(context.Encryptor) : keyUtu.GetId(context.Encryptor);
            dto.Code = midedcEx.CODUU;
            dto.Description = midedcEx.DESCR;

            return dto;
        }

        private static WarehouseDeviceV1 MapWarehouseDeviceV1(M_IDEDEx midedEx, ITrnContext context)
        {
            MSEEx mseEx = new MSEEx()
            {
                IDN = midedEx.IDN,
                KSE = midedEx.KSE,
                CODMSE = midedEx.CODMSE,
                MAM = midedEx.MAM,
                MOM = midedEx.MOM,
                BRAND_MODEL = midedEx.BRAND_MODEL,
                KS = midedEx.KS,
                TTM = midedEx.TTM,
                CODMTE = midedEx.CODMTE,
                CLM = midedEx.CLM,
                NCM = midedEx.NCM,
                POI = midedEx.POI,
                POM = midedEx.POM,
                FMS = midedEx.FMS,
                FTYM = midedEx.FTYM,
                TYP = midedEx.TYP,
                IDTLT = midedEx.IDTLT,
                PROTOCOL = midedEx.PROTOCOL,
                VF = midedEx.VF,
                DNE1 = midedEx.DNE1,
            };

            return WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseEx, context);
        }

        private static WarehouseDeviceV1 MapWarehouseDeviceV1(M_IDEDCEx midedcEx, ITrnContext context)
        {
            MSEEx mseEx = new MSEEx()
            {
                IDN = midedcEx.IDN,
                KSE = midedcEx.KSE,
                CODMSE = midedcEx.CODMSE,
                MAM = midedcEx.MAM,
                MOM = midedcEx.MOM,
                BRAND_MODEL = midedcEx.BRAND_MODEL,
                KS = midedcEx.KS,
                TTM = midedcEx.TTM,
                CODMTE = midedcEx.CODMTE,
                CLM = midedcEx.CLM,
                NCM = midedcEx.NCM,
                POI = midedcEx.POI,
                POM = midedcEx.POM,
                FMS = midedcEx.FMS,
                FTYM = midedcEx.FTYM,
                TYP = midedcEx.TYP,
                IDTLT = midedcEx.IDTLT,
                PROTOCOL = midedcEx.PROTOCOL,
                VF = midedcEx.VF,
                DNE1 = midedcEx.DNE1,
            };

            return WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseEx, context);
        }

        private static string MapUnitOfMeasurement(string unitOfMeasurementCode, ITrnContext context)
        {
            if (unitOfMeasurementCode.IsNullOrWhiteSpace())
                return unitOfMeasurementCode;

            try
            {
                var resource = MdmDeviceDataUnitOfMeasurementCodeExtensions.GetMdmDeviceDataUnitOfMeasurementCodeResource(unitOfMeasurementCode, context.Resources, context.User.GetCultureInfo());

                return !resource.IsNullOrEmpty() ? resource : unitOfMeasurementCode;
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                return unitOfMeasurementCode;
            }
        }
    }
}