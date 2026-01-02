using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.Tamm.Abstractions.Devices;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static partial class M_IDEDDB
    {
        public static M_IDED Load(M_IDEDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IDED>();
                qb.AddFilterClause(key);

                M_IDED item = qb.Load<M_IDED>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_IDEDEx LoadForExtended(MdmServiceKind service, M_IDEDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForExtendedForSql(service));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedForOracle(service));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }
                qb.AddFilterClause(key, "M_IDED");

                M_IDEDEx item = qb.Load<M_IDEDEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_IDEDExEx LoadForExtendedExtended(MdmServiceKind service, M_IDEDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForExtendedExtendedForSql(service));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedExtendedForOracle(service));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }
                qb.AddFilterClause(key, "M_IDED");

                var item = qb.Load<M_IDEDExEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_IDEDEx> SearchForExtended(MdmServiceKind service, TrnModelKeyArrayFilter<M_IDEDKEY> keyMided, TrnStringArrayFilter code, TrnDateTimeFilter dta, TrnDateTimeFilter dtu, TrnEnumArrayFilter<MdmExternalDataSource> rsrc, TrnEnumArrayFilter<MdmDeviceDataCategory> cat, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnStringArrayFilter serialNumber, TrnStringArrayFilter brand, TrnStringArrayFilter model, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> status, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = sizeClass.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from (");
                }

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForExtendedForSql(service));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedForOracle(service));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(keyMided, "M_IDED");
                qb.AddFilterClause(code, "M_IDED.CODE");
                qb.AddFilterClause(dta, StringDateMode.yyyyMMddHHmmss, "M_IDED.DTA");
                qb.AddFilterClause(dtu, StringDateMode.yyyyMMddHHmmss, "M_IDED.DTU");
                qb.AddFilterClause(rsrc, "M_IDED.RSRC");
                qb.AddFilterClause(cat, "M_IDED.CAT");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(brand, "MSE.MAM");
                qb.AddFilterClause(model, "MSE.MOM");
                qb.AddFilterClause(status, "MSE.FMS");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);

                if (!useSubquery)
                {
                    qb.Append(@"
                        order by M_IDED.DTA desc");
                }

                if (useSubquery)
                {
                    qb.Append(@"
                        ) M_IDEDEX where 1=1");

                    qb.AddFilterClause(sizeClass, "M_IDEDEX.SIZE_CLASS");

                    qb.Append(@"
                        order by M_IDEDEX.DTA desc");
                }

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_IDEDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_IDEDExEx> SearchForExtendedExtended(MdmServiceKind service, TrnModelKeyArrayFilter<M_IDEDKEY> keyMided, TrnStringArrayFilter code, TrnDateTimeFilter dta, TrnEnumArrayFilter<MdmExternalDataSource> rsrc, TrnEnumArrayFilter<MdmDeviceDataCategory> cat, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnStringArrayFilter serialNumber, TrnStringArrayFilter brand, TrnStringArrayFilter model, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> status, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter codute, TrnModelKeyArrayFilter<UFIKEY> keyUfi, TrnModelKeyArrayFilter<UTUKEY> keyUtu, TrnStringArrayFilter customerCode, TrnStringFilter customerDescription, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = sizeClass.IsApplicable() || customerCode.IsApplicable() || customerDescription.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from (");
                }

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForExtendedExtendedForSql(service));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedExtendedForOracle(service));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(keyMided, "M_IDED");
                qb.AddFilterClause(code, "M_IDED.CODE");
                qb.AddFilterClause(dta, StringDateMode.yyyyMMddHHmmss, "M_IDED.DTA");
                qb.AddFilterClause(rsrc, "M_IDED.RSRC");
                qb.AddFilterClause(cat, "M_IDED.CAT");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(brand, "MSE.MAM");
                qb.AddFilterClause(model, "MSE.MOM");
                qb.AddFilterClause(status, "MSE.FMS");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(codute, "UTE.CODUTE");
                qb.AddFilterClause(keyUfi, "UFI");
                qb.AddFilterClause(keyUtu, "UTU");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);

                if (!useSubquery)
                {
                    qb.Append(@"
                        order by M_IDED.DTA desc, UTE.CODUTE, M_IDED.CODE");
                }

                if (useSubquery)
                {
                    qb.Append(") M_IDEDEX where 1=1");

                    qb.AddFilterClause(sizeClass, "M_IDEDEX.SIZE_CLASS");
                    qb.AddFilterClause(customerCode, "M_IDEDEX.CODUU");
                    qb.AddFilterClause(customerDescription, "M_IDEDEX.DESCR", DbType.String);

                    qb.Append(@"
                        order by M_IDEDEX.DTA desc, M_IDEDEX.CODUTE, M_IDEDEX.CODE");
                }

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_IDEDExEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_IDED Create(M_IDED item, ITrnUnitOfWork uow)

        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_IDED (IDN, KSE, DTA, CODE, DTU, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, UPD)
                        values (@IDN, @KSE, @DTA, @CODE, @DTU, @DTE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM, @DTNOW)");

                qb.AddParams(item);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return item;
                else
                    throw;
            }
        }

        public static M_IDED UpdateChangeState(M_IDED_ForChangesUpdate item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder();
                List<M_IDED> items = null;

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            items = UpdateChangeStateForSql(item, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            items = BuildUpdateChangeStateForOracle(item, qb);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                if (items == null || items.Count != 1)
                    return null;

                return items[0];
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }
    }
}