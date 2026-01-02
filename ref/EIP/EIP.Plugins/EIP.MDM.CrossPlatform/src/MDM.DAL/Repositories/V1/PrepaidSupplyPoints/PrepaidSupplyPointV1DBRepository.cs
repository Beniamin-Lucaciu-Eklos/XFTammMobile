using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaidSupplyPoints
{
    public class PrepaidSupplyPointV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IPrepaidSupplyPointV1Repository
    {
        public PrepaidSupplyPointV1 Load(string id)
        {
            try
            {
                UTPARKEY keyUtpar = TrnModelKey.FromId<UTPARKEY>(id, UnitOfWork.Encryptor);
                UTPARPrepaidSupplyPoint utpar = UTPARDB.LoadPrepaidSupplyPoint(keyUtpar, UnitOfWork);

                PrepaidSupplyPointV1 item = null;

                if (utpar != null)
                    item = PrepaidSupplyPointV1MappingHelper.MapPrepaidSupplyPointV1(utpar, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<PrepaidSupplyPointV1> Search(PrepaidSupplyPointV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<PrepaidSupplyPointV1> items = new List<PrepaidSupplyPointV1>();

                List<UTPARPrepaidSupplyPoint> utpars = UTPARDB.SearchPrepaidSupplyPoint(filters?.Id, filters?.ExternalCompanyId, filters?.SupplyPointCode, filters?.SerialNumber, settings.MaxItems, UnitOfWork);
                foreach (UTPARPrepaidSupplyPoint utpar in utpars)
                    items.Add(PrepaidSupplyPointV1MappingHelper.MapPrepaidSupplyPointV1(utpar, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public PrepaidSupplyPointV1 Update(PrepaidSupplyPointV1 dto)
        {
            try
            {
                UTPARPrepaidSupplyPoint item = null;
                UTPAR updatedItem = null;

                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Encryptor);
                UTPARKEY key = new UTPARKEY() { IDN = keyUte.IDN, KUT = keyUte.KUT, PAR = UTPARConstants.PrepaymentMode, DTIN = DateTime.MinValue };
                UTPARPrepaidSupplyPoint utpar = UTPARDB.LoadPrepaidSupplyPoint(key, UnitOfWork);

                //Update
                if (utpar != null)
                {
                    item = PrepaidSupplyPointV1MappingHelper.MapPrepaidSupplyPointV1(dto, "ups", UnitOfWork.Context);
                    updatedItem = UTPARDB.Update(item, UnitOfWork);

                }
                else //Create
                {
                    item = PrepaidSupplyPointV1MappingHelper.MapPrepaidSupplyPointV1(dto, "ups", UnitOfWork.Context);
                    item.IDN = keyUte.IDN;
                    item.KUT = keyUte.KUT;
                    updatedItem = UTPARDB.Create(item, UnitOfWork);
                }

                if (updatedItem == null)
                    return null;

                PrepaidSupplyPointV1 dtoCreated = PrepaidSupplyPointV1MappingHelper.MapPrepaidSupplyPointV1(item, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}