using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGCTLP;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwControlSettings
{
    public class SwControlSettingV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwControlSettingV1Repository
    {
        public SwControlSettingV1 Load(string id)
        {
            try
            {
                LGCTLPKEY keyLgctlp = TrnModelKey.FromId<LGCTLPKEY>(id, UnitOfWork.Encryptor);
                LGCTLP lgctlp = LGCTLPDB.Load(keyLgctlp, UnitOfWork);

                SwControlSettingV1 item = null;

                if (lgctlp != null)
                    item = SwControlSettingV1MappingHelper.MapSwControlSettingV1(lgctlp, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwControlSettingV1> Search(SwControlSettingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwControlSettingV1> items = new List<SwControlSettingV1>();

                List<LGCTLP> lgctlps = LGCTLPDB.Search(UserCapabilities.Idh, UserCapabilities.Klgn, filters.ControlId, settings.MaxItems, UnitOfWork);

                foreach (LGCTLP lgctlp in lgctlps)
                    items.Add(SwControlSettingV1MappingHelper.MapSwControlSettingV1(lgctlp, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwControlSettingV1 Create(SwControlSettingV1 dto)
        {
            try
            {
                LGCTLP lgctlp = SwControlSettingV1MappingHelper.MapSwControlSettingV1(dto, UnitOfWork.Context);

                lgctlp.IDH = UserCapabilities.Idh;
                lgctlp.KLGN = UserCapabilities.Klgn;

                lgctlp = LGCTLPDB.Create(lgctlp, UnitOfWork);

                SwControlSettingV1 dtoCreated = SwControlSettingV1MappingHelper.MapSwControlSettingV1(lgctlp, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwControlSettingV1 Update(SwControlSettingV1 dto)
        {
            try
            {
                LGCTLPKEY keyLgctlp = TrnModelKey.FromId<LGCTLPKEY>(dto.Id, UnitOfWork.Encryptor);

                LGCTLP lgctlp = SwControlSettingV1MappingHelper.MapSwControlSettingV1(dto, UnitOfWork.Context);

                lgctlp = LGCTLPDB.Update(keyLgctlp, lgctlp, UnitOfWork);

                SwControlSettingV1 dtoUpdated = SwControlSettingV1MappingHelper.MapSwControlSettingV1(lgctlp, UnitOfWork.Context);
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
                LGCTLPKEY keyLgctlp = TrnModelKey.FromId<LGCTLPKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = LGCTLPDB.Delete(keyLgctlp, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteBy(string idctl, string idel, string typp)
        {
            try
            {
                LGCTLPKEY keyLgctlp = new LGCTLPKEY()
                {
                    IDH = UserCapabilities.Idh,
                    KLGN = UserCapabilities.Klgn,
                    IDCTL = idctl,
                    IDEL = idel,
                    TYPP = typp
                };

                return Delete(keyLgctlp.GetId(UnitOfWork.Encryptor));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}