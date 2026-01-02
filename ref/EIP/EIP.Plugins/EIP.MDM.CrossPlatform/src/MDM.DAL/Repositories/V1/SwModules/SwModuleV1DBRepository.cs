using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModules
{
    public class SwModuleV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwModuleV1Repository
    {
        public SwModuleV1 Load(string id)
        {
            try
            {
                XMDLKEY keyXmdl = TrnModelKey.FromId<XMDLKEY>(id, UnitOfWork.Encryptor);
                XMDL xmdl = XMDLDB.Load(keyXmdl, UnitOfWork);

                SwModuleV1 item = null;

                if (xmdl != null)
                    item = SwModuleV1MappingHelper.MapSwModuleV1(xmdl, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwModuleV1> Search(SwModuleV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwModuleV1> items = new List<SwModuleV1>();

                List<XMDL> xmdls = XMDLDB.Search(filters.InternalCode, filters.Code, filters.Description, filters.Application, language, settings.MaxItems, UnitOfWork);

                foreach (XMDL xmdl in xmdls)
                    items.Add(SwModuleV1MappingHelper.MapSwModuleV1(xmdl, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}