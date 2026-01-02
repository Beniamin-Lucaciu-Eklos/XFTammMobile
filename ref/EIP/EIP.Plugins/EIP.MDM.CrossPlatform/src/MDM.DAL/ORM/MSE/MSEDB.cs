using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;
using System.Linq;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    public static partial class MSEDB
    {
        public static MSE Load(MSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<MSE>();
                qb.AddFilterClause(key);

                MSE item = qb.Load<MSE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static MSEEx LoadWarehouseDevice(MSEKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForWarehouseDeviceForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForWarehouseDeviceForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "MSE");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                MSEEx item = qb.Load<MSEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static MSEEx LoadRegisteredMeter(MSEKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchForRegisteredMeterForSql(false));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForRegisteredMeterForOracle(false));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "MSE");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                MSEEx item = qb.Load<MSEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static MSEEx LoadWarehouseMeter(MSEKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchforWarehouseMeterForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchforWarehouseMeterForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "MSE");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                MSEEx item = qb.Load<MSEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static MSEEx LoadforWarehouseConnectedEquipment(MdmServiceKind service, MSEKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchforWarehouseConnectedEquipmentForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchforWarehouseConnectedEquipmentForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "MSE");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                MSEEx item = qb.Load<MSEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static MSEEx LoadforRegisteredConnectedEquipment(MdmServiceKind service, MSEKEY key, ITrnUnitOfWork uow)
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
                            qb.Append(QueryLoadSearchforRegisteredConnectedEquipmentForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchforRegisteredConnectedEquipmentForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterClause(key, "MSE");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                MSEEx item = qb.Load<MSEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<MSE> Search(TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnStringArrayFilter serialNumber, TrnStringArrayFilter remoteReadingId, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@"
                    select * from MSE 
                    where 1=1 ");

                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(remoteReadingId, "MSE.IDTLT");

                qb.ApplyTopClause(maxItems);

                List<MSE> items = qb.Search<MSE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSE> SearchByExternalIdentifier(TrnStringFilter idn, MdmServiceKind service, TrnStringArrayFilter serialNumber, TrnStringArrayFilter remoteReadingId, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@"
                    select * from MSE 
                    where 1=1 ");

                qb.AddFilterClause(idn, "MSE.IDN");
                qb.AddFilterEqualClause(service, "MSE.KS");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(remoteReadingId, "MSE.IDTLT");

                qb.ApplyTopClause(maxItems);

                List<MSE> items = qb.Search<MSE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSEEx> SearchforWarehouseDevice(MdmServiceKind service, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter serialNumber, TrnStringFilter description, TrnStringArrayFilter remoteReadingId,
           TrnStringArrayFilter deviceHesProtocol, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = description.IsApplicable() || meterSizeClass.IsApplicable() || deviceHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder();
                if (useSubquery)
                {
                    qb.Append("select * from (");
                }
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForWarehouseDeviceForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForWarehouseDeviceForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterEqualClause(service, "MSE.KS");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(remoteReadingId, "MSE.IDTLT");


                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                if (useSubquery)
                {
                    qb.Append(") MSEEX where 1=1");

                    qb.AddFilterClause(description, "MSEEX.BRAND_MODEL");

                    qb.AddFilterClause(meterSizeClass, "MSEEX.SIZE_CLASS");
                    qb.AddFilterClause(deviceHesProtocol, "MSEEX.PROTOCOL");
                }

                qb.ApplyTopClause(maxItems);

                List<MSEEx> items = qb.Search<MSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSEEx> SearchforWarehouseMeter(MdmServiceKind service, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter serialNumber, TrnStringFilter description, TrnEnumArrayFilter<MdmMeterKind> kind, TrnEnumArrayFilter<MdmDeviceStatusKind> status, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnIntFilter digits, TrnEnumArrayFilter<MdmMeasurementConversionKind> measurementConversion, TrnStringArrayFilter communicationParametersHesProtocolCode, TrnStringFilter communicationParametersFirmwareVersion, TrnStringArrayFilter communicationParametersRemoteReadingId, TrnStringFilter simVoiceNumber, TrnStringFilter simBrand, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                //TODO: filters to implement: measurementConversion

                qb = uow.CreateQueryBuilder();

                bool useSubquery = description.IsApplicable() || kind.IsApplicable() || sizeClass.IsApplicable() || digits.IsApplicable() || simVoiceNumber.IsApplicable() || simBrand.IsApplicable() || communicationParametersHesProtocolCode.IsApplicable();

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchforWarehouseMeterForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchforWarehouseMeterForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterEqualClause(service, "MSE.KS");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(status, "MSE.FMS");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(communicationParametersFirmwareVersion, "M_IDEDC.VAL", DbType.String);
                qb.AddFilterClause(communicationParametersRemoteReadingId, "MSE.IDTLT");
                DateTime dtSearch = DateTime.Now; //default value
                qb.AddParam("DATE12", dtSearch, StringDateMode.yyyyMMddHHmm);
                qb.AddParam("DATE8", dtSearch, StringDateMode.yyyyMMdd);

                if (useSubquery)
                {
                    qb.Append(") MSEEX where 1=1");

                    qb.AddFilterClause(description, "MSEEX.BRAND_MODEL");
                    qb.AddFilterClause(kind, "MSEEX.METER_KIND");
                    qb.AddFilterClause(sizeClass, "MSEEX.SIZE_CLASS");
                    qb.AddFilterClause(digits, "MSEEX.NCM");
                    qb.AddFilterClause(communicationParametersHesProtocolCode, "MSEEX.PROTOCOL");
                    qb.AddFilterClause(simVoiceNumber, "MSEEX.SIM_TEL");
                    qb.AddFilterClause(simBrand, "MSEEX.SIM_OPE");
                }

                qb.ApplyTopClause(maxItems);

                List<MSEEx> items = qb.Search<MSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSEEx> SearchforRegisteredMeter(MdmServiceKind service, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter serialNumber, TrnStringFilter description, TrnEnumArrayFilter<MdmMeterKind> kind, TrnEnumArrayFilter<MdmDeviceStatusKind> status, TrnEnumArrayFilter<MdmSizeClassKind> sizeClass, TrnDateTimeFilter installationDate, TrnIntFilter digits, TrnEnumArrayFilter<MdmMeasurementConversionKind> measurementConversion, TrnStringArrayFilter communicationParametersHesProtocolCode, TrnStringFilter communicationParametersFirmwareVersion, TrnStringArrayFilter communicationParametersRemoteReadingId, TrnStringFilter simVoiceNumber, TrnStringFilter simBrand, TrnStringArrayFilter connectedEquipmentSerialNumber, TrnEnumArrayFilter<MdmConnectedEquipmentKind> connectedEquipmentKind, TrnBooleanFilter isInstalledMeter, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter supplyPointCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                //TODO: filters to implement: measurementConversion, connectedEquipmentSerialNumber (to check, connectedEquipmentKind

                qb = uow.CreateQueryBuilder();

                bool useSubquery = description.IsApplicable() || kind.IsApplicable() || sizeClass.IsApplicable() || digits.IsApplicable() || simVoiceNumber.IsApplicable() || simBrand.IsApplicable() || communicationParametersHesProtocolCode.IsApplicable() || connectedEquipmentSerialNumber.IsApplicable();

                if (useSubquery)
                {
                    qb.Append($@"select IDN, KSE, KS, TYP, FTYM, FMS, KTM, CODMSE, CLM, MOM, MAM, BRAND_MODEL, POI, POM, NCM, NDM, IDTLT, PRT, PROTOCOL, METER_KIND
                                , KUT, KMU, DMON, DMOF, DTL, VF, TTM, CODMTE, SIZE_CLASS, SIM_KSE, SIM_KMC, SIM_CODMSE, SIM_TEL, SIM_TELD, SIM_OPE
                                , CODUTE, MASTERCODE, DNE1  
                                from ( ");
                }

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchForRegisteredMeterForSql(connectedEquipmentSerialNumber.IsApplicable()));
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchForRegisteredMeterForOracle(connectedEquipmentSerialNumber.IsApplicable()));
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterEqualClause(service, "MSE.KS");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(status, "MSE.FMS");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(installationDate, StringDateMode.yyyyMMdd, "MMU.DMON");
                qb.AddFilterClause(communicationParametersFirmwareVersion, "M_IDEDC.VAL", DbType.String);
                qb.AddFilterClause(communicationParametersRemoteReadingId, "MSE.IDTLT");

                if (isInstalledMeter.IsApplicable() && !isInstalledMeter.Value.Value)
                    qb.AddLine("and MMU.IDN is null");

                if (isInstalledMeter.IsApplicable() && isInstalledMeter.Value.Value)
                    qb.AddLine("and MMU.IDN is not null");

                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(connectedEquipmentSerialNumber, "MMC.CODMMC");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                if (useSubquery)
                {
                    qb.Append(") MSEEX where 1=1");

                    qb.AddFilterClause(description, "MSEEX.BRAND_MODEL");
                    qb.AddFilterClause(kind, "MSEEX.METER_KIND");
                    qb.AddFilterClause(sizeClass, "MSEEX.SIZE_CLASS");
                    qb.AddFilterClause(digits, "MSEEX.NCM");
                    qb.AddFilterClause(communicationParametersHesProtocolCode, "MSEEX.PROTOCOL");
                    qb.AddFilterClause(simVoiceNumber, "MSEEX.SIM_TEL");
                    qb.AddFilterClause(simBrand, "MSEEX.SIM_OPE");

                    if (connectedEquipmentSerialNumber.IsApplicable())
                    {
                        qb.Append($@"
                                group by IDN, KSE, KS, TYP, FTYM, FMS, KTM, CODMSE, CLM, MOM, MAM, BRAND_MODEL, POI, POM, NCM, NDM, IDTLT, PRT, PROTOCOL, METER_KIND
                                        , KUT, KMU, DMON, DMOF, DTL, VF, TTM, CODMTE, SIZE_CLASS, SIM_KSE, SIM_KMC, SIM_CODMSE, SIM_TEL, SIM_TELD, SIM_OPE
                                        , CODUTE, MASTERCODE, DNE1 ");
                    }
                }

                qb.ApplyTopClause(maxItems);

                List<MSEEx> items = qb.Search<MSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSEEx> SearchforWarehouseConnectedEquipment(MdmServiceKind service, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter serialNumber, TrnStringFilter description, TrnEnumArrayFilter<MdmConnectedEquipmentKind> connectedEquipmentKind, TrnStringFilter phoneNumber, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = description.IsApplicable();

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchforWarehouseConnectedEquipmentForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchforWarehouseConnectedEquipmentForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterEqualClause(service, "MSE.KS");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(connectedEquipmentKind, "MSE.TYP");
                qb.AddFilterClause(phoneNumber, "MSE.TEL");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                if (useSubquery)
                {
                    qb.Append(") MSEEX where 1=1");

                    qb.AddFilterClause(description, "MSEEX.BRAND_MODEL");
                }

                qb.ApplyTopClause(maxItems);

                List<MSEEx> items = qb.Search<MSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSEEx> SearchforRegisteredConnectedEquipment(MdmServiceKind service, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter serialNumber, TrnStringFilter description, TrnEnumArrayFilter<MdmConnectedEquipmentKind> kind, TrnStringFilter phoneNumber, TrnBooleanFilter isInstalledConnectedEquipment, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter supplyPointCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = description.IsApplicable();

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            qb.Append(QueryLoadSearchforRegisteredConnectedEquipmentForSql());
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            qb.Append(QueryLoadSearchforRegisteredConnectedEquipmentForOracle());
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddFilterEqualClause(service, "MSE.KS");
                qb.AddFilterClause(keyMse, "MSE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(kind, "MSE.TYP");
                qb.AddFilterClause(phoneNumber, "MSE.TEL");

                if (isInstalledConnectedEquipment.IsApplicable() && !isInstalledConnectedEquipment.Value.Value)
                    qb.AddLine("and MMC.IDN is null");

                if (isInstalledConnectedEquipment.IsApplicable() && isInstalledConnectedEquipment.Value.Value)
                    qb.AddLine("and MMC.IDN is not null");

                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                if (useSubquery)
                {
                    qb.Append(") MSEEX where 1=1");

                    qb.AddFilterClause(description, "MSEEX.BRAND_MODEL");
                }

                qb.ApplyTopClause(maxItems);

                List<MSEEx> items = qb.Search<MSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSEEx> SearchForHes(TrnStringFilter idn, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {

                qb = uow.CreateQueryBuilder();
                qb.Append(@"select MSE.*, SINFO.DISCO, SINFO.OFG, SINFO.TMZ, XLUT.DL, M_PLG.URL, M_PLG.TYP as PLUGIN_TYP
                    from MSE
					inner join SINFO on SINFO.IDN = MSE.IDN
                    inner join XLUT on XLUT.KLU = MSE.PRT and XLUT.LUT = 'PRT' and XLUT.LKS = MSE.KS                    
                    left join M_PLGMSE on M_PLGMSE.IDN = MSE.IDN and M_PLGMSE.KSE = MSE.KSE
                    left join M_PLG on M_PLG.IDN = M_PLGMSE.IDN and M_PLG.KPL = M_PLGMSE.KPL
                    where MSE.PRT is not null and MSE.IDTLT is not null ");

                qb.AddFilterClause(idn, "MSE.IDN");

                List<MSEEx> items = qb.Search<MSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<MSEEx> DistinctDeviceSimBrand(TrnStringArrayFilter idnItems, TrnEnumArrayFilter<MdmServiceKind> services, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select * from (
	                select MSE.KS, coalesce(SIM_MSE.OPE, MMU.OPE, SIM_MMC.OPE) as SIM_OPE
	                from MSE
	                inner join SINFO on SINFO.IDN = MSE.IDN                    
	                left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and @DATE8 between MMU.DMON and MMU.DMOF
	                left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
	                left join MSE SIM_MSE on SIM_MSE.IDN = MSE.IDN and SIM_MSE.KSE = MSE.KSESIM
	                left join MMC SIM_MMC on SIM_MMC.IDN = UTE.IDN and SIM_MMC.KUT = UTE.KUT and SIM_MMC.TYC = 'N' and @DATE12 between SIM_MMC.DCON and SIM_MMC.DCOF 
	                where MSE.TYP is null");

                qb.AddFilterClause(idnItems, "SINFO.IDN");
                qb.AddFilterClause(services, "UTE.KS");

                DateTime dtDefaultSearchValue = DateTime.Now;
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DATE12", dtDefaultSearchValue, StringDateMode.yyyyMMddHHmm);

                qb.Append($@"
                    ) MSEEx
                    where SIM_OPE is not null
                    group by KS, SIM_OPE
                    order by KS, SIM_OPE");

                qb.ApplyTopClause(maxItems);

                List<MSEEx> items = qb.Search<MSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<MSEEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static MSE Create(MSE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                item.KSE = qb.NewId(x => x.Idn(item.IDN).Sequence("MSE").Size(6));

                qb.Append(
                    @"insert into MSE (IDN, KSE, KS, CODMSE, TYP, FMS, MOM, MAM, CLM, POI, POM, NCM, NDM, PRT, IDTLT, TEL, OPE, PIN, PUK, KTM, UPS, UPD)
                    values (@IDN, @KSE, @KS, @CODMSE, @TYP, @FMS, @MOM, @MAM, @CLM, @POI, @POM, @NCM, @NDM, @PRT, @IDTLT, @TEL, @OPE, @PIN, @PUK, @KTM, @UPS, @UPD)");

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

        public static MSE Update(MSE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update MSE set CODMSE = @CODMSE, CLM = @CLM, MAM = @MAM, MOM = @MOM, NCM = @NCM, POI = @POI, POM = @POM, PRT = @PRT, IDTLT = @IDTLT, KTM = @KTM, UPS = @UPS, UPD = @UPD where IDN = @IDN and KSE = @KSE ");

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
        public static int UpdateVoiceNumber(MSEKEY key, string voiceNumber, string ups, ITrnUnitOfWork uow)
        {

            ITrnQueryBuilder qb = null;
            if (ups != null && ups.Length > 16)
            {
                ups = ups.Substring(0, 16);
            }
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update MSE set TEL = @TEL, UPS = @UPS, UPD = @UPD where IDN = @IDN and KSE = @KSE ");
                qb.AddParams(key);
                qb.AddParam("TEL", voiceNumber);
                qb.AddParam("UPS", ups);
                qb.AddParam("UPD", DateTime.Now, StringDateMode.yyyyMMddHHmm);

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
        public static int Delete(MSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from MSE where 1=1").AddFilterClause(key);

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
        /// Build an "and" where condition on MSE to include only records with services enabled for the corresponding IDN
        /// </summary>
        /// <param name="managedMasterfilesOfAllCompanies"></param>
        /// <param name="uow"></param>
        /// <returns></returns>
        public static string BuildEnabledMasterfileServiceFilter(Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            string enabledServiceFilter = string.Empty;
            if (!managedMasterfilesOfAllCompanies.IsNullOrEmpty())
            {
                var nAppended = 0;
                var nCompanies = managedMasterfilesOfAllCompanies.Count();
                foreach (var companyId in managedMasterfilesOfAllCompanies.Keys)
                {
                    var enabledServices = managedMasterfilesOfAllCompanies[companyId].Select(x => x.GetDbValue());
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
                                enabledServiceFilter += $"MSE.KS = '{enabledServices.ElementAt(0)}'";
                            }
                            else
                            {
                                enabledServiceFilter += $"(MSE.IDN = '{idn}' and MSE.KS = '{enabledServices.ElementAt(0)}')";
                            }
                        }
                        else
                        {
                            if (nCompanies == 1)
                            {
                                // add the IDN filter at higher level
                                enabledServiceFilter += $"MSE.KS in ('{enabledServices.SafeJoin("','")}')";
                            }
                            else
                            {
                                enabledServiceFilter += $"(MSE.IDN = '{idn}' and MSE.KS in ('{enabledServices.SafeJoin("','")}'))";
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
                    enabledServiceFilter = $" (MSE.IDN = '{idn}' and ({enabledServiceFilter})) ";
                }
                else
                {
                    enabledServiceFilter = $" ({enabledServiceFilter}) ";
                }
            }

            return enabledServiceFilter;
        }
    }
}