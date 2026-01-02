using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications
{
    public static class ErpNotificationV1MappingHelper
    {
        public static InternalErpNotificationV1 MapErpNotification(M_NTFE mntfe, ITrnContext context)
        {
            var mseKey = new MSEKEY() { IDN = mntfe.IDN, KSE = mntfe.KSE };
            string deviceId = mseKey.IsValid() ? mseKey.GetId(context.Encryptor) : null;

            var mmuKey = new MMUKEY() { IDN = mntfe.IDN, KMU = mntfe.KMU };
            string supplyPointMeterId = mmuKey.IsValid() ? mmuKey.GetId(context.Encryptor) : null;

            string companyId = new SINFOKEY() { IDN = mntfe.IDN }.GetId(context.Encryptor);

            return new InternalErpNotificationV1()
            {
                Id = mntfe.GetId(context.Encryptor),
                Kind = mntfe.TYPN,
                SupplyPointMeterId = supplyPointMeterId,
                DeviceId = deviceId,
                CompanyId = companyId,
                SendDate = mntfe.DSENT,
                Raw = mntfe.DATS,
                CreationDate = mntfe.UCD,
                OutcomeReceived = mntfe.DATR,
                Status = mntfe.FST,
                ProcessingMarker = mntfe.PTAG
            };
        }

        public static M_NTFE MapErpNotification(InternalErpNotificationV1 erpNotification, ITrnContext context)
        {
            M_NTFEKEY keyMntfe = TrnModelKey.FromId<M_NTFEKEY>(erpNotification.Id, context.Encryptor);

            SINFOKEY keySinfo = null;
            MMUKEY keyMmu = null;
            MSEKEY keyMse = null;

            if (!erpNotification.CompanyId.IsNullOrEmpty())
                keySinfo = TrnModelKey.FromId<SINFOKEY>(erpNotification.CompanyId, context.Encryptor);

            if (!erpNotification.SupplyPointMeterId.IsNullOrEmpty())
                keyMmu = TrnModelKey.FromId<MMUKEY>(erpNotification.SupplyPointMeterId, context.Encryptor);

            if (!erpNotification.DeviceId.IsNullOrEmpty())
                keyMse = TrnModelKey.FromId<MSEKEY>(erpNotification.DeviceId, context.Encryptor);

            var mntfe = new M_NTFE()
            {
                FST = erpNotification.Status,
                KMU = keyMmu?.KMU,
                KSE = keyMse?.KSE,
                UCD = erpNotification.CreationDate,
                DATS = erpNotification.Raw,
                DATR = erpNotification.OutcomeReceived,
                DSENT = erpNotification.SendDate,
                PTAG = erpNotification.ProcessingMarker
            };

            if (keyMntfe != null && keyMntfe.IsValid())
            {
                mntfe.IDN = keyMntfe.IDN;
                mntfe.KNTFE = keyMntfe.KNTFE;
                mntfe.TYPN = keyMntfe.TYPN;
            }
            else
            {
                mntfe.IDN = keySinfo?.IDN;
                mntfe.TYPN = erpNotification.Kind;
            }

            return mntfe;
        }

        public static List<M_NTFE_PROCESSED_INFO> MapProcessedErpNotifications(List<InternalProcessedErpNotificationV1> dto, ITrnContext context)
        {
            var items = dto.Select(x => MapProcessedErpNotification(x, context)).ToList();
            return items;
        }

        public static M_NTFE_PROCESSED_INFO MapProcessedErpNotification(InternalProcessedErpNotificationV1 processedErpNotification, ITrnContext context)
        {
            M_NTFEKEY keyMntfe = TrnModelKey.FromId<M_NTFEKEY>(processedErpNotification.Id, context.Encryptor);

            return new M_NTFE_PROCESSED_INFO()
            {
                IDN = keyMntfe.IDN,
                TYPN = keyMntfe.TYPN,
                KNTFE = keyMntfe.KNTFE,
                DATS = processedErpNotification.Raw
            };
        }

        public static List<M_NTFE_SENT_INFO> MapSentErpNotifications(List<InternalSentErpNotificationV1> dto, ITrnContext context)
        {
            var items = dto.Select(x => MapSentErpNotification(x, context)).ToList();
            return items;
        }

        public static M_NTFE_SENT_INFO MapSentErpNotification(InternalSentErpNotificationV1 sentErpNotification, ITrnContext context)
        {
            M_NTFEKEY keyMntfe = TrnModelKey.FromId<M_NTFEKEY>(sentErpNotification.Id, context.Encryptor);

            return new M_NTFE_SENT_INFO()
            {
                IDN = keyMntfe.IDN,
                TYPN = keyMntfe.TYPN,
                KNTFE = keyMntfe.KNTFE,
                DSENT = sentErpNotification.SendDate,
                DATR = sentErpNotification.OutcomeReceived
            };
        }
    }
}