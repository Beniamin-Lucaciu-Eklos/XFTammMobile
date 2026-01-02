using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware
{
    public static class DeviceFirmwareV1MappingHelper
    {
        private const string NeedAlignOnHes = "X";

        public static InternalDeviceFirmwareV1 MapInternalDeviceFirmwareV1(M_FRMW frmw, ITrnContext context)
        {
            var ifrmw = new InternalDeviceFirmwareV1();

            ifrmw.Id = frmw.GetId(context.Encryptor);
            ifrmw.CompanyId = frmw.IDN;
            ifrmw.FileName = frmw.FLN;
            ifrmw.ContentId = frmw.IDFW;
            ifrmw.Description = frmw.DES;
            ifrmw.Status = frmw.FST;
            ifrmw.HesProtocolCode = frmw.PRT;
            ifrmw.Content = frmw.DAT;
            ifrmw.AdditionalInformation = frmw.INFO;
            ifrmw.CreationDate = frmw.UCD;
            ifrmw.LastUpdateDate = frmw.UPD;
            ifrmw.LastEditingOperator = frmw.UPS;
            ifrmw.HesLastUpdate = frmw.UHD;
            ifrmw.NeedAlignOnHes = frmw.FHD;
            ifrmw.ProcessTag = frmw.PTAG;

            return ifrmw;
        }

        private static InternalDeviceFirmwarePluginV1 MapInternalFirmwarePluginV1(M_FRMWEx frmwEx, List<M_PLG> plgList, ITrnContext context)
        {
            var ifrmwPlg = new InternalDeviceFirmwarePluginV1();

            ifrmwPlg.Id = frmwEx.GetId(context.Encryptor);
            ifrmwPlg.FileName = frmwEx.FLN;
            ifrmwPlg.Status = frmwEx.FST;
            ifrmwPlg.LastUpdateDate = frmwEx.UPD;
            ifrmwPlg.HesLastUpdate = frmwEx.UHD;
            ifrmwPlg.HesProtocolCode = frmwEx.PRT;
            ifrmwPlg.Content = frmwEx.DAT;
            ifrmwPlg.PluginList = MapInternalHesPluginMainInfoV1(plgList, context);

            return ifrmwPlg;
        }

        private static List<InternalHesPluginMainInfoV1> MapInternalHesPluginMainInfoV1(List<M_PLG> plgList, ITrnContext context)
        {
            var list = new List<InternalHesPluginMainInfoV1>();

            plgList.ForEach(plg => list.Add(HesPluginV1MappingHelper.MapInternalHesPluginV1(plg, context)));

            return list;
        }

        public static DeviceFirmwareInfoV1 MapDeviceFirmwareInfoV1(M_FRMWEx frmwEx, ITrnContext context)
        {
            DeviceFirmwareInfoV1 dto = new DeviceFirmwareInfoV1();

            if (!frmwEx.IsValid())
                return dto;

            dto.Id = frmwEx.GetId(context.Encryptor);
            dto.File = new TrnWebApiFileInfo() { Name = frmwEx.FLN };
            dto.ContentId = frmwEx.IDFW;
            dto.Description = frmwEx.DES;
            dto.Status = frmwEx.FST.Wrap(context);
            dto.HesProtocol = frmwEx.PRT.ToDeviceHesProtocolV1();
            dto.AdditionalInfo = MapDeviceFirmwareAdditionalInfoV1(frmwEx, context);
            dto.CreationDate = frmwEx.UCD;
            dto.UpdateDate = frmwEx.UPD;
            dto.HesAlignmentDate = frmwEx.UHD;
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(frmwEx, context);

            return dto;
        }

        public static DeviceFirmwareAdditionalInfoV1 MapDeviceFirmwareAdditionalInfoV1(M_FRMWEx frmwEx, ITrnContext context)
        {
            DeviceFirmwareAdditionalInfoV1 dto = new DeviceFirmwareAdditionalInfoV1();

            if (frmwEx.INFO.IsNullOrWhiteSpace())
                return dto;

            dto = frmwEx.INFO.DeserializeJson<DeviceFirmwareAdditionalInfoV1>(context);

            return dto;
        }

        public static M_FRMW MapDeviceFirmwareV1(DeviceFirmwareV1 dto, string fileName, byte[] content, ITrnContext context)
        {
            SINFOKEY keySinfo = SINFOKEY.FromId<SINFOKEY>(dto.Company.Id, context.Encryptor);

            var frmw = new M_FRMW();
            frmw.IDN = keySinfo.IDN;
            frmw.FLN = fileName;
            frmw.IDFW = keySinfo.IDN + "_" + fileName;
            frmw.DES = dto.Description;
            frmw.PRT = dto.HesProtocolCode;
            frmw.DAT = content;
            frmw.INFO = (dto.AdditionalInfo == null ? new DeviceFirmwareAdditionalInfoV1() : dto.AdditionalInfo).TrySerializeAsJson(context);

            return frmw;
        }

        public static M_FRMW MapDeviceFirmwareEditV1(DeviceFirmwareEditV1 dto, ITrnContext context)
        {
            M_FRMWKEY key = M_FRMWKEY.FromId<M_FRMWKEY>(dto.Id, context.Encryptor);

            var frmw = new M_FRMW();
            frmw.IDN = key.IDN;
            frmw.FLN = key.FLN;
            frmw.DES = dto.Description;
            frmw.PRT = dto.HesProtocolCode;
            frmw.INFO = (dto.AdditionalInfo == null ? new DeviceFirmwareAdditionalInfoV1() : dto.AdditionalInfo).TrySerializeAsJson(context);

            return frmw;
        }

        private static TrnEnum<MdmServiceKind> MapMeterService(string xlutLKS, ITrnContext context)
        {
            return xlutLKS.TryParseDbValue<MdmServiceKind>(context);
        }
    }
}