using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Log
{
    public static class TammMobileLogV1MappingHelper
    {
        public static M_MOBLOG MapTammMobileLicenseLogRawDataV1(TammMobileLicenseLogRawDataV1 rawData, ITrnContext context)
        {
            var m_moblog = new M_MOBLOG();
            FillM_MOBLOG(m_moblog, rawData, context);

            return m_moblog;
        }

        public static void FillM_MOBLOG(M_MOBLOG m_moblog, TammMobileLicenseLogRawDataV1 dto, ITrnContext context)
        {
            WFMKEY wfmKey = null;
            M_MOBACTKEY m_mobactKey = null;
            string idn = null;

            if (!dto.WfmId.IsNullOrEmpty())
                wfmKey = WFMKEY.FromId(dto.WfmId);

            if (!dto.LicenseId.IsNullOrEmpty())
                m_mobactKey = TrnModelKey.FromId<M_MOBACTKEY>(dto.LicenseId, context.Encryptor);

            if (m_mobactKey != null && m_mobactKey.IsValid())
            {
                dto.DeviceId = m_mobactKey.DEVICEID;
                idn = m_mobactKey.IDN;
            }

            var khht = M_MOBHHTKEY.FromId(dto.HandHeldId);

            if (idn.IsNullOrEmpty())
            {
                idn = khht?.IDN.IfNullOrEmpty(() => wfmKey?.IDN);
            }

            m_moblog.IDN = idn;
            m_moblog.DEVICEID = dto.DeviceId;
            m_moblog.DTIN = dto.Timestamp;
            m_moblog.PLATFORM = dto.Platform ?? TammMobilePlatform.Unknown;
            m_moblog.APPV = dto.ApplicationVersion;
            m_moblog.DES = dto.HandHeldInfo.TrySerializeAsJson(context);
            m_moblog.TLOG = dto.LogKind;
            m_moblog.TDLOG = dto.ActivityKind;
            m_moblog.KHHT = khht?.KHHT;
            m_moblog.FST = dto.Result;
            m_moblog.UPS = dto.OperatorDescription;
        }

        public static M_MOBLOG MapTammMobileDeviceSecurityKeysLogRawDataV1(TammMobileDeviceSecurityKeysLogRawDataV1 dto, ITrnContext context)
        {
            if (dto == null)
                return null;

            OPEKEY keyOpe = null;

            var wfmRequest = dto.WfmSearchInfo?.Request;

            if (wfmRequest != null && wfmRequest.OperatorId != null)
                keyOpe = TrnModelKey.FromId<OPEKEY>(wfmRequest.OperatorId, context.Encryptor);

            var khhtKey = M_MOBHHTKEY.FromId(dto.HandHeldId.IfNullOrEmpty(() => wfmRequest?.HandHeldId));

            var m_moblog = new M_MOBLOG
            {
                KS = dto.WfmSearchInfo?.Service,
                DTIN = dto.Timestamp,
                FST = dto.Result,
                IDN = khhtKey?.IDN,
                KHHT = khhtKey?.KHHT,
                KOP = keyOpe?.KOP,
                PLATFORM = wfmRequest != null && wfmRequest.Platform.HasValue ? wfmRequest.Platform.Value : TammMobilePlatform.Unknown,
                TDLOG = TammMobileActivityKind.DeviceSecurityKeysDownload,
                TLOG = TammMobileLogKind.DeviceSecurityKeys,
                UPS = dto.OperatorDescription.IfNullOrEmpty(() => MdmConstants.DefaultOperatorDescriptionForScheduler),
                DAT = dto.WfmSearchInfo.TrySerializeAsJson(context)
            };

            if (wfmRequest != null)
            {
                m_moblog.APPV = wfmRequest.ApplicationVersion;
                m_moblog.CODUTE = wfmRequest.SupplyPointCode;
                m_moblog.DES = wfmRequest.HandHeldInfo.TrySerializeAsJson(context);
                m_moblog.DEVICEID = wfmRequest.DeviceId;
                m_moblog.SRC = wfmRequest.Source;
                m_moblog.TID = wfmRequest.DeviceSerialNumber;

                m_moblog.TTYP = wfmRequest.DeviceKind != null && wfmRequest.DeviceKind != TammMobileDeviceKind.Unknown ? wfmRequest.DeviceKind : null;

                if (IsWorkOrderTarget(m_moblog.SRC))
                {
                    if (!wfmRequest.SourceCode.IsNullOrEmpty())
                        m_moblog.ACTC = wfmRequest.SourceCode.TryParseAsEnum<MdmInternalWorkOrderCode>(true);
                }
            }

            return m_moblog;
        }

        public static TammMobileLogV1 MapTammMobileLogV1(M_MOBLOG m_moblog, ITrnContext context)
        {
            var log = new TammMobileLogV1();

            FillTammMobileLogV1(log, m_moblog, context);

            return log;
        }

        private static void FillTammMobileLogV1(TammMobileLogV1 log, M_MOBLOG m_moblog, ITrnContext context)
        {
            var hht = new M_MOBHHTKEY
            {
                IDN = m_moblog.IDN,
                KHHT = m_moblog.KHHT,
            };

            log.Id = m_moblog.GetId(context.Encryptor);
            log.HandHeldDescription = m_moblog.DES;
            log.HandHeldId = hht.GetId();
            log.Timestamp = m_moblog.DTIN;
            log.ApplicationVersion = m_moblog.APPV;
            log.Platform = m_moblog.PLATFORM.Wrap(context);
            log.ActivityKind = m_moblog.TDLOG.Wrap(context);
            log.LogKind = m_moblog.TLOG.Wrap(context);
            log.OperatorDescription = m_moblog.UPS;
            log.Result = m_moblog.FST.Wrap(context);
        }

        public static TammMobileLogExtendedV1 MapTammMobileLogExtendedV1(M_MOBLOGEx m_moblogEx, ITrnContext context)
        {
            var log = new TammMobileLogExtendedV1();

            FillTammMobileLogV1(log, m_moblogEx, context);

            log.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(m_moblogEx.IDN, m_moblogEx.DNE1, context);
            log.Service = m_moblogEx.KS.Wrap(context);
            log.SupplyPointCode = m_moblogEx.CODUTE;
            log.TargetExternalId = m_moblogEx.TID;
            log.Source = m_moblogEx.SRC.Wrap(context);

            if (IsWorkOrderTarget(m_moblogEx.SRC))
            {
                if (m_moblogEx.ACTC.HasValue)
                {
                    log.SourceCode = m_moblogEx.ACTC.Wrap(context)?.Value?.ToString();
                    if (!log.SourceCode.IsNullOrEmpty())
                        log.SourceCodeDescription = MdmWorkOrderCodeExtensions.GetWorkOrderCodeResource(log.SourceCode, context.Resources, context.User.GetCultureInfo());
                }

                if (!m_moblogEx.DAT.IsNullOrEmpty())
                {
                    var wfmSearchInfo = m_moblogEx.DAT.TryDeserializeJson<DeviceSecurityKeysWfmSearchInfoV1>(context);

                    if (wfmSearchInfo != null && wfmSearchInfo.Request != null)
                        log.SourceActivityCode = wfmSearchInfo.Request.SourceActivityCode;

                    if (!log.SourceActivityCode.IsNullOrEmpty())
                        log.SourceActivityCodeDescription = MdmCommandCodeExtensions.GetCommandCodeResource(log.SourceActivityCode, context.Resources, context.User.GetCultureInfo());
                }
            }

            return log;
        }

        private static bool IsWorkOrderTarget(TammMobileHandHeldRequestSource? source)
        {
            return source.HasValue && (source.Value == TammMobileHandHeldRequestSource.WorkOrder || source.Value == TammMobileHandHeldRequestSource.WorkForceOrder);
        }
    }
}