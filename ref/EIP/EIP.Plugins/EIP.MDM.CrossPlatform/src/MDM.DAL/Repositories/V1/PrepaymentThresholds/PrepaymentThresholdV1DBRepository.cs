using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaymentThresholds
{
    public class PrepaymentThresholdV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IPrepaymentThresholdV1Repository
    {
        public PrepaymentThresholdV1 Load(string id)
        {
            try
            {
                UTPARKEY keyUtpar = TrnModelKey.FromId<UTPARKEY>(id, UnitOfWork.Encryptor);
                UTPAR utpar = UTPARDB.Load(keyUtpar, UnitOfWork);

                PrepaymentThresholdV1 item = null;

                if (utpar != null)
                    item = PrepaymentThresholdV1MappingHelper.MapPrepaymentThresholdV1(utpar, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<PrepaymentThresholdV1> Search(PrepaymentThresholdV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<PrepaymentThresholdV1> items = new List<PrepaymentThresholdV1>();

                List<UTPAR> utpars = UTPARDB.Search(filters.Id, null, filters.SupplyPointCode, UTPARConstants.PrepaymentThresholds, settings.MaxItems, UnitOfWork);
                foreach (UTPAR utpar in utpars)
                    items.Add(PrepaymentThresholdV1MappingHelper.MapPrepaymentThresholdV1(utpar, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public PrepaymentThresholdV1 Update(PrepaymentThresholdV1 dto)
        {
            try
            {
                UTPAR item = null;
                UTPARKEY keyUtpar = TrnModelKey.FromId<UTPARKEY>(dto.Id, UnitOfWork.Encryptor);
                UTPAR utpar = UTPARDB.Load(keyUtpar, UnitOfWork);

                item = PrepaymentThresholdV1MappingHelper.MapPrepaymentThresholdV1(dto, "ups", UnitOfWork.Context);
                item.DTIN = utpar.DTIN;
                item.DTEN = utpar.DTEN;
                item = UTPARDB.Update(item, UnitOfWork);

                if (item == null)
                    return null;

                PrepaymentThresholdV1 dtoCreated = PrepaymentThresholdV1MappingHelper.MapPrepaymentThresholdV1(item, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public PrepaymentThresholdV1 Create(PrepaymentThresholdV1 dto)
        {
            try
            {
                UTPAR item = null;
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Encryptor);
                UTPARKEY key = new UTPARKEY() { IDN = keyUte.IDN, KUT = keyUte.KUT, PAR = UTPARConstants.PrepaymentThresholds, DTIN = DateTime.MinValue };
                UTPAR utpar = UTPARDB.Load(key, UnitOfWork);

                //Update
                if (utpar != null)
                {
                    item = PrepaymentThresholdV1MappingHelper.MapPrepaymentThresholdV1(dto, "ups", UnitOfWork.Context);
                    item.DTIN = utpar.DTIN;
                    item.DTEN = utpar.DTEN;
                    item = UTPARDB.Update(item, UnitOfWork);
                }
                else //Create
                {
                    item = PrepaymentThresholdV1MappingHelper.MapPrepaymentThresholdV1(dto, "ups", UnitOfWork.Context);
                    item.IDN = keyUte.IDN;
                    item.KUT = keyUte.KUT;
                    item = UTPARDB.Create(item, UnitOfWork);
                }

                if (item == null)
                    return null;

                PrepaymentThresholdV1 dtoCreated = PrepaymentThresholdV1MappingHelper.MapPrepaymentThresholdV1(item, UnitOfWork.Context);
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