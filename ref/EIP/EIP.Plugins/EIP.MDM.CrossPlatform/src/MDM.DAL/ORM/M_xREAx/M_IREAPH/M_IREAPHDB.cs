using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static class M_IREAPHDB
    {

        public static M_IREAPH Insert(M_IREAPH item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    insert into M_IREAPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID)
                    values (@ID, @DTP, @FSTO, @FSTN, @IDN, @KSE, @DTCL, @TYPL, @TLE, @FVAL, @VTOT, @REQID)
                ");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static M_IREAPH Insert(M_IREAP item, MdmReadingStatus currentStatus, MdmReadingStatus newStatus, ITrnUnitOfWork uow)
        {
            var ireaph = new M_IREAPH();
            ireaph.DTP = DateTime.Now;
            ireaph.FSTN = newStatus;
            ireaph.FSTO = currentStatus;
            ireaph.IDN = item.IDN;
            ireaph.ID = item.ID;
            ireaph.KSE = item.KSE;
            ireaph.REQID = item.REQID;
            ireaph.TLE = item.TLE;
            ireaph.DTCL = item.DTCL;
            ireaph.TYPL = item.TYPL;
            ireaph.FVAL = item.FVAL;
            ireaph.VTOT = item.VTOT;
            return Insert(ireaph, uow);
        }

        public static int Cleanup(uint thresholdDays, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_IREAPH
                    from M_IREAPH 
                    where DTP < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-thresholdDays), StringDateMode.yyyyMMdd);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREAPH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static uint CountLastImportedReadings(MSEKEY mseKey, MdmReadingMeasureType measureType, MdmReadingValidity validity, int nReadingsToCheck, DateTime toDate, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    SELECT COUNT(1)
                    FROM (
	                    select top(@NREADS) FVAL
	                    from M_IREAPH with (index(M_IREAPH_KSE_IDN_DTCL_TYPL))
	                    where KSE = @KSE and IDN = @IDN and DTCL <= @TODATE and TYPL = @MEASTYP and FSTN = @IMPORTED
                        order by DTCL desc
                    ) TOPREADS
                    WHERE TOPREADS.FVAL = @VALIDITY
                ");
                qb.AddParam("NREADS", nReadingsToCheck);
                qb.AddParam("KSE", mseKey.KSE);
                qb.AddParam("IDN", mseKey.IDN);
                qb.AddParam("TODATE", toDate, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("MEASTYP", measureType);
                qb.AddParam("IMPORTED", MdmReadingStatus.Imported);
                qb.AddParam("VALIDITY", validity);

                var result = qb.ExecuteScalar<uint>();
                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_IREAPH> GetImportedReadingsFromDate(MSEKEY mseKey, MdmReadingMeasureType measureType, DateTime afterDate, bool includeStartDate, uint maxSearchDepth, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                var dateComparison = includeStartDate ? ">=" : ">";

                qb.Append($@"
                    select top(@MAXDEPTH) *
                    from M_IREAPH with (index(M_IREAPH_KSE_IDN_DTCL_TYPL))
                    where KSE = @KSE and IDN = @IDN and DTCL {dateComparison} @DTCL and TYPL = @TYPL and FSTN = @IMPORTED
                    order by DTCL asc
                ");
                qb.AddParam("MAXDEPTH", (int)maxSearchDepth);
                qb.AddParam("KSE", mseKey.KSE);
                qb.AddParam("IDN", mseKey.IDN);
                qb.AddParam("DTCL", afterDate, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("TYPL", measureType);
                qb.AddParam("IMPORTED", MdmReadingStatus.Imported);

                var result = qb.Search<M_IREAPH>();
                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_IREAPH> GetLastImportedReadings(MSEKEY mseKey, MdmReadingMeasureType measureType, uint maxSearchDepth, DateTime fromDate, DateTime toDate, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select top(@MAXDEPTH) *
	                from M_IREAPH with (index(M_IREAPH_KSE_IDN_DTCL_TYPL))
	                where KSE = @KSE and IDN = @IDN and DTCL between @FROMDATE and @TODATE and TYPL = @MEASTYP and FSTN = @IMPORTED
                    order by DTCL desc
                ");
                qb.AddParam("MAXDEPTH", (int)maxSearchDepth);
                qb.AddParam("KSE", mseKey.KSE);
                qb.AddParam("IDN", mseKey.IDN);
                qb.AddParam("FROMDATE", fromDate, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("TODATE", toDate, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("MEASTYP", measureType);
                qb.AddParam("IMPORTED", MdmReadingStatus.Imported);

                var result = qb.Search<M_IREAPH>();
                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}