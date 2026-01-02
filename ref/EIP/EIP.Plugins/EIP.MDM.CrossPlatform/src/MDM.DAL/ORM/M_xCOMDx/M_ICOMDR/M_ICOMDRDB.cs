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
    public static partial class M_ICOMDRDB
    {
        public static List<M_ICOMDREx> SearchforExtended(TrnModelKeyArrayFilter<M_ICOMDRKEY> keyMicomdr, TrnStringArrayFilter src, TrnDateTimeFilter dtc, TrnEnumArrayFilter<MdmDeviceCommunicationResult> fst, TrnEnumArrayFilter<MdmDeviceCommunicationFailReason> gra, TrnEnumArrayFilter<MdmDeviceCommunicationMode> mod, TrnEnumArrayFilter<HesStrategyStepKind> bmk, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnEnumArrayFilter<MdmServiceKind> deviceService, TrnStringArrayFilter serialNumber, TrnStringArrayFilter brand, TrnStringArrayFilter model, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> status, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter codute, TrnModelKeyArrayFilter<UFIKEY> keyUfi, TrnModelKeyArrayFilter<UTUKEY> keyUtu, TrnStringArrayFilter customerCode, TrnStringFilter customerDescription, int maxItems, ITrnUnitOfWork uow)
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

                qb.AddFilterClause(keyMicomdr, "M_ICOMDR");
                qb.AddFilterClause(src, "M_ICOMDR.SRC");
                qb.AddFilterClause(dtc, StringDateMode.yyyyMMddHHmmss, "M_ICOMDR.DTC");
                qb.AddFilterClause(fst, "M_ICOMDR.FST");
                qb.AddFilterClause(gra, "M_ICOMDR.GRA");
                qb.AddFilterClause(mod, "M_ICOMDR.MOD");
                qb.AddFilterClause(bmk, "M_ICOMDR.BMK");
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
                        order by M_ICOMDR.DTC desc");
                }
                else
                {
                    qb.Append(") M_ICOMDREX where 1=1");

                    qb.AddFilterClause(sizeClass, "M_ICOMDREX.SIZE_CLASS");
                    qb.AddFilterClause(customerCode, "M_ICOMDREX.CODUU");
                    qb.AddFilterClause(customerDescription, "M_ICOMDREX.DESCR", DbType.String);

                    qb.Append(@"
                        order by M_ICOMDREX.DTC desc");
                }

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_ICOMDREx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDREx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}