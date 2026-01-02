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
    public static partial class M_IDEDCDB
    {
        public static M_IDEDC Load(M_IDEDCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IDEDC>();
                qb.AddFilterClause(key);

                M_IDEDC item = qb.Load<M_IDEDC>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_IDEDCEx LoadforExtended(MdmServiceKind service, M_IDEDCKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForSql(service));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(service));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "M_IDEDC");

                M_IDEDCEx item = qb.Load<M_IDEDCEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_IDEDCEx> SearchforExtended(MdmServiceKind service, TrnModelKeyArrayFilter<M_IDEDCKEY> keyMidecd, TrnStringArrayFilter code, TrnDateTimeFilter dta, TrnEnumArrayFilter<MdmExternalDataSource> rsrc, TrnEnumArrayFilter<MdmDeviceDataCategory> cat, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnStringArrayFilter serialNumber, TrnStringArrayFilter brand, TrnStringArrayFilter model, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> status, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter codute, TrnModelKeyArrayFilter<UFIKEY> keyUfi, TrnModelKeyArrayFilter<UTUKEY> keyUtu, TrnStringArrayFilter customerCode, TrnStringFilter customerDescription, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, int maxItems, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForSql(service));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(service));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(keyMidecd, "M_IDEDC");
                qb.AddFilterClause(code, "M_IDEDC.CODE");
                qb.AddFilterClause(dta, StringDateMode.yyyyMMddHHmmss, "M_IDEDC.DTA");
                qb.AddFilterClause(rsrc, "M_IDEDC.RSRC");
                qb.AddFilterClause(cat, "M_IDEDC.CAT");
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
                        order by M_IDEDC.DTA desc, UTE.CODUTE, M_IDEDC.CODE");
                }

                if (useSubquery)
                {
                    qb.Append(") M_IDEDCEX where 1=1");

                    qb.AddFilterClause(sizeClass, "M_IDEDCEX.SIZE_CLASS");
                    qb.AddFilterClause(customerCode, "M_IDEDCEX.CODUU");
                    qb.AddFilterClause(customerDescription, "M_IDEDCEX.DESCR", DbType.String);

                    qb.Append(@"
                        order by M_IDEDCEX.DTA desc, M_IDEDCEX.CODUTE, M_IDEDCEX.CODE");
                }

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_IDEDCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_IDEDC Create(M_IDEDC item, ITrnUnitOfWork uow)

        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_IDEDC (IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, UPD)
                        values (@IDN, @KSE, @CODE, @DTA, @DTE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM, @DTNOW)");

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
    }
}