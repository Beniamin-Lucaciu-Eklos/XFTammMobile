using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX
{
    public static partial class M_MSEEXDB
    {
        public static int MarkNewItemsForExpectedDailyDeviceCommunications(long marker, int maxItems, uint numberOfDaysToGenerate, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                var dtxlycomd = DateTime.Now.AddDays(numberOfDaysToGenerate).ToString("yyyyMMdd", CultureInfo.InvariantCulture);

                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_MSEEX set PTAG = @PTAG
                    from M_MSEEX
                    where PTAG is null and DTXLYCOMD < @DTXLYCOMD ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTXLYCOMD", dtxlycomd);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateExpectedDailyDeviceCommunications(MSEKEY keyM_MSEEX, DateTime referenceDate, bool doUnmark, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_MSEEX set { (doUnmark ? "PTAG = NULL," : "") } DTXLYCOMD = @DTXLYCOMD where IDN = @IDN and KSE = @KSE ");
                qb.AddParam("IDN", keyM_MSEEX.IDN);
                qb.AddParam("KSE", keyM_MSEEX.KSE);
                qb.AddParam("DTXLYCOMD", referenceDate.ToString("yyyyMMdd"));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}