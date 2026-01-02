using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGXMNUP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMenuItems
{
    public class SwMenuItemV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwMenuItemV1Repository
    {
        public SwMenuItemV1 LoadUserFavorite(string userId, string id)
        {
            try
            {
                SwMenuItemV1 item = null;

                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

                XMNUKEY keyXmnu = TrnModelKey.FromId<XMNUKEY>(id, UnitOfWork.Encryptor);

                List<XMNUEx> xmnuExtItems = XMNUDB.SearchForUser(keyLgn, new TrnStringFilter(keyXmnu.KMN), true, null, new TrnEnumArrayFilter<TrnApplicationKind>(keyXmnu.APPN), null, null, null, null, null, null, new TrnEnumArrayFilter<MdmSwFeatureActivationStatus>(MdmSwFeatureActivationStatus.Activated), 1, UnitOfWork);

                if (xmnuExtItems.Count == 1)
                    item = SwMenuItemV1MappingHelper.MapSwItemV1(xmnuExtItems[0], UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwMenuItemV1> SearchUserFavorites(string userId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwMenuItemV1> items = new List<SwMenuItemV1>();

                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

                List<XMNUEx> xmnuExtItems = XMNUDB.SearchForUser(keyLgn, null, true, filters.Description, filters.Application, filters.SmartMeteringApplicableServices, filters.SmartGridApplicableServices, filters.SmartThingsApplicableServices, filters.SmartLightingApplicableServices, filters.SmartNetworkApplicableServices, null, new TrnEnumArrayFilter<MdmSwFeatureActivationStatus>(MdmSwFeatureActivationStatus.Activated), settings.MaxItems, UnitOfWork);

                foreach (XMNUEx xmnuExt in xmnuExtItems)
                    items.Add(SwMenuItemV1MappingHelper.MapSwItemV1(xmnuExt, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwMenuItemV1> Search(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new SwMenuItemV1Filters();

                List<SwMenuItemV1> items = new List<SwMenuItemV1>();

                var xmnuItems = XMNUDB.Search(filters.Description, filters.Application, filters.SmartMeteringApplicableServices, filters.SmartGridApplicableServices, filters.SmartThingsApplicableServices, filters.SmartLightingApplicableServices, filters.SmartNetworkApplicableServices, settings.MaxItems, UnitOfWork);

                foreach (XMNU xmnuExt in xmnuItems)
                    items.Add(SwMenuItemV1MappingHelper.MapSwItemV1(xmnuExt, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwMenuItemV1 CreateUserFavorite(string userId, SwMenuItemV1 dto)
        {
            try
            {
                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

                XMNUKEY keyXmnu = TrnModelKey.FromId<XMNUKEY>(dto.Id, UnitOfWork.Encryptor);

                LGXMNUP lgxmnup = new LGXMNUP()
                {
                    IDH = keyLgn.IDH,
                    KLGN = keyLgn.KLGN,
                    APPN = keyXmnu.APPN,
                    KMN = keyXmnu.KMN
                };

                lgxmnup = LGXMNUPDB.Create(lgxmnup, UnitOfWork);

                SwMenuItemV1 dtoCreated = LoadUserFavorite(userId, keyXmnu.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteUserFavorite(string userId, string id)
        {
            try
            {
                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

                XMNUKEY keyXmnu = TrnModelKey.FromId<XMNUKEY>(id, UnitOfWork.Encryptor);

                LGXMNUPKEY keyLgxmnu = new LGXMNUPKEY()
                {
                    IDH = keyLgn.IDH,
                    KLGN = keyLgn.KLGN,
                    APPN = keyXmnu.APPN,
                    KMN = keyXmnu.KMN
                };

                int affectedRows = LGXMNUPDB.Delete(keyLgxmnu, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}