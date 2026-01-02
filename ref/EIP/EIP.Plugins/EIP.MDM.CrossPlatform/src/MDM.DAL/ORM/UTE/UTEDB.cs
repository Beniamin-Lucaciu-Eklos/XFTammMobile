using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using TUFramework.TerranovaORM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTE
{
    public static partial class UTEDB
    {
        public static UTE Load(UTEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<UTE>();
                qb.AddFilterClause(key);

                UTE item = qb.Load<UTE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static UTE Load(string codute, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (codute.IsNullOrEmpty())
                    throw new TrnDataInvalidKeyException(uow.Resources, MdmProperty.SupplyPointCode);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * from UTE where CODUTE = @CODUTE");

                qb.AddParam("CODUTE", codute);

                UTE item = qb.Load<UTE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static UTE Load(MdmServiceKind service, string codute, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            string coduteTag = "CODUTE";
            string ksTag = "KS";

            try
            {
                if (codute.IsNullOrEmpty())
                    throw new TrnDataInvalidKeyException(uow.Resources, coduteTag);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * from UTE where 1=1");

                qb.AddFilterEqualClause(service, "KS");
                qb.AddFilterEqualClause(codute, "CODUTE");

                UTE item = qb.Load<UTE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, coduteTag, ksTag);
                throw;
            }
        }

        public static UTEEx LoadforSupplyPointMainInfoByCode(string code, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (code.IsNullOrEmpty())
                    throw new TrnDataInvalidKeyException(uow.Resources, code);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"select UTE.IDN, UTE.KUT, UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE      
                    from UTE
                    inner join SINFO on SINFO.IDN = UTE.IDN
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    where UTE.CODUTE = '{code}' ");

                UTEEx item = qb.Load<UTEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, code);
                throw;
            }
        }

        public static UTEEx Load(UTEKEY key, MdmServiceKind service, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForSql(true));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(true));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }                

                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KUT", key.KUT);
                qb.AddFilterEqualClause(service, "UTE.KS");
                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE6", dtDefaultSearchValue, StringDateMode.yyyyMM);
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                UTEEx item = qb.Load<UTEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<UTEEx> Search(TrnEnumFilter<MdmServiceKind> service, TrnModelKeyArrayFilter<UTEKEY> key, TrnStringArrayFilter code, TrnStringArrayFilter masterCode, TrnBooleanFilter isMaster, TrnDateTimeFilter existenceDate, TrnEnumArrayFilter<MdmSupplyPointStatusKind> supplyStatus, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnModelKeyArrayFilter<UTCKEY> keyUtc, TrnDateTimeFilter contractActivationDate, TrnEnumArrayFilter<MdmBillingSystemKind> contractBillingSystem, TrnEnumArrayFilter<MdmSupplyContractStatusKind> contractStatus, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> contractConditionPhysicalQuantityRange, TrnStringFilter customerDescription, TrnStringArrayFilter customerCode, TrnStringFilter customerTaxOrVatCode, TrnModelKeyArrayFilter<IMPKEY> keyImp, TrnStringFilter plantDescription, TrnStringFilter positionAddress, TrnStringFilter positionState, TrnStringFilter positionProvince, TrnStringFilter positionCity, TrnStringFilter positionPostalCode, TrnStringFilter positionStreet, TrnStringFilter positionBlock, TrnStringFilter positionStreetNumber, TrnStringFilter positionSuite, TrnStringFilter positionRoom, TrnEnumArrayFilter<MdmMeasurementConversionKind> meterMeasurementConversion, TrnStringFilter location, TrnEnumArrayFilter<MdmAccessibilityKind> accessibility, TrnStringArrayFilter meterSerialNumber, TrnStringArrayFilter meterDescription, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnDateTimeFilter meterInstallationDate, TrnDateTimeFilter meterRemovalDate, TrnDateTimeFilter meterEnrollmentDate, TrnStringFilter meterFirmwareVersion, TrnStringFilter note, TrnDateTimeFilter referenceDate, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                //TODO: filters to implement: meterMeasurementConversion, meterEnrollmentDate

                qb = uow.CreateQueryBuilder();

                bool useSubquery = masterCode.IsApplicable() || isMaster.IsApplicable() || supplyStatus.IsApplicable() || contractConditionPhysicalQuantityRange.IsApplicable() ||
                    contractStatus.IsApplicable() || contractBillingSystem.IsApplicable() || customerCode.IsApplicable() || customerDescription.IsApplicable() ||
                    customerTaxOrVatCode.IsApplicable() || positionAddress.IsApplicable() || positionStreetNumber.IsApplicable() || positionRoom.IsApplicable() ||
                    meterDescription.IsApplicable() || meterSizeClass.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from (");
                }

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForSql(false));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForOracle(false));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "UTE");
                qb.AddFilterClause(service, "UTE.KS");
                qb.AddFilterClause(code, "UTE.CODUTE");
                qb.AddFilterClause(note, "UTE.NTE");
                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and (UTE.DTOF >= @EXISTDATE8 or UTE.DTOF is null) and UTE.DTON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and UTE.DTON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and UTE.DTOF >= @EXISTFROMDATE8 and UTE.DTON <= @EXISTTODATE8");
                        qb.AddParam("EXISTFROMDATE8", existenceDate.FromValue.Value, StringDateMode.yyyyMMdd);
                        qb.AddParam("EXISTTODATE8", existenceDate.ToValue.Value, StringDateMode.yyyyMMdd);
                    }
                }

                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(keyUtc, "UTC");
                qb.AddFilterClause(contractActivationDate, StringDateMode.yyyyMMdd, "UTC.DCON");
                qb.AddFilterClause(keyImp, "IMP");
                qb.AddFilterClause(plantDescription, "IMP.DIA", DbType.String);
                qb.AddFilterClause(positionState, "CSE.DREG", DbType.String);
                qb.AddFilterClause(positionProvince, "CSE.DPRO", DbType.String);
                qb.AddFilterClause(positionCity, "STE.LOC", DbType.String);
                qb.AddFilterClause(positionPostalCode, "CSE.ZIP", DbType.String);
                qb.AddFilterClause(positionStreet, "STE.DST", DbType.String);
                qb.AddFilterClause(positionBlock, "UTE.NCA");
                qb.AddFilterClause(positionSuite, "UTE.NIN");
                qb.AddFilterClause(location, "UTE.UBM");
                qb.AddFilterClause(accessibility, "UTE.FAC");
                qb.AddFilterClause(meterSerialNumber, "MSE.CODMSE");
                qb.AddFilterClause(meterInstallationDate, StringDateMode.yyyyMMdd, "MMU.DMON");
                qb.AddFilterClause(meterRemovalDate, StringDateMode.yyyyMMdd, "MMU.DMOF");
                qb.AddFilterClause(meterFirmwareVersion, "VF", DbType.String);

                // NOTE: TBD
                //qb.AddFilterClause(meterEnrollmentDate, StringDateMode.yyyyMMdd, "MMU.DTL");

                DateTime dtDefaultSearchValue = DateTime.Now;

                if (referenceDate.IsApplicable())
                    dtDefaultSearchValue = referenceDate.Value.Value;

                qb.AddParam("DATE6", dtDefaultSearchValue, StringDateMode.yyyyMM);
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                if (useSubquery)
                {
                    qb.Append(") UTEEX where 1=1");

                    qb.AddFilterClause(masterCode, "UTEEX.MASTERCODE");
                    if (isMaster.IsApplicable())
                    {
                        qb.AddLine($"and UTEEX.MASTERCODE {(isMaster.Value.Value ? "=" : "!=")} UTEEX.CODUTE");
                    }
                    qb.AddFilterClause(supplyStatus, "UTEEX.FSO");
                    qb.AddFilterClause(contractConditionPhysicalQuantityRange, "UTEEX.TENS_PRES");
                    qb.AddFilterClause(contractStatus, "UTEEX.CONTRACT_STATUS");
                    qb.AddFilterClause(contractBillingSystem, "UTEEX.VAS");
                    qb.AddFilterClause(customerCode, "UTEEX.CODUU");
                    qb.AddFilterClause(customerDescription, "UTEEX.DESCR", DbType.String);
                    qb.AddFilterClause(customerTaxOrVatCode, "UTEEX.UCF"); 
                    qb.AddFilterClause(positionAddress, "UTEEX.ADDR", DbType.String);
                    qb.AddFilterClause(positionStreetNumber, "UTEEX.STREET_NUMBER");
                    qb.AddFilterClause(positionRoom, "UTEEX.ROOM");
                    qb.AddFilterClause(meterDescription, "UTEEX.BRAND_MODEL");
                    qb.AddFilterClause(meterSizeClass, "UTEEX.SIZE_CLASS");
                }

                qb.ApplyTopClause(maxItems);

                List<UTEEx> items = qb.Search<UTEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTEEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static UTE Create(UTE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KUT = qb.NewId(x => x.Idn(item.IDN).Sequence("UTE").Size(6));

                qb.Append(
                    @"insert into UTE (IDN, KUT, KS, CODUTE, KPP, DTON, DTOF, IND, NCN, NCA, NSC, NPI, NIN, POSX, POSY, POSZ, TGPS, XMB, UBM, FAC, NTE, KCOM, KST, UPS, UPD)
                    values (@IDN, @KUT, @KS, @CODUTE, @KPP, @DTON, @DTOF, @IND, @NCN, @NCA, @NSC, @NPI, @NIN, @POSX, @POSY, @POSZ, @TGPS, @XMB, @UBM, @FAC, @NTE, @KCOM, @KST, @UPS, @UPD)");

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

        public static UTE Update(UTE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update UTE set KS = @KS, DTON = @DTON, DTOF = @DTOF, NTE = @NTE, UBM = @UBM, FAC = @FAC, NIN = @NIN, NCN = @NCN, NCA = @NCA, NSC = @NSC, NPI = @NPI, IND = @IND, POSX = @POSX, POSY = @POSY, POSZ = @POSZ, TGPS = @TGPS, KCOM = @KCOM, KST = @KST, UPS = @UPS, UPD = @UPD where IDN = @IDN and KUT = @KUT ");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static UTE UpdateXMB(UTE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update UTE set XMB = @XMB, UPS = @UPS, UPD = @UPD where IDN = @IDN and KUT = @KUT ");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static int Delete(UTEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from UTE where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

            /// <summary>
            /// Build an "and" where condition on UTE to include only records with services enabled for the corresponding IDN
            /// </summary>
            /// <param name="managedMasterfilesOfAllCompanies"></param>
            /// <param name="inclusionServiceFilter">If not null, only the specified service kinds are included in the filter</param>
            /// <param name="exclusionServiceFilter">If not null, the specified service kinds are excluded from the filter</param>
            /// <param name="uow"></param>
            /// <returns></returns>
            public static string BuildEnabledMasterfileServiceFilter(Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, List<MdmServiceKind> inclusionServiceFilter, List<MdmServiceKind> exclusionServiceFilter, ITrnUnitOfWork uow,
                bool startWithAND = true)
        {
            string enabledServiceFilter = string.Empty;
            if (!managedMasterfilesOfAllCompanies.IsNullOrEmpty())
            {
                var nAppended = 0;
                var nCompanies = managedMasterfilesOfAllCompanies.Count();
                foreach (var companyId in managedMasterfilesOfAllCompanies.Keys)
                {
                    var filteredEntries = managedMasterfilesOfAllCompanies[companyId];
                    if (inclusionServiceFilter != null)
                    {
                        filteredEntries = filteredEntries.Where(x => inclusionServiceFilter.Contains(x)).ToList();
                    }
                    if (exclusionServiceFilter != null)
                    {
                        filteredEntries = filteredEntries.Where(x => !exclusionServiceFilter.Contains(x)).ToList();
                    }

                    var enabledServices = filteredEntries.Select(x => x.GetDbValue());

                    if (!enabledServices.IsNullOrEmpty())
                    {
                        var idn = SINFOKEY.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN;
                        if (nAppended > 0)
                        {
                            enabledServiceFilter += " or ";
                        }

                        if (enabledServices.Count() == 1)
                        {
                            if (nCompanies == 1)
                            {
                                // add the IDN filter at higher level
                                enabledServiceFilter += $"UTE.KS = '{enabledServices.ElementAt(0)}'";
                            }
                            else
                            {
                                enabledServiceFilter += $"(UTE.IDN = '{idn}' and UTE.KS = '{enabledServices.ElementAt(0)}')";
                            }
                        }
                        else
                        {
                            if (nCompanies == 1)
                            {
                                // add the IDN filter at higher level
                                enabledServiceFilter += $"UTE.KS in ('{enabledServices.SafeJoin("','")}')";
                            }
                            else
                            {
                                enabledServiceFilter += $"(UTE.IDN = '{idn}' and UTE.KS in ('{enabledServices.SafeJoin("','")}'))";
                            }
                        }

                        nAppended++;
                    }
                }
            }
            if (!enabledServiceFilter.IsNullOrEmpty())
            {
                if (managedMasterfilesOfAllCompanies.Keys.Count() == 1)
                {
                    var companyId = managedMasterfilesOfAllCompanies.Keys.ElementAt(0);
                    var idn = SINFOKEY.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN;
                    enabledServiceFilter = $" { (startWithAND ? "and" : "")} UTE.IDN = '{idn}' and ({enabledServiceFilter})";
                }
                else
                {
                    enabledServiceFilter = $" {(startWithAND ? "and" : "")} ({enabledServiceFilter})";
                }
            }

            return enabledServiceFilter;
        }
    }
}
