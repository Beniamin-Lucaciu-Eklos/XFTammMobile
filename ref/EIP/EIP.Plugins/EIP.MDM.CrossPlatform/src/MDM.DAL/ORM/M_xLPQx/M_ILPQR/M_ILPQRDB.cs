using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public static partial class M_ILPQRDB
    {
        public static List<UTELoadProfileRejected> SearchforUTELoadProfileRejected(MdmServiceKind service, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnBooleanFilter isInstalledMeter, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmExternalDataSource> source, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var innerJoinMmuMse = isInstalledMeter.IsApplicable() && isInstalledMeter.Value == true;
                var filterOnXlutTable = meterHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                var useSubquery = meterSizeClass.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from (");
                }

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildSearchforUTELoadProfileRejectedForSql(measureType, qb, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildSearchforUTELoadProfileRejectedForOracle(measureType, qb, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddParam("KS", service.GetDbValue());
                qb.AddParam("DTGFROM", from.GetDbValue(StringDateMode.yyyyMMdd));
                qb.AddParam("DTGTO", to.GetDbValue(StringDateMode.yyyyMMdd));
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(codute, "UTE.CODUTE");
                qb.AddFilterClause(dut, "UTE.DUT");
                qb.AddFilterClause(codmse, "MSE.CODMSE");
                qb.AddFilterClause(meterBrand, "MSE.MAM");
                qb.AddFilterClause(meterModel, "MSE.MOM");
                qb.AddFilterClause(meterHesProtocol, "XLUT.DL");
                qb.AddFilterClause(noGasPhysicalQuantityRange, "UTE.XMB");
                qb.AddFilterClause(deviceStatus, "MSE.FMS");
                qb.AddFilterClause(source, "M_ILPQR.RSRC");

                if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Low)
                {
                    qb.Append(" and UTE.XMB is null ");
                }
                else if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Medium)
                {
                    qb.Append(" and UTE.XMB = 'X' ");
                }

                if (useSubquery)
                {
                    qb.Append($@" 
                    ) A
                    where 1=1  ");
                    qb.AddFilterClause(meterSizeClass, "SIZE_CLASS");
                }

                qb.ApplyTopClause(maxItems);

                List<UTELoadProfileRejected> items = qb.Search<UTELoadProfileRejected>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQDailyGrouped>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int Cleanup(uint tresholdDays, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_ILPQR
                    from M_ILPQR
                    where DTIM < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-tresholdDays), StringDateMode.yyyyMMdd);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQR>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}