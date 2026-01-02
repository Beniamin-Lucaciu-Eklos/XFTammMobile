using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNPREF;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwPreferences
{
    public class SwPreferenceV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwPreferenceV1Repository
    {
        public SwPreferenceV1 Load(string id)
        {
            try
            {
                SwPreferenceV1 item = null;

                LGNPREFKEY key = TrnModelKey.FromId<LGNPREFKEY>(id, UnitOfWork.Encryptor);
                key.IDH = UserCapabilities.Idh;
                key.KLGN = UserCapabilities.Klgn;

                LGNPREF lgnpref = LGNPREFDB.Load(key, UnitOfWork);

                if (lgnpref != null)
                    item = SwPreferenceV1MappingHelper.MapSwPreferenceV1(lgnpref, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwPreferenceV1> Search(SwPreferenceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwPreferenceV1> items = new List<SwPreferenceV1>();

                var key = new TrnModelKeyArrayFilter<LGNPREFKEY>(filters.Id, UnitOfWork.Encryptor);
                List<LGNPREF> lgnprefs = LGNPREFDB.Search(UserCapabilities.Idh, UserCapabilities.Klgn, key, filters.Key, null, null, 0, UnitOfWork);

                foreach (LGNPREF lgnpref in lgnprefs)
                    items.Add(SwPreferenceV1MappingHelper.MapSwPreferenceV1(lgnpref, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwPreferenceV1 Create(SwPreferenceV1 dto)
        {
            try
            {
                LGNPREF lgnpref = SwPreferenceV1MappingHelper.MapSwPreferenceV1(dto, UnitOfWork.Context);
                lgnpref.IDH = UserCapabilities.Idh;
                lgnpref.KLGN = UserCapabilities.Klgn;

                lgnpref = LGNPREFDB.Create(lgnpref, UnitOfWork);

                SwPreferenceV1 dtoCreated = SwPreferenceV1MappingHelper.MapSwPreferenceV1(lgnpref, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwPreferenceV1 Update(SwPreferenceV1 dto)
        {
            try
            {
                LGNPREF lgnpref = SwPreferenceV1MappingHelper.MapSwPreferenceV1(dto, UnitOfWork.Context);
                LGNPREFKEY key = TrnModelKey.FromId<LGNPREFKEY>(dto.Id, UnitOfWork.Encryptor);

                lgnpref = LGNPREFDB.Update(key, lgnpref, UnitOfWork);

                if (lgnpref == null)
                    return null;

                SwPreferenceV1 dtoUpdated = SwPreferenceV1MappingHelper.MapSwPreferenceV1(lgnpref, UnitOfWork.Context);
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                LGNPREFKEY key = TrnModelKey.FromId<LGNPREFKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = LGNPREFDB.Delete(key, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteByKey(string keyTpref)
        {
            try
            {
                LGNPREFKEY key = new LGNPREFKEY()
                {
                    IDH = UserCapabilities.Idh,
                    KLGN = UserCapabilities.Klgn,
                    TPREF = keyTpref
                };

                int affectedRows = LGNPREFDB.Delete(key, UnitOfWork);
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