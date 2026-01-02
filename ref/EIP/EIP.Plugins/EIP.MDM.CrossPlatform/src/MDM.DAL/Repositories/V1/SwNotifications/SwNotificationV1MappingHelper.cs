using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications
{
    public static class SwNotificationV1MappingHelper
    {
        public static SwNotificationV1 MapSwNotificationV1(string id, NotificationInfoV1 ni, bool read, TrnWebApiFileInfo fileInfo, ITrnContext context)
        {
            return new SwNotificationV1()
            {
                Id = id,
                PluginCode = ni.PluginCode,
                Timestamp = ni.Timestamp,
                Area = ni.Area,
                Detail = ni.Detail,
                Message = ni.Message,
                Read = read,
                ResourceId = ni.ResourceId,
                ResourceRelativeUrl = ni.ResourceUrl,
                LinkedFile = fileInfo,
            };
        }

        public static SwNotificationV1 MapSwNotificationV1(LGNNTEx lgnntEx, ITrnContext context)
        {
            string lgmohId = null;
            TrnWebApiFileInfo lgmohFile = null;

            if (lgnntEx.DTC.HasValue)
            {
                LGMOH lgmoh = new LGMOH() { IDH = lgnntEx.IDH, KLGN = lgnntEx.KLGN, DTC = lgnntEx.DTC.Value };
                lgmohId = lgmoh.GetId(context.Encryptor);
                lgmohFile = new TrnWebApiFileInfo() { Name = lgnntEx.NOM, Kind = lgnntEx.FMT, };
            }

            return new SwNotificationV1()
            {
                Id = lgnntEx.GetId(context.Encryptor),
                PluginCode = lgnntEx.PLG,
                Timestamp = lgnntEx.DTNT,
                Area = lgnntEx.TYPNT.Wrap(context),
                Detail = lgnntEx.DETNT.Wrap(context),
                Message = lgnntEx.MSGNT,
                Read = lgnntEx.FRDNT,
                ResourceId = lgmohId,
                LinkedFile = lgmohFile,
            };
        }

        public static LGNNT MapSwNotificationV1(SwNotificationV1 swNotification, ITrnContext context)
        {
            LGNNTKEY keyLgnnt = LGNNTKEY.FromId<LGNNTKEY>(swNotification.Id, context.Encryptor);
            LGMOHKEY keyLgmoh = TrnModelKey.FromId<LGMOHKEY>(swNotification.ResourceId, context.Encryptor);

            return new LGNNT()
            {
                IDH = keyLgnnt.IDH,
                KLGN = keyLgnnt.KLGN,
                DTNT = keyLgnnt.DTNT,
                TYPNT = keyLgnnt.TYPNT,
                PLG = swNotification.PluginCode,
                MSGNT = swNotification.Message,
                FRDNT = swNotification.Read.IfNull(() => false),
                DETNT = swNotification.Detail.IfNull(() => TrnNotificationDetail.OperationCompletedWithError),
                DTC = keyLgmoh.DTC
            };
        }
    }
}