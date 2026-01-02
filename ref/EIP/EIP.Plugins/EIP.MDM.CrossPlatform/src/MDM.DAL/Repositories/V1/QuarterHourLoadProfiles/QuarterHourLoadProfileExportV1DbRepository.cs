using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles
{
    public class QuarterHourLoadProfileExportV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IQuarterHourLoadProfileExportV1Repository
    {
        public int MarkForSendToMcdm(long marker, int maxItems)
        {
            try
            {
                int result = M_ILPQTDB.MarkItems(Abstractions.V1.Readings.MdmReadingDestinationType.MCDM, DateTime.Now, marker, maxItems, UnitOfWork);
                //M_ILPQTDB.ExportToM_ILPDE(marker, UnitOfWork);
                return result;

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForSendToMdmm(long marker, int maxItems)
        {
            try
            {
                int result = M_ILPQTDB.MarkItems(Abstractions.V1.Readings.MdmReadingDestinationType.MDMM, DateTime.Now, marker, maxItems, UnitOfWork);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalQuarterHourLoadProfileV1> GetMarkedItems(long marker)
        {
            try
            {
                List<InternalQuarterHourLoadProfileV1> items = new List<InternalQuarterHourLoadProfileV1>();

                List<M_ILPQTEx> dbResult = M_ILPQTDB.GetMarkedItems(marker, UnitOfWork);

                foreach (M_ILPQTEx milpqtEx in dbResult)
                    items.Add(QuarterHourLoadProfileV1MappingHelper.MapInternalQuarterHourLoadProfileV1(milpqtEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalQuarterHourLoadProfileV1> GetMarkedItemsForMdmm(long marker)
        {
            try
            {
                List<InternalQuarterHourLoadProfileV1> items = new List<InternalQuarterHourLoadProfileV1>();

                List<M_ILPQTEx> dbResult = M_ILPQTDB.GetMarkedItemsForMdmm(marker, UnitOfWork);

                foreach (M_ILPQTEx milpqtEx in dbResult)
                    items.Add(QuarterHourLoadProfileV1MappingHelper.MapInternalQuarterHourLoadProfileV1(milpqtEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeExportedItemsToMdmm(long marker)
        {
            try
            {
                var items = M_ILPQTDB.GetMarkedItems(marker, UnitOfWork);
                if (items.Count > 0)
                {
                    M_ILPQTHDB.BulkInsert(items.Select(tt => QuarterHourLoadProfileV1MappingHelper.MapToHistoricalExportedQuarterHourLoadProfile(tt, UnitOfWork.Context)).ToList(), UnitOfWork);
                    M_ILPQTDB.DeleteItems(marker, UnitOfWork);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int SendToMcdm(long marker, List<KeyValuePair<string, MdmLoadProfileValidityRawData>> companyValidityConfiguration)
        {
            try
            {
                List<KeyValuePair<string, MdmLoadProfileValidityRawData>> idnValidityConfiguration = null;

                if (!companyValidityConfiguration.IsNullOrEmpty())
                {
                    idnValidityConfiguration = companyValidityConfiguration.Select(el =>
                    new KeyValuePair<string, MdmLoadProfileValidityRawData>(
                        TrnModelKey.FromId<SINFOKEY>(el.Key, UnitOfWork.Encryptor).IDN, el.Value)).ToList();
                }

                return M_ILPQTDB.ExportToM_ILPDE(marker, idnValidityConfiguration, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

    }
}