using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_INTR;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Interruptions
{
    public class InterruptionV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IInterruptionV1Repository
    {
        public List<InternalElectricInterruptionV1> CreateForDataSet(List<InternalElectricInterruptionV1> items)
        {
            List<InternalElectricInterruptionV1> result = null;

            try
            {
                List<M_INTR> lstDal = new List<M_INTR>();
                items.ForEach(ele =>
                    {
                        var dal = InterruptionV1MappingHelper.Map(ele, UnitOfWork.Context);
                        ele.Id = dal.GetId(UnitOfWork.Context.Encryptor);
                        lstDal.Add(dal);
                    });


                M_INTRDB.BulkInsert(lstDal, UnitOfWork);
                result = items;
            }
            catch (Exception ex)
            {
                items.ForEach(tt => tt.Id = "");

                if (UnitOfWork.Context.Data.IsUniqueConstraintViolatedException(ex))
                {
                    for (int i = 0; i < items.Count; i++)
                    {
                        var dto = items[i];
                        M_INTR orm = null;
                        try
                        {
                            orm = InterruptionV1MappingHelper.Map(dto, UnitOfWork.Context);

                            var inserted = M_INTRDB.Insert(orm, UnitOfWork);

                            string newId = inserted.GetId(UnitOfWork.Context.Encryptor);
                            dto.Id = newId;
                        }
                        catch (Exception ex2)
                        {
                            _ = ex2;

                            if (UnitOfWork.Context.Data.IsUniqueConstraintViolatedException(ex))
                            {
                                string existingId = orm?.GetId(UnitOfWork.Context.Encryptor);
                                dto.Id = existingId;
                            }
                            else
                            {
                                UnitOfWork.Logger.WriteError("Error on single insert in BulkInsert");
                                throw;
                            }
                        }
                    }
                    result = items;
                }
                else
                {
                    UnitOfWork.Logger.WriteError(ex);
                    throw;
                }
            }

            return result;
        }

        public List<WebElectricInterruptionV1> Search(ElectricInterruptionV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new ElectricInterruptionV1Filters();

                var keyCompanies = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_INTREx> dtos = M_INTRDB.Search(keyCompanies, filters.DeviceSerialNumber, filters.SupplyPointCode, filters.Kind, filters.StartDate, filters.DurationSecs, settings.MaxItems, UnitOfWork);

                var result = new List<WebElectricInterruptionV1>();
                dtos.ForEach(tt =>
                {
                    result.Add(InterruptionV1MappingHelper.Map(tt, UnitOfWork.Context));
                });
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
