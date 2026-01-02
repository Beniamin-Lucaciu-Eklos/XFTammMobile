using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static class M_IDEDPHDB
    {
        public static int CleanupProcessedData(int maxItems, MdmDeviceDataStorageKind storageKind, uint processedDataCleanupDays, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                // NOTE: last Imported record in M_IDEDPH is used as a check when selecting new data to import to avoid already imported data. Then the last Imported record must not be deleted.

                // 1. select the old history records with Imported new status
                // 2. remove those records if they do not refer to the current value (last DTA import in M_IDEDC)
                qb.Append($@" 
                    select T2.ID, T2.KID, T2.IDN, T2.KSE, T2.CODE, T2.DTA
                    into #T_OLD_IMP
                    from M_IDEDPH T2 with (index(M_IDEDPH_DTA))
                    where T2.DTA < @DELETE_BEFORE 
		                    and T2.TSTORE = @STRATEGY
		                    and T2.FSTN = @FSTIMP;

                    delete {queryMaxItems} M_IDEDPH
                    from M_IDEDPH as T0
                    inner join #T_OLD_IMP as T1 on T0.ID = T1.ID and T0.KID = T1.KID
                    inner join M_IDEDC as T4 on T1.IDN = T4.IDN and T1.KSE = T4.KSE and T1.CODE = T4.CODE and T4.DTA > T1.DTA;
                ");
                qb.AddParam("STRATEGY", storageKind.GetDbValue());
                qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-processedDataCleanupDays), StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTIMP", MdmInternalDeviceDataStatus.Imported.GetDbValue());

                int affectedRowsCount = qb.Execute();

                if (affectedRowsCount < maxItems)
                {
                    // Remove old records with new status different from Imported
                    qb.Append($@"
                        delete {queryMaxItems} M_IDEDPH
                        from M_IDEDPH with (index(M_IDEDPH_DTA))
                        where DTA < @DELETE_BEFORE 
	                          and TSTORE = @STRATEGY
	                          and FSTN <> @FSTIMP;
                    ");
                    qb.AddParam("STRATEGY", storageKind.GetDbValue());
                    qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-processedDataCleanupDays), StringDateMode.yyyyMMddHHmmss);
                    qb.AddParam("FSTIMP", MdmInternalDeviceDataStatus.Imported.GetDbValue());

                    affectedRowsCount += qb.Execute();
                }

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDPH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
