using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static partial class M_ICOMDDB
    {
        public static M_ICOMD Load(M_ICOMDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ICOMD>();
                qb.AddFilterClause(key);

                M_ICOMD item = qb.Load<M_ICOMD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_ICOMDEx LoadforExtended(M_ICOMDKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForExtendedForSql());
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedForOracle());
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }               

                qb.AddFilterClause(key, "M_ICOMD");

                M_ICOMDEx item = qb.Load<M_ICOMDEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_ICOMDExEx LoadforExtendedExtended(M_ICOMDKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForExtendedExtendedForSql());
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedExtendedForOracle());
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "M_ICOMD");

                M_ICOMDExEx item = qb.Load<M_ICOMDExEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_ICOMDEx> SearchforExtended(TrnModelKeyArrayFilter<M_ICOMDKEY> keyMicomd, TrnStringArrayFilter src, TrnDateTimeFilter dtc, TrnEnumArrayFilter<MdmDeviceCommunicationResult> fst, TrnEnumArrayFilter<MdmDeviceCommunicationFailReason> gra, TrnEnumArrayFilter<MdmDeviceCommunicationMode> mod, TrnEnumArrayFilter<HesStrategyStepKind> bmk, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnEnumArrayFilter<MdmServiceKind> deviceService, TrnStringArrayFilter serialNumber, TrnStringArrayFilter brand, TrnStringArrayFilter model, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> status, int maxItems, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForExtendedForSql());
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedForOracle());
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(keyMicomd, "M_ICOMD");
                qb.AddFilterClause(src, "M_ICOMD.SRC");
                qb.AddFilterClause(dtc, StringDateMode.yyyyMMddHHmmss, "M_ICOMD.DTC");
                qb.AddFilterClause(fst, "M_ICOMD.FST");
                qb.AddFilterClause(gra, "M_ICOMD.GRA");
                qb.AddFilterClause(mod, "M_ICOMD.MOD");
                qb.AddFilterClause(bmk, "M_ICOMD.BMK");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(deviceService, "MSE.KS");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(brand, "MSE.MAM");
                qb.AddFilterClause(model, "MSE.MOM");
                qb.AddFilterClause(status, "MSE.FMS");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);

                if (!useSubquery)
                {
                    qb.Append(@"
                    order by M_ICOMD.DTC desc");
                }
                else
                {
                    qb.Append(") M_ICOMDEX where 1=1");

                    qb.AddFilterClause(sizeClass, "M_ICOMDEX.SIZE_CLASS");

                    qb.Append(@"
                        order by M_ICOMDEX.DTC desc");
                }

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_ICOMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ICOMDExEx> SearchforExtendedExtended(TrnModelKeyArrayFilter<M_ICOMDKEY> keyMicomd, TrnStringArrayFilter src, TrnDateTimeFilter dtc, TrnEnumArrayFilter<MdmDeviceCommunicationResult> fst, TrnEnumArrayFilter<MdmDeviceCommunicationFailReason> gra, TrnEnumArrayFilter<MdmDeviceCommunicationMode> mod, TrnEnumArrayFilter<HesStrategyStepKind> bmk, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnEnumArrayFilter<MdmServiceKind> deviceService, TrnStringArrayFilter serialNumber, TrnStringArrayFilter brand, TrnStringArrayFilter model, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> status, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter codute, TrnModelKeyArrayFilter<UFIKEY> keyUfi, TrnModelKeyArrayFilter<UTUKEY> keyUtu, TrnStringArrayFilter customerCode, TrnStringFilter customerDescription, int maxItems, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForExtendedExtendedForSql());
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForExtendedExtendedForOracle());
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(keyMicomd, "M_ICOMD");
                qb.AddFilterClause(src, "M_ICOMD.SRC");
                qb.AddFilterClause(dtc, StringDateMode.yyyyMMddHHmmss, "M_ICOMD.DTC");
                qb.AddFilterClause(fst, "M_ICOMD.FST");
                qb.AddFilterClause(gra, "M_ICOMD.GRA");
                qb.AddFilterClause(mod, "M_ICOMD.MOD");
                qb.AddFilterClause(bmk, "M_ICOMD.BMK");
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

                if (deviceService.IsApplicable())
                {
                    if (deviceService.Mode == TrnFilterMode.Equal || deviceService.Mode == TrnFilterMode.NotEqual)
                    {
                        string sqlInOperator = deviceService.Mode == TrnFilterMode.Equal ? "in" : "not in";
                        var nonNullValues = deviceService.Value.Where(x => !x.IsNullOrWhiteSpace()).Select(x => x.GetDbValue().GetParamValue());

                        qb.Append($" and ( MSE.KS {sqlInOperator} ({nonNullValues.SafeJoin(",")}) or MSE.KSE is null ) ");
                    }
                    else
                    {
                        qb.AddFilterClause(deviceService, "MSE.KS");
                    }
                }

                if (!useSubquery)
                {
                    qb.Append(@"
                        order by M_ICOMD.DTC desc");
                }
                else
                {
                    qb.Append(") M_ICOMDEX where 1=1");

                    qb.AddFilterClause(sizeClass, "M_ICOMDEX.SIZE_CLASS");
                    qb.AddFilterClause(customerCode, "M_ICOMDEX.CODUU");
                    qb.AddFilterClause(customerDescription, "M_ICOMDEX.DESCR", DbType.String);

                    qb.Append(@"
                        order by M_ICOMDEX.DTC desc");
                }

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_ICOMDExEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }        

        public static M_ICOMD Create(M_ICOMD item, ITrnUnitOfWork uow)

        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_ICOMD (DTC, SRC, IDN, KSE, DTE, FST, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, DTIM)
                        values (@DTC, @SRC, @IDN, @KSE, @DTE, @FST, @GRA, @MOD, @PRX, @PTX, @BRX, @BTX, @DUR, @BMK, @DTIM)");

                qb.AddParams(item);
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