using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalities
{
    public class ServedMunicipalityV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IServedMunicipalityV1Repository
    {
        public ServedMunicipalityV1 Load(string companyId, string id)
        {
            try
            {
                ServedMunicipalityV1 item = null;

                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                CSEKEY keyCse = TrnModelKey.FromId<CSEKEY>(id, UnitOfWork.Encryptor);

                CSEEx cseEx = CSEDB.Load(keyCse, keySinfo, UnitOfWork);

                if (cseEx != null)
                    item = ServedMunicipalityV1MappingHelper.MapServedMunicipalityV1(cseEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<ServedMunicipalityV1> Search(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<ServedMunicipalityV1> items = new List<ServedMunicipalityV1>();

                var keyCse = new TrnModelKeyArrayFilter<CSEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(constraints.CompanyId, UnitOfWork.Encryptor);

                List<CSEEx> cseExItems = CSEDB.Search(keyCse, keySinfo, filters.CityDescription, filters.ProviceDescription, filters.StateDescription, settings.MaxItems, UnitOfWork);

                foreach (CSEEx cseEx in cseExItems)
                    items.Add(ServedMunicipalityV1MappingHelper.MapServedMunicipalityV1(cseEx, UnitOfWork.Context));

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
