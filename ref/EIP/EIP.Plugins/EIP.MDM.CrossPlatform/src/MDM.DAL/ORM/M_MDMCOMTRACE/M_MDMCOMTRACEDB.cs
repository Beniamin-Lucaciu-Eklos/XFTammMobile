using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE
{
    public static partial class M_MDMCOMTRACEDB
    {
        public static M_MDMCOMTRACE Load(M_MDMCOMTRACEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_MDMCOMTRACE>();
                qb.AddFilterClause(key);

                M_MDMCOMTRACE item = qb.Load<M_MDMCOMTRACE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_MDMCOMTRACE> Search(TrnModelKeyArrayFilter<M_MDMCOMTRACEKEY> keyMdmComTrace, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnDateTimeFilter communicationTimestamp, TrnEnumArrayFilter<MdmCommunicationsTraceExternalSystem> externalSystem, TrnEnumArrayFilter<MdmCommunicationsTraceTechnology> technology, TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationTypeForQueueTechnology> communicationTypeForQueue, TrnStringFilter communicationRawValue, TrnEnumArrayFilter<MdmCommunicationsTraceDirection> direction, TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationStatus> communicationStatus, TrnStringFilter communicationStatusDetails, TrnEnumArrayFilter<MdmCommunicationsTraceContentType> contentType, TrnStringFilter url, TrnStringFilter address, TrnStringFilter additionalContent, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * 
                    from M_MDMCOMTRACE 
                    where 1=1");

                qb.AddFilterClause(keyMdmComTrace, "M_MDMCOMTRACE");
                qb.AddFilterClause(keySinfo, "M_MDMCOMTRACE");
                qb.AddFilterClause(communicationTimestamp, StringDateMode.yyyyMMddHHmmss, "DTC");
                qb.AddFilterClause(externalSystem, "EXTS");
                qb.AddFilterClause(technology, "TECH");
                qb.AddFilterClause(communicationRawValue, "CVAL");
                qb.AddFilterClause(direction, "DIR");
                qb.AddFilterClause(communicationStatus, "FST");
                qb.AddFilterClause(communicationStatusDetails, "FSTD");
                qb.AddFilterClause(contentType, "CTYP");
                qb.AddFilterClause(communicationTypeForQueue, "QTYP");
                qb.AddFilterClause(url, "URL");
                qb.AddFilterClause(address, "ADDR");
                qb.AddFilterClause(additionalContent, "DAT");

                List<M_MDMCOMTRACE> item = qb.Search<M_MDMCOMTRACE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_MDMCOMTRACEEx LoadForExtended(M_MDMCOMTRACEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch(true));

                qb.AddParam("ID", key.ID);

                M_MDMCOMTRACEEx item = qb.Load<M_MDMCOMTRACEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_MDMCOMTRACEEx> SearchForExtended(TrnModelKeyArrayFilter<M_MDMCOMTRACEKEY> keyMdmComTrace, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnDateTimeFilter communicationTimestamp, TrnEnumArrayFilter<MdmCommunicationsTraceExternalSystem> externalSystem, TrnEnumArrayFilter<MdmCommunicationsTraceTechnology> technology, TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationTypeForQueueTechnology> communicationTypeForQueueTechnology, TrnStringFilter communicationRawValue, bool substringCvalValue, TrnEnumArrayFilter<MdmCommunicationsTraceDirection> direction, TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationStatus> communicationStatus, TrnStringFilter communicationStatusDetails, TrnEnumArrayFilter<MdmCommunicationsTraceContentType> contentType, TrnStringFilter url, TrnStringFilter address, TrnStringFilter additionalContent, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch(false, substringCvalValue));

                qb.AddFilterClause(keyMdmComTrace, "TRAC");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(communicationTimestamp, StringDateMode.yyyyMMddHHmmss, "TRAC.DTC");
                qb.AddFilterClause(externalSystem, "TRAC.EXTS");
                qb.AddFilterClause(technology, "TRAC.TECH");
                qb.AddFilterClause(communicationRawValue, "TRAC.CVAL");
                qb.AddFilterClause(direction, "TRAC.DIR");
                qb.AddFilterClause(communicationStatus, "TRAC.FST");
                qb.AddFilterClause(communicationStatusDetails, "TRAC.FSTD");
                qb.AddFilterClause(contentType, "TRAC.CTYP");
                qb.AddFilterClause(communicationTypeForQueueTechnology, "TRAC.QTYP");
                qb.AddFilterClause(url, "TRAC.URL");
                qb.AddFilterClause(address, "TRAC.ADDR");
                qb.AddFilterClause(additionalContent, "TRAC.DAT");

                qb.ApplyTopClause(maxItems);

                List<M_MDMCOMTRACEEx> item = qb.Search<M_MDMCOMTRACEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearch(bool queryLoad, bool substringCvalValue = false)
        {
            StringBuilder query = new StringBuilder();

            var selectCval = substringCvalValue ? "substring(TRAC.CVAL,1,30) as CVAL" : "TRAC.CVAL";

            query.Append($@"
                select TRAC.ID, TRAC.IDN, TRAC.DTC, TRAC.EXTS, TRAC.TECH, {selectCval}, TRAC.DIR, TRAC.FST,  TRAC.FSTD, TRAC.CTYP, TRAC.QTYP, TRAC.URL, TRAC.ADDR, TRAC.DAT, TRAC.UCD, SINFO.DNE1
                from M_MDMCOMTRACE TRAC 
                left join SINFO on SINFO.IDN = TRAC.IDN ");

            if (queryLoad)
            {
                query.AppendLine($@"
                    where ID = @ID");
            }
            else
            {
                query.AppendLine($@"
                    where 1=1");
            }

            return query.ToString();
        }

        public static M_MDMCOMTRACE Create(M_MDMCOMTRACE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_MDMCOMTRACE (IDN, DTC, EXTS, TECH, CVAL, DIR, FST, FSTD, CTYP, QTYP, URL, ADDR, DAT, UCD) 
                    values (@IDN, @DTC, @EXTS, @TECH, @CVAL, @DIR, @FST, @FSTD, @CTYP, @QTYP, @URL, @ADDR, @DAT, @UCD)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static int BulkCreate(List<M_MDMCOMTRACE> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                int affectedItems;

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            affectedItems = BulkCreateForSql(items, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            affectedItems = BulkCreateForOracle(items, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int CleanUp(uint thresholdDays, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_MDMCOMTRACE
                    from M_MDMCOMTRACE 
                    where UCD < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.Date.AddDays(-thresholdDays), StringDateMode.yyyyMMddHHmmss);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MDMCOMTRACE>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}