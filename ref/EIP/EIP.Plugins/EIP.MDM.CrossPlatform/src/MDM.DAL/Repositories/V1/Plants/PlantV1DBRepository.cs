using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Plants
{
    public class PlantV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IPlantV1Repository
    {
        public PlantV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                PlantV1 item = null;

                IMPKEY keyImp = TrnModelKey.FromId<IMPKEY>(id, UnitOfWork.Encryptor);

                IMPEx impEx = IMPDB.Load(service, keyImp, UnitOfWork);

                if (impEx != null)
                    item = PlantV1MappingHelper.MapPlantV1(impEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<PlantV1> Search(PlantV1Constraints constraints, PlantV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<PlantV1> items = new List<PlantV1>();

                var keyImp = new TrnModelKeyArrayFilter<IMPKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<IMPEx> impExItems = IMPDB.Search(constraints.Service, keyImp, keySinfo, filters.CompanyDescription, filters.Description, filters.ExistenceDate, settings.MaxItems, UnitOfWork);

                foreach (IMPEx impEx in impExItems)
                    items.Add(PlantV1MappingHelper.MapPlantV1(impEx, UnitOfWork.Context));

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
