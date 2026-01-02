using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged
{
    public static class CommunicationsTraceLoggedV1MappingHelper
    {
        public static M_MDMCOMTRACE MapInternalCommunicationsTraceLoggedV1(InternalCommunicationsTraceBufferedV1 dto, ITrnContext context)
        {
            return new M_MDMCOMTRACE()
            {
                IDN = dto.CompanyId,
                DTC = dto.CommunicationTimestamp,
                EXTS = dto.ExternalSystem,
                TECH = dto.Technology,
                CVAL = dto.RawValue,
                DIR = dto.Direction,
                FST = dto.CommunicationStatus,
                FSTD = dto.CommunicationStatusDetails,
                CTYP = dto.ContentType,
                QTYP = dto.CommunicationType,
                URL = dto.Url,
                ADDR = dto.Address,
                DAT = dto.AdditionalContent.TrySerializeAsJson(context),
                UCD = dto.CreationTimestamp == DateTime.MinValue ? DateTime.Now : dto.CreationTimestamp,
            };
        }

        public static List<M_MDMCOMTRACE> MapInternalCommunicationsTraceLoggedV1(List<InternalCommunicationsTraceBufferedV1> dtoItems, ITrnContext context)
        {
            var items = new List<M_MDMCOMTRACE>();
            dtoItems.ForEach(dto => items.Add(MapInternalCommunicationsTraceLoggedV1(dto, context)));
            return items;
        }

        public static InternalCommunicationsTraceBufferedV1 MapInternalCommunicationsTraceBufferedV1(M_MDMCOMTRACE item, ITrnContext context)
        {
            var dto = new InternalCommunicationsTraceBufferedV1()
            {
                CommunicationId = item.GetId(context.Encryptor),
                CompanyId = item.IDN,
                CommunicationTimestamp = item.DTC,
                ExternalSystem = item.EXTS,
                Technology = item.TECH,
                RawValue = item.CVAL,
                Direction = item.DIR,
                CommunicationStatus = item.FST,
                CommunicationStatusDetails = item.FSTD,
                ContentType = item.CTYP,
                CommunicationType = item.QTYP,
                Url = item.URL,
                Address = item.ADDR,
                CreationTimestamp = item.UCD,
                Dat = item.DAT
            };

            if (dto.Technology == MdmCommunicationsTraceTechnology.Queue)
            {
                dto.AdditionalContent = item.DAT.TryDeserializeJson<InternalCommunicationsTraceBufferedAdditionalContentForQueueTechnologyV1>(context);
            }
            else if (dto.Technology == MdmCommunicationsTraceTechnology.WebService)
            {
                dto.AdditionalContent = item.DAT.TryDeserializeJson<InternalCommunicationsTraceBufferedAdditionalContentForWebServiceTechnologyV1>(context);
            }
            // Nota - Task#55952: attualmente la funzionalità di log dei messaggi inviati tramite Web Api non viene sviluppata in quanto potenziale duplicata della medesima feature disponibile a livello di piattaforma EIP
            //else if (dto.Technology == MdmCommunicationsTraceTechnology.WebApi) { }

            return dto;
        }

        public static InternalCommunicationsTraceLoggedV1 MapInternalCommunicationsTraceLoggedV1(M_MDMCOMTRACE item, ITrnContext context)
        {
            InternalCommunicationsTraceLoggedV1 dto = new InternalCommunicationsTraceLoggedV1();

            if (!item.IsValid())
                return dto;

            FillInternalCommunicationsTraceLoggedV1(dto, item, context);

            return dto;
        }

        public static InternalCommunicationsTraceLoggedExtendedV1 MapInternalCommunicationsTraceLoggedExtendedV1(M_MDMCOMTRACEEx item, ITrnContext context, bool rawValueIsPreview = false)
        {
            InternalCommunicationsTraceLoggedExtendedV1 dto = new InternalCommunicationsTraceLoggedExtendedV1();

            if (!item.IsValid())
                return dto;

            FillInternalCommunicationsTraceLoggedV1(dto, item, context, rawValueIsPreview);

            dto.CompanyDescription = item.DNE1;

            return dto;
        }

        private static void FillInternalCommunicationsTraceLoggedV1(InternalCommunicationsTraceLoggedV1 dto, M_MDMCOMTRACE item, ITrnContext context, bool rawValueIsPreview = false)
        {
            dto.CommunicationId = item.GetId(context.Encryptor);
            dto.CommunicationTimestamp = item.DTC;
            dto.ExternalSystem = item.EXTS;
            dto.Technology = item.TECH;
            dto.RawValue = item.CVAL;
            dto.RawValueIsPreview = rawValueIsPreview;
            dto.Direction = item.DIR;
            dto.CommunicationStatus = item.FST;
            dto.CommunicationStatusDetails = item.FSTD;
            dto.ContentType = item.CTYP;
            dto.CommunicationType = item.QTYP;
            dto.Url = item.URL;
            dto.Address = item.ADDR;
            dto.CreationTimestamp = item.UCD;
            dto.Dat = item.DAT;

            if (!item.IDN.IsNullOrEmpty())
            {
                SINFOKEY sinfoKey = new SINFOKEY() { IDN = item.IDN };
                dto.CompanyId = sinfoKey.GetId(context.Encryptor);
            }

            if (dto.Technology == MdmCommunicationsTraceTechnology.Queue)
            {
                dto.AdditionalContent = item.DAT.TryDeserializeJson<InternalCommunicationsTraceLoggedAdditionalContentForQueueTechnologyV1>(context);
            }
            else if (dto.Technology == MdmCommunicationsTraceTechnology.WebService)
            {
                dto.AdditionalContent = item.DAT.TryDeserializeJson<InternalCommunicationsTraceLoggedAdditionalContentForWebServiceTechnologyV1>(context);
            }
            // Nota - Task#55952: attualmente la funzionalità di log dei messaggi inviati tramite Web Api non viene sviluppata in quanto potenziale duplicata della medesima feature disponibile a livello di piattaforma EIP
            //else if (dto.Technology == MdmCommunicationsTraceTechnology.WebApi) { }
        }
    }
}
