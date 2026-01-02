using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalitiesStreets
{
    public class ServedMunicipalityStreetV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IServedMunicipalityStreetV1Repository
    {
        public ServedMunicipalityStreetV1 Load(string companyId, string id)
        {
            try
            {
                ServedMunicipalityStreetV1 item = null;

                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                STEKEY keySte = TrnModelKey.FromId<STEKEY>(id, UnitOfWork.Encryptor);

                STEEx steEx = STEDB.Load(keySte, keySinfo, UnitOfWork);

                if (steEx != null)
                    item = ServedMunicipalityStreetV1MappingHelper.MapServedMunicipalityStreetV1(steEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<ServedMunicipalityStreetV1> Search(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<ServedMunicipalityStreetV1> items = new List<ServedMunicipalityStreetV1>();

                var keySte = new TrnModelKeyArrayFilter<STEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(constraints.CompanyId, UnitOfWork.Encryptor);
                var keyCse = new TrnModelKeyArrayFilter<CSEKEY>(filters.ServedMunicipalityId, UnitOfWork.Encryptor);

                List<STEEx> steExItems = STEDB.Search(keySte, keySinfo, filters.StreetDescription, filters.BlockDescription, keyCse, settings.MaxItems, UnitOfWork);

                foreach (STEEx steEx in steExItems)
                    items.Add(ServedMunicipalityStreetV1MappingHelper.MapServedMunicipalityStreetV1(steEx, UnitOfWork.Context));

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
