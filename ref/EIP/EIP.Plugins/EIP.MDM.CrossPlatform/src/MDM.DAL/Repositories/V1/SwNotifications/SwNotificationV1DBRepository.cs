using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.WebApi.Query.V1;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications
{
    public partial class SwNotificationV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwNotificationV1Repository
    {
        public SwNotificationV1 Load(string id)
        {
            try
            {
                LGNNTKEY keyLgnnt = TrnModelKey.FromId<LGNNTKEY>(id, UnitOfWork.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdhKlgn(keyLgnnt);

                SwNotificationV1 item = null;

                LGNNTEx lgnntEx = LGNNTDB.Load(keyLgnnt, UnitOfWork);
                if (lgnntEx != null)
                    item = SwNotificationV1MappingHelper.MapSwNotificationV1(lgnntEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwNotificationV1> Search(SwNotificationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            return Search(UserCapabilities.Idh, UserCapabilities.Klgn, filters, settings);
        }

        public List<SwNotificationV1> Search(string userId, SwNotificationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            LGNKEY keyLgn = LGNNTKEY.FromId<LGNKEY>(userId, UnitOfWork.Context.Encryptor);
            return Search(keyLgn.IDH, keyLgn.KLGN, filters, settings);
        }

        private List<SwNotificationV1> Search(string idh, string klgn, SwNotificationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwNotificationV1> items = new List<SwNotificationV1>();

                List<LGNNTEx> lgnntExList = LGNNTDB.Search(idh, klgn, filters.Plugins, filters.Timestamp, filters.Message, filters.Area, filters.Detail, filters.Read, settings.MaxItems, UnitOfWork);

                foreach (LGNNTEx lgnntEx in lgnntExList)
                    items.Add(SwNotificationV1MappingHelper.MapSwNotificationV1(lgnntEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwNotificationV1 Create(NotificationInfoV1 notification)
        {
            return Create(notification, UserCapabilities.Idh, UserCapabilities.Klgn);
        }

        public SwNotificationV1 Create(NotificationInfoV1 notification, string userId)
        {
            LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Context.Encryptor);

            if (!keyLgn.IsValid())
                throw new TrnDataInvalidKeyException(UnitOfWork.Resources, MdmProperty.UserId);

            return Create(notification, keyLgn.IDH, keyLgn.KLGN);
        }

        private SwNotificationV1 Create(NotificationInfoV1 notification, string idh, string klgn)
        {
            try
            {
                LGNNTKEY keyLgnnt = new LGNNTKEY() { IDH = idh, KLGN = klgn, DTNT = notification.Timestamp, TYPNT = notification.Area.Value.Value };
                string notificationId = keyLgnnt.GetId(UnitOfWork.Encryptor);

                var ni = SwNotificationV1MappingHelper.MapSwNotificationV1(notificationId, notification, false, null, UnitOfWork.Context);

                LGNNT lgnnt = SwNotificationV1MappingHelper.MapSwNotificationV1(ni, UnitOfWork.Context);

                lgnnt = LGNNTDB.Create(lgnnt, UnitOfWork);

                SwNotificationV1 dtoCreated = null;

                if (!ni.ResourceId.IsNullOrEmpty())
                    dtoCreated = Load(ni.Id);
                else
                    dtoCreated = ni;

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwNotificationV1 Update(SwNotificationV1 dto)
        {
            try
            {
                LGNNT lgnnt = SwNotificationV1MappingHelper.MapSwNotificationV1(dto, UnitOfWork.Context);

                lgnnt = LGNNTDB.Update(lgnnt, lgnnt, UnitOfWork);

                if (lgnnt == null)
                    return null;

                SwNotificationV1 dtoUpdated = Load(dto.Id);
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string userId, TrnNotificationArea area, TrnNotificationDetail detail)
        {
            try
            {
                LGNKEY keyLgnnt = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Context.Encryptor);

                int deleted = LGNNTDB.Delete(keyLgnnt, area, detail, UnitOfWork);

                return deleted;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}