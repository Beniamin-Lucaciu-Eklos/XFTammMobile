using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointPlants
{
    public class SupplyPointPlantV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointPlantV1Repository
    {
        public SupplyPointPlantV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointPlantV1 item = null;

                //Note: PIM table does not represent the historicized association between UTE and IMP
                //PIMKEY keyPim = TrnModelKey.FromId<PIMKEY>(id, UnitOfWork.Encryptor);

                //PIMEx pimEx = PIMDB.Load(service, keyPim, UnitOfWork);
                //if (pimEx != null)
                //    item = SupplyPointPlantV1MappingHelper.MapSupplyPointPlantV1(pimEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointPlantV1> Search(SupplyPointPlantV1Constraints constraints, SupplyPointPlantV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointPlantV1> items = new List<SupplyPointPlantV1>();

                //Note: PIM table does not represent the historicized association between UTE and IMP
                //var keyPim = new TrnModelKeyArrayFilter<PIMKEY>(filters.Id, UnitOfWork.Encryptor);
                //var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                //var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                //List<PIMEx> pimExItems = PIMDB.Search(service, keyPim, keySinfo, filters.CompanyDescription, filters.Description, filters.ExistenceDate, null, keyUte, filters.SupplyPointCode, settings.MaxItems, UnitOfWork);

                //foreach (PIMEx pimEx in pimExItems)
                //    items.Add(SupplyPointPlantV1MappingHelper.MapSupplyPointPlantV1(pimEx, UnitOfWork.Context));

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
