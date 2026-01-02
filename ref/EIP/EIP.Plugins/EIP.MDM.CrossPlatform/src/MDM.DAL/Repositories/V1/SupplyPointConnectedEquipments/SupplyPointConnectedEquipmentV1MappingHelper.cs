using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.ConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using TUFramework.TerranovaORM.StringDateTimeModes;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConnectedEquipments
{
    public static class SupplyPointConnectedEquipmentV1MappingHelper
    {
        public static SupplyPointConnectedEquipmentV1 MapSupplyPointConnectedEquipmentV1(MMCEx mmcEx, ITrnContext context)
        {
            SupplyPointConnectedEquipmentV1 dto = new SupplyPointConnectedEquipmentV1();

            if (!mmcEx.IsValid())
                return dto;

            dto.Id = mmcEx.GetId(context.Encryptor);
            dto.InstallationDate = mmcEx.DCON;
            dto.RemovalDate = mmcEx.DCOF;
            dto.ConnectedEquipment = MapConnectedEquipmentV1(mmcEx, context);
            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(mmcEx, context);

            return dto;
        }



        public static InstalledConnectedEquipmentV1 MapInstalledConnectedEquipmentV1(MSEEx mseEx, ITrnContext context)
        {
            SupplyPointConnectedEquipmentV1 dto = new SupplyPointConnectedEquipmentV1();

            if (mseEx.IDN.IsNullOrEmpty() || mseEx.KMC.IsNullOrEmpty())
                return dto;

            dto.Id = new MMCKEY() { IDN = mseEx.IDN, KMC = mseEx.KMC }.GetId(context.Encryptor);
            dto.InstallationDate = mseEx.DCON;
            dto.RemovalDate = mseEx.DCOF.HasValue && mseEx.DCOF.Value == DateTime.MaxValue ? null : mseEx.DCOF;

            return dto;
        }

        public static ConnectedEquipmentV1 MapConnectedEquipmentV1(MMCEx mmcEx, ITrnContext context)
        {
            ConnectedEquipmentV1 dto = new ConnectedEquipmentV1();

            if (mmcEx.IDN.IsNullOrWhiteSpace() || mmcEx.KSE.IsNullOrWhiteSpace())
                return dto;

            dto.Id = new MSEKEY() { IDN = mmcEx.IDN, KSE = mmcEx.KSE }.GetId(context.Encryptor);
            dto.SerialNumber = mmcEx.CODMMC;
            dto.Description = mmcEx.BRAND_MODEL;
            dto.Brand = mmcEx.MAC;
            dto.Model = mmcEx.MOC;
            dto.Kind = MapMdmDeviceKind(mmcEx.TYC).Wrap(context);
            dto.Service = mmcEx.KS.Wrap(context);
            dto.SizeClass = (mmcEx.KS == MdmServiceKind.Electric ? SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mmcEx.TTM, mmcEx.CODMTE) : SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(mmcEx.CLM)).Wrap(context);
            dto.Digits = mmcEx.NCC;
            dto.MinimumSize = mmcEx.POI;
            dto.MaximumSize = mmcEx.POM;
            dto.HesProtocol = mmcEx.PROTOCOL.ToDeviceHesProtocolV1();
            dto.RemoteReadingId = mmcEx.IDTLT;
            dto.CommunicationParameters = SupplyPointMeterV1MappingHelper.MapDeviceCommunicationParametersV1(mmcEx, context);
            dto.ConnectedEquipmentKind = mmcEx.TYC.Wrap(context);
            dto.Detail1 = null;
            dto.Detail2 = null;
            dto.Detail3 = null;
            if (mmcEx.TYC == MdmConnectedEquipmentKind.Sim)
            {
                dto.Brand = mmcEx.OPE;
                dto.Model = null;
                dto.Detail1 = mmcEx.TEL;
                dto.Detail2 = mmcEx.PIN;
                dto.Detail3 = mmcEx.PUK;
            }

            return dto;
        }

        //TODO: exsist tryParse method?
        public static MdmDeviceKind? MapMdmDeviceKind(MdmConnectedEquipmentKind ce)
        {
            if (ce == MdmConnectedEquipmentKind.GasVolumeCorrector)
                return MdmDeviceKind.GasVolumeCorrector;

            else if (ce == MdmConnectedEquipmentKind.GasVolumeCorrectorWithIntegratedModem)
                return MdmDeviceKind.GasVolumeCorrectorWithIntegratedModem;

            else if (ce == MdmConnectedEquipmentKind.Modem)
                return MdmDeviceKind.Modem;

            else if (ce == MdmConnectedEquipmentKind.Sim)
                return MdmDeviceKind.Sim;

            return null;
        }

        public static MdmDeviceKind? MapMdmDeviceKind(string typ)
        {
            if (typ == MdmDeviceKind.GasVolumeCorrector.GetDbValue())
                return MdmDeviceKind.GasVolumeCorrector;

            if (typ == MdmDeviceKind.GasVolumeCorrectorWithIntegratedModem.GetDbValue())
                return MdmDeviceKind.GasVolumeCorrectorWithIntegratedModem;

            if (typ == MdmDeviceKind.Modem.GetDbValue())
                return MdmDeviceKind.Modem;

            if (typ == MdmDeviceKind.Sim.GetDbValue())
                return MdmDeviceKind.Sim;

            if (typ == MdmDeviceKind.ReactiveMeasure.GetDbValue())
                return MdmDeviceKind.ReactiveMeasure;

            if (typ == MdmDeviceKind.PeakMeasure.GetDbValue())
                return MdmDeviceKind.PeakMeasure;

            if (typ == MdmDeviceKind.ActiveMeasure2.GetDbValue())
                return MdmDeviceKind.ActiveMeasure2;

            if (typ == MdmDeviceKind.ActiveMeasure3.GetDbValue())
                return MdmDeviceKind.ActiveMeasure3;

            if (typ == MdmDeviceKind.ElectricalCurrentTransformer.GetDbValue())
                return MdmDeviceKind.ElectricalCurrentTransformer;

            if (typ == MdmDeviceKind.VoltageTransformer.GetDbValue())
                return MdmDeviceKind.VoltageTransformer;

            return null;
        }

        public static MdmConnectedEquipmentKind? MapMdmConnectedEquipmentKind(string typ)
        {
            if (typ == MdmConnectedEquipmentKind.GasVolumeCorrector.GetDbValue())
                return MdmConnectedEquipmentKind.GasVolumeCorrector;

            if (typ == MdmConnectedEquipmentKind.GasVolumeCorrectorWithIntegratedModem.GetDbValue())
                return MdmConnectedEquipmentKind.GasVolumeCorrectorWithIntegratedModem;

            if (typ == MdmConnectedEquipmentKind.Modem.GetDbValue())
                return MdmConnectedEquipmentKind.Modem;

            if (typ == MdmConnectedEquipmentKind.Sim.GetDbValue())
                return MdmConnectedEquipmentKind.Sim;

            if (typ == MdmConnectedEquipmentKind.ReactiveMeasure.GetDbValue())
                return MdmConnectedEquipmentKind.ReactiveMeasure;

            if (typ == MdmConnectedEquipmentKind.PeakMeasure.GetDbValue())
                return MdmConnectedEquipmentKind.PeakMeasure;

            if (typ == MdmConnectedEquipmentKind.ActiveMeasure2.GetDbValue())
                return MdmConnectedEquipmentKind.ActiveMeasure2;

            if (typ == MdmConnectedEquipmentKind.ActiveMeasure3.GetDbValue())
                return MdmConnectedEquipmentKind.ActiveMeasure3;

            if (typ == MdmConnectedEquipmentKind.ElectricalCurrentTransformer.GetDbValue())
                return MdmConnectedEquipmentKind.ElectricalCurrentTransformer;

            if (typ == MdmConnectedEquipmentKind.VoltageTransformer.GetDbValue())
                return MdmConnectedEquipmentKind.VoltageTransformer;

            return null;
        }

        public static void MapWithBaseSupplyPointConnectedEquipmentV1(MMC mmc, SupplyPointConnectedEquipmentV1 dto, string ups, DateTime upd, ITrnContext context)
        {
            MMUKEY keyMmu = UTEKEY.FromId<MMUKEY>(dto.Id, context.Encryptor);
            UTEKEY keyUte = UTEKEY.FromId<UTEKEY>(dto.SupplyPoint.Id, context.Encryptor);
            MSEKEY keyMse = UTEKEY.FromId<MSEKEY>(dto.ConnectedEquipment.Id, context.Encryptor);

            mmc.IDN = keyMmu.IDN;
            mmc.KMU = keyMmu.KMU;
            mmc.KUT = keyUte.KUT;
            mmc.KSE = keyMse.KSE;
            mmc.DCON = dto.InstallationDate;
            mmc.DCOF = dto.RemovalDate;
            mmc.UPS = ups;
            mmc.UPD = upd;
        }
    }
}