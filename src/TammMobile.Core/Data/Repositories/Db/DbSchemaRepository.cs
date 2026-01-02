using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Data
{
    public interface IDbSchemaRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<string> UpgradeDatabaseAsync(string currentVersion, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IDbSchemaRepository), Lifetime = ServiceLifetime.Transient)]
    public class DbSchemaRepository : TMRepository<ITMUnitOfWork>, IDbSchemaRepository
    {
        private readonly Dictionary<int, Func<CancellationToken, Task>> _versions;

        public DbSchemaRepository()
        {
            _versions = new Dictionary<int, Func<CancellationToken, Task>>();
            _versions.Add(1, ct => Task.CompletedTask);
            _versions.Add(2, UpgradeToVersion2Async);
            _versions.Add(3, UpgradeToVersion3Async);
            _versions.Add(4, UpgradeToVersion4Async);
            _versions.Add(5, UpgradeToVersion5Async);
            _versions.Add(6, UpgradeToVersion6Async);
            _versions.Add(7, UpgradeToVersion7Async);
            _versions.Add(8, UpgradeToVersion8Async);
            _versions.Add(9, UpgradeToVersion9Async);
            _versions.Add(10, UpgradeToVersion10Async);
            _versions.Add(11, UpgradeToVersion11Async);
            _versions.Add(12, UpgradeToVersion12Async);
            _versions.Add(13, UpgradeToVersion13Async);
        }

        public async Task<string> UpgradeDatabaseAsync(string currentVersion, CancellationToken cancellationToken)
        {
            try
            {
                int currentVersionNumber = currentVersion.TryParseAsInt(CultureInfo.InvariantCulture) ?? 0;
                int lastProcessedVersion = currentVersionNumber;

                var applicableVersions = GetApplicableVersions(currentVersionNumber).ToList();

                bool shouldApply = applicableVersions.Count != 0;
                if (shouldApply)
                {
                    int targetVersion = applicableVersions.Last();

                    await UnitOfWork.TransactionalAsync(async inTransaction =>
                    {
                        foreach (var applicableVersion in applicableVersions)
                        {
                            int processingVersion = applicableVersion;

                            await _versions[applicableVersion](cancellationToken).ConfigureAwait(false);

                            lastProcessedVersion = processingVersion;
                        }
                    })
                    .ConfigureAwait(false);
                }

                return lastProcessedVersion.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        private IEnumerable<int> GetApplicableVersions(int currentVersion)
        {
            return _versions.Where(x => x.Key > currentVersion)?.Select(x => x.Key) ?? Enumerable.Empty<int>();
        }

        private async Task UpgradeToVersion2Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool appSettingsExists = await qb.QueryTableExistsAsync("AppSettings", cancellationToken).ConfigureAwait(false);

            if (!appSettingsExists)
            {
                qb.Append(@"CREATE TABLE ""AppSettings"" (
                            ""Id""    varchar NOT NULL,
                            ""Value"" varchar,
                            PRIMARY KEY(""Id""))");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            qb.Append(@"SELECT name FROM sqlite_master WHERE type='table' 
                        AND name NOT LIKE 'sqlite_%'
                        AND name NOT IN ('AppSettings')");
            var tablesToDrop = await qb.QueryAsync<string>(cancellationToken).ConfigureAwait(false);

            tablesToDrop.Each(async x =>
            {
                qb.Append($"DROP TABLE {x}");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            });

            qb.Append(@"CREATE TABLE ""SwSettings"" (
                            ""CompanyId"" varchar NOT NULL,
                            ""Key""   varchar NOT NULL,
                            ""Value"" varchar,
                            PRIMARY KEY(""CompanyId"", ""Key""))");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE ""SwProfiles"" (
                                ""Id"" varchar NOT NULL,
                                ""Description""  varchar NOT NULL,
                                ""Application"" integer,
                                ""Kind"" integer,
                                ""CompanyId"" varchar,
                                PRIMARY KEY(""Id""))");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE ""ProfileFeatures"" (
                  ""Id""   varchar NOT NULL,
                  ""Code""  varchar NOT NULL,
                    PRIMARY KEY(""Id"",""Code""))");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE ""Companies"" (
                            ""Id"" varchar NOT NULL,
                            ""ExternalId"" varchar,
                            ""InternalId"" varchar,
                            ""Name""  varchar NOT NULL,
                            PRIMARY KEY(""Id""))");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE ""Operators"" (
                            ""Id""    varchar NOT NULL,
                            ""CompanyId"" varchar NOT NULL,
                            ""CompanyName""   varchar NOT NULL,
                            ""UserName""  varchar,
                            ""EMail"" varchar,
                            ""Description""   varchar,
                            ""Status""    varchar,
                            ""Language""  varchar,
                            ""PasswordExpirationDate""  varchar(14),
                            ""ProfileId"" varchar,
                            PRIMARY KEY(""Id""))");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE ""UserOperators"" (
                            ""Id""    integer NOT NULL PRIMARY KEY AUTOINCREMENT,
                            ""UserId""    varchar NOT NULL,
                            ""OperatorId""    varchar NOT NULL)");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE ""Users"" (
                            ""Id"" varchar NOT NULL,
                            ""Username""  varchar NOT NULL,
                            ""CompanyId"" varchar NOT NULL,
                            ""Password""  varchar NOT NULL,
                            ""AuthenticationKind"" integer NOT NULL,
                            PRIMARY KEY(""Id""))");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE ""WorkForceActivities"" (
                                ""Id""   varchar NOT NULL,
                                ""ExternalId"" varchar,
                                ""Code""  varchar,
                                ""Origin"" varchar NOT NULL,
                                ""SupplyPointCode""  varchar,
                                ""DeviceSerialNumber""  varchar,
                                ""OperatorId""  varchar,
                                ""CreationDate""  varchar(14),
                                ""WorkOrderData"" varchar,
                                ""OutcomeData"" varchar,
                                ""Status""  varchar(100),
                                ""SentDate""  varchar(14),
                                ""LinkedExternalId"" varchar,
                                ""DueDate""  varchar(14),
                                ""NotesForOperator"" varchar(255),
                                ""OperatorNotes"" varchar(255),
                                PRIMARY KEY(""Id""))");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
        }

        private async Task UpgradeToVersion3Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool dueDateColumnExists = await qb.QueryColumnExistsAsync("WorkForceActivities", "DueDate", cancellationToken).ConfigureAwait(false);
            if (!dueDateColumnExists)
            {
                qb.Append("alter table WorkForceActivities add column DueDate varchar(14)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool notesForOperatorColumnExists = await qb.QueryColumnExistsAsync("WorkForceActivities", "NotesForOperator", cancellationToken).ConfigureAwait(false);
            if (!notesForOperatorColumnExists)
            {
                qb.Append("alter table WorkForceActivities add column NotesForOperator varchar(255)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool OperatorNotesColumnExists = await qb.QueryColumnExistsAsync("WorkForceActivities", "OperatorNotes", cancellationToken).ConfigureAwait(false);
            if (!notesForOperatorColumnExists)
            {
                qb.Append("alter table WorkForceActivities add column OperatorNotes varchar(255)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task UpgradeToVersion4Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool tblFirmwareVersionsExists = await qb.QueryTableExistsAsync("tblFirmwareVersions", cancellationToken).ConfigureAwait(false);

            if (!tblFirmwareVersionsExists)
            {
                qb.Append(@"CREATE TABLE ""tblFirmwareVersions"" (
                       ""Id""  integer NOT NULL PRIMARY KEY AUTOINCREMENT,
                       ""DFR"" varchar NOT NULL,
                       ""CIA"" varchar NOT NULL,
                       ""VF"" varchar NOT NULL,
                       ""FID"" varchar NOT NULL,
                       ""FLN"" varchar NOT NULL,
                       ""COST"" varchar NOT NULL,
                       ""UPD"" varchar NOT NULL)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task UpgradeToVersion5Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool tblHesPluginsExists = await qb.QueryTableExistsAsync("tblHesPlugins", cancellationToken).ConfigureAwait(false);

            if (!tblHesPluginsExists)
            {
                qb.Append(@"CREATE TABLE ""tblHesPlugins"" (
                ""Id"" varchar NOT NULL,
                ""CompanyId"" varchar NOT NULL,
                ""Value"" varchar,
                 PRIMARY KEY(""Id""))");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task UpgradeToVersion6Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool tblDeviceEventsRawDataExists = await qb.QueryTableExistsAsync("DeviceEventsRawData", cancellationToken).ConfigureAwait(false);
            if (!tblDeviceEventsRawDataExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceEventsRawData"" (
                ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                ""SerialNumber"" TEXT NOT NULL,
                ""ModelKind"" TEXT NOT NULL,
                ""EventKind"" TEXT NOT NULL,
                ""SearchTimestamp"" TEXT NOT NULL,
                ""AcquireTimestamp"" TEXT NOT NULL,
                ""Timestamp"" TEXT NOT NULL,
                ""Content"" TEXT NOT NULL,
                ""SentDate"" TEXT)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool tblDeviceQuarterHourLoadProfilesRawDataExists = await qb.QueryTableExistsAsync("DeviceQuarterHourLoadProfilesRawData", cancellationToken).ConfigureAwait(false);
            if (!tblDeviceQuarterHourLoadProfilesRawDataExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceQuarterHourLoadProfilesRawData"" (
                ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                ""SerialNumber"" TEXT NOT NULL,
                ""ModelKind"" TEXT NOT NULL,
                ""MeasureKind"" TEXT NOT NULL,
                ""UnitOfMeasure"" TEXT NOT NULL,
                ""SearchTimestamp"" TEXT NOT NULL,
                ""AcquireTimestamp"" TEXT NOT NULL,
                ""Timestamp"" TEXT NOT NULL,
                ""Content"" TEXT NOT NULL,
                ""SentDate"" TEXT)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool tblDeviceReadingsRawDataExists = await qb.QueryTableExistsAsync("DeviceReadingsRawData", cancellationToken).ConfigureAwait(false);
            if (!tblDeviceReadingsRawDataExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceReadingsRawData"" (
                ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                ""SerialNumber"" TEXT NOT NULL,
                ""ModelKind"" TEXT NOT NULL,
                ""MeasureKind"" TEXT NOT NULL,
                ""UnitOfMeasure"" TEXT NOT NULL,
                ""SearchTimestamp"" TEXT NOT NULL,
                ""AcquireTimestamp"" TEXT NOT NULL,
                ""Timestamp"" TEXT NOT NULL,
                ""Content"" TEXT NOT NULL,
                ""SentDate"" TEXT,
                ""SamplingKind"" TEXT NOT NULL)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task UpgradeToVersion7Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool tblDeviceEventsRawDataStatusColumnExists = await qb.QueryColumnExistsAsync("DeviceEventsRawData", "Status", cancellationToken).ConfigureAwait(false);
            if (tblDeviceEventsRawDataStatusColumnExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceEventsRawData_New"" (
                            ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            ""SerialNumber"" TEXT NOT NULL,
                            ""ModelKind"" TEXT NOT NULL,
                            ""EventKind"" TEXT NOT NULL,
                            ""SearchTimestamp"" TEXT NOT NULL,
                            ""AcquireTimestamp"" TEXT NOT NULL,
                            ""Timestamp"" TEXT NOT NULL,
                            ""Content"" TEXT NOT NULL,
                            ""SentDate"" TEXT);

                        INSERT INTO DeviceEventsRawData_New SELECT Id, 
                                                                   SerialNumber,
                                                                   ModelKind,
                                                                   EventKind,
                                                                   SearchTimestamp,
                                                                   AcquireTimestamp,
                                                                   Timestamp,
                                                                   Content, 
                                                                   SentDate 
                                                           FROM DeviceEventsRawData;
                DROP TABLE DeviceEventsRawData;
                ALTER TABLE DeviceEventsRawData_New RENAME TO DeviceEventsRawData;");

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool tblDeviceQuarterHourLoadProfilesRawDataStatusColumnExists = await qb.QueryColumnExistsAsync("DeviceQuarterHourLoadProfilesRawData", "Status", cancellationToken).ConfigureAwait(false);
            if (tblDeviceQuarterHourLoadProfilesRawDataStatusColumnExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceQuarterHourLoadProfilesRawData_New"" (
                            ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            ""SerialNumber"" TEXT NOT NULL,
                            ""ModelKind"" TEXT NOT NULL,
                            ""MeasureKind"" TEXT NOT NULL,
                            ""UnitOfMeasure"" TEXT NOT NULL,
                            ""SearchTimestamp"" TEXT NOT NULL,
                            ""AcquireTimestamp"" TEXT NOT NULL,
                            ""Timestamp"" TEXT NOT NULL,
                            ""Content"" TEXT NOT NULL,
                            ""SentDate"" TEXT);

                        INSERT INTO DeviceQuarterHourLoadProfilesRawData_New SELECT Id, 
                                                                   SerialNumber,
                                                                   ModelKind,
                                                                   MeasureKind,
                                                                   UnitOfMeasure,
                                                                   SearchTimestamp,
                                                                   AcquireTimestamp,
                                                                   Timestamp,
                                                                   Content, 
                                                                   SentDate 
                                                           FROM DeviceQuarterHourLoadProfilesRawData;
                DROP TABLE DeviceQuarterHourLoadProfilesRawData;
                ALTER TABLE DeviceQuarterHourLoadProfilesRawData_New RENAME TO DeviceQuarterHourLoadProfilesRawData;");

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool tblDeviceReadingsRawDataStatusColumnExists = await qb.QueryColumnExistsAsync("DeviceReadingsRawData", "Status", cancellationToken).ConfigureAwait(false);
            if (tblDeviceReadingsRawDataStatusColumnExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceReadingsRawData_New"" (
                            ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            ""SerialNumber"" TEXT NOT NULL,
                            ""ModelKind"" TEXT NOT NULL,
                            ""MeasureKind"" TEXT NOT NULL,
                            ""UnitOfMeasure"" TEXT NOT NULL,
                            ""SearchTimestamp"" TEXT NOT NULL,
                            ""AcquireTimestamp"" TEXT NOT NULL,
                            ""Timestamp"" TEXT NOT NULL,
                            ""Content"" TEXT NOT NULL,
                            ""SentDate"" TEXT,
                            ""SamplingKind"" TEXT NOT NULL);

                        INSERT INTO DeviceReadingsRawData_New SELECT Id, 
                                                                   SerialNumber,
                                                                   ModelKind,
                                                                   MeasureKind,
                                                                   UnitOfMeasure,
                                                                   SearchTimestamp,
                                                                   AcquireTimestamp,
                                                                   Timestamp,
                                                                   Content, 
                                                                   SentDate,
                                                                   SamplingKind 
                                                           FROM DeviceReadingsRawData;
                DROP TABLE DeviceReadingsRawData;
                ALTER TABLE DeviceReadingsRawData_New RENAME TO DeviceReadingsRawData;");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task UpgradeToVersion8Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool tblDeviceEventsRawDataAcquireTimestampColumnExists = await qb.QueryColumnExistsAsync("DeviceEventsRawData", "AcquireTimestamp", cancellationToken).ConfigureAwait(false);
            if (tblDeviceEventsRawDataAcquireTimestampColumnExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceEventsRawData_New"" (
                            ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            ""SerialNumber"" TEXT NOT NULL,
                            ""ModelKind"" TEXT NOT NULL,
                            ""EventKind"" TEXT NOT NULL,
                            ""SearchTimestamp"" TEXT NOT NULL,
                            ""Timestamp"" TEXT NOT NULL,
                            ""Content"" TEXT NOT NULL,
                            ""SentDate"" TEXT);

                        INSERT INTO DeviceEventsRawData_New SELECT Id, 
                                                                   SerialNumber,
                                                                   ModelKind,
                                                                   EventKind,
                                                                   SearchTimestamp,
                                                                   Timestamp,
                                                                   Content, 
                                                                   SentDate 
                                                           FROM DeviceEventsRawData;
                DROP TABLE DeviceEventsRawData;
                ALTER TABLE DeviceEventsRawData_New RENAME TO DeviceEventsRawData;");

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool tblDeviceQuarterHourLoadProfilesRawDataAcquireTimestampColumnExists = await qb.QueryColumnExistsAsync("DeviceQuarterHourLoadProfilesRawData", "AcquireTimestamp", cancellationToken).ConfigureAwait(false);
            if (tblDeviceQuarterHourLoadProfilesRawDataAcquireTimestampColumnExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceQuarterHourLoadProfilesRawData_New"" (
                            ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            ""SerialNumber"" TEXT NOT NULL,
                            ""ModelKind"" TEXT NOT NULL,
                            ""MeasureKind"" TEXT NOT NULL,
                            ""UnitOfMeasure"" TEXT NOT NULL,
                            ""SearchTimestamp"" TEXT NOT NULL,
                            ""Timestamp"" TEXT NOT NULL,
                            ""Content"" TEXT NOT NULL,
                            ""SentDate"" TEXT);

                        INSERT INTO DeviceQuarterHourLoadProfilesRawData_New SELECT Id, 
                                                                   SerialNumber,
                                                                   ModelKind,
                                                                   MeasureKind,
                                                                   UnitOfMeasure,
                                                                   SearchTimestamp,
                                                                   Timestamp,
                                                                   Content, 
                                                                   SentDate 
                                                           FROM DeviceQuarterHourLoadProfilesRawData;
                DROP TABLE DeviceQuarterHourLoadProfilesRawData;
                ALTER TABLE DeviceQuarterHourLoadProfilesRawData_New RENAME TO DeviceQuarterHourLoadProfilesRawData;");

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool tblDeviceReadingsRawDataAcquireTimestampColumnExists = await qb.QueryColumnExistsAsync("DeviceReadingsRawData", "AcquireTimestamp", cancellationToken).ConfigureAwait(false);
            if (tblDeviceReadingsRawDataAcquireTimestampColumnExists)
            {
                qb.Append(@"CREATE TABLE ""DeviceReadingsRawData_New"" (
                            ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            ""SerialNumber"" TEXT NOT NULL,
                            ""ModelKind"" TEXT NOT NULL,
                            ""MeasureKind"" TEXT NOT NULL,
                            ""UnitOfMeasure"" TEXT NOT NULL,
                            ""SearchTimestamp"" TEXT NOT NULL,
                            ""Timestamp"" TEXT NOT NULL,
                            ""Content"" TEXT NOT NULL,
                            ""SentDate"" TEXT,
                            ""SamplingKind"" TEXT NOT NULL);

                        INSERT INTO DeviceReadingsRawData_New SELECT Id, 
                                                                   SerialNumber,
                                                                   ModelKind,
                                                                   MeasureKind,
                                                                   UnitOfMeasure,
                                                                   SearchTimestamp,
                                                                   Timestamp,
                                                                   Content, 
                                                                   SentDate,
                                                                   SamplingKind 
                                                           FROM DeviceReadingsRawData;
                DROP TABLE DeviceReadingsRawData;
                ALTER TABLE DeviceReadingsRawData_New RENAME TO DeviceReadingsRawData;");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task UpgradeToVersion9Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            bool tblWorkForceDataReadingActivitiesExists = await qb.QueryTableExistsAsync("WorkForceDataReadingActivities", cancellationToken).ConfigureAwait(false);
            if (!tblWorkForceDataReadingActivitiesExists)
            {
                qb.Append(@"CREATE TABLE ""WorkForceDataReadingActivities"" (
	                        ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
	                        ""ActivitiesId""	TEXT NOT NULL,
	                        ""MassiveId""	TEXT NOT NULL,
	                        ""DeviceSerialNumber""	TEXT NOT NULL,
	                        ""SupplyPointCode""	TEXT,
	                        ""DeviceSecurityKey""	TEXT,
	                        ""PositionAddress""	TEXT,
	                        ""PositionMunicipality""	TEXT,
	                        ""ActivityData""	TEXT NOT NULL,
	                        ""OutcomeData""	TEXT,
	                        ""Status""	TEXT NOT NULL,
	                        ""SentDate""	TEXT,
	                        ""CreationDate""	TEXT NOT NULL)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                qb.Append("CREATE INDEX idx_workforcedatareading_massiveid ON WorkForceDataReadingActivities(MassiveId)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }

            bool tblMassiveWorkForceDataReadingOrdersExists = await qb.QueryTableExistsAsync("MassiveWorkForceDataReadingOrders", cancellationToken).ConfigureAwait(false);
            if (!tblMassiveWorkForceDataReadingOrdersExists)
            {
                qb.Append(@"CREATE TABLE ""MassiveWorkForceDataReadingOrders"" (
	                        ""Id""	INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
	                        ""ExternalId""	INTEGER NOT NULL UNIQUE,
	                        ""ExternalCode""	TEXT,
	                        ""Service""	TEXT NOT NULL,
	                        ""ExecutionMode""	TEXT NOT NULL,
	                        ""OperatorId""	TEXT NOT NULL,
	                        ""WorkOrderData""	TEXT NOT NULL,
	                        ""Status""	TEXT NOT NULL,
	                        ""SentDate""	TEXT,
	                        ""DueDate""	TEXT,
	                        ""NotesForOperator""	TEXT,
	                        ""OperatorNotes""	TEXT,
	                        ""CreationDate""	TEXT NOT NULL,
	                        ""PercentageCompletionThreshold""	REAL NOT NULL)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                //Add index to MassiveWorkForceDataReadingOrders
                qb.Append("CREATE INDEX idx_massiveworkforce_externalid ON MassiveWorkForceDataReadingOrders(ExternalId)");
                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task UpgradeToVersion10Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            qb.Append("DROP TABLE IF EXISTS DeviceQuarterHourLoadProfilesRawData");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE IF NOT EXISTS ""DeviceQuarterHourLoadProfilesRawData"" (
                        ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        ""OperatorId"" TEXT NOT NULL,
                        ""SerialNumber"" TEXT NOT NULL,
                        ""ModelKind"" TEXT NOT NULL,
                        ""MeasureKind"" TEXT NOT NULL,
                        ""UnitOfMeasure"" TEXT NOT NULL,
                        ""SearchTimestamp"" TEXT NOT NULL,
                        ""AcquireTimestamp"" TEXT NOT NULL,
                        ""Timestamp"" TEXT NOT NULL,
                        ""Content"" TEXT NOT NULL,
                        ""SentDate"" TEXT)");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append("DROP TABLE IF EXISTS DeviceReadingsRawData");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE IF NOT EXISTS ""DeviceReadingsRawData"" (
                        ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        ""OperatorId"" TEXT NOT NULL,
                        ""SerialNumber"" TEXT NOT NULL,
                        ""ModelKind"" TEXT NOT NULL,
                        ""MeasureKind"" TEXT NOT NULL,
                        ""UnitOfMeasure"" TEXT NOT NULL,
                        ""SearchTimestamp"" TEXT NOT NULL,
                        ""AcquireTimestamp"" TEXT NOT NULL,
                        ""Timestamp"" TEXT NOT NULL,
                        ""Content"" TEXT NOT NULL,
                        ""SentDate"" TEXT)");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append("DROP TABLE IF EXISTS DeviceEventsRawData");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE IF NOT EXISTS ""DeviceEventsRawData"" (
                        ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        ""OperatorId"" TEXT NOT NULL,
                        ""SerialNumber"" TEXT NOT NULL,
                        ""ModelKind"" TEXT NOT NULL,
                        ""EventKind"" TEXT NOT NULL,
                        ""SearchTimestamp"" TEXT NOT NULL,
                        ""AcquireTimestamp"" TEXT NOT NULL,
                        ""Timestamp"" TEXT NOT NULL,
                        ""Content"" TEXT NOT NULL,
                        ""SentDate"" TEXT)");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
        }

        private async Task UpgradeToVersion11Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            qb.AddLine("DROP TABLE IF EXISTS DeviceQuarterHourLoadProfilesRawData;");
            qb.AddLine("DROP TABLE IF EXISTS DeviceLoadProfilesRawData;");
            qb.AddLine("DROP TABLE IF EXISTS DeviceTracesRawData;");
            qb.AddLine("DROP TABLE IF EXISTS DeviceTraceRawData;");

            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE IF NOT EXISTS ""DeviceTracesRawData"" (
                        ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        ""OperatorId"" TEXT NOT NULL,
                        ""SerialNumber"" TEXT NOT NULL,
                        ""SupplyPointCode"" TEXT,
                        ""ModelKind"" TEXT NOT NULL,
                        ""MeasureKind"" TEXT NOT NULL,
                        ""UnitOfMeasure"" TEXT NOT NULL,
                        ""SearchTimestamp"" TEXT NOT NULL,
                        ""Timestamp"" TEXT NOT NULL,
                        ""SamplingKind"" TEXT NOT NULL,
                        ""Representation"" TEXT NOT NULL,
                        ""Content"" TEXT NOT NULL,
                        ""ProcessingSessionId"" TEXT,
                        ""ProcessingDate"" TEXT,
                        ""SentDate"" TEXT)");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append("DROP TABLE IF EXISTS DeviceReadingsRawData");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE IF NOT EXISTS ""DeviceReadingsRawData"" (
                        ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        ""OperatorId"" TEXT NOT NULL,
                        ""SerialNumber"" TEXT NOT NULL,
                        ""SupplyPointCode"" TEXT,
                        ""ModelKind"" TEXT NOT NULL,
                        ""MeasureKind"" TEXT NOT NULL,
                        ""UnitOfMeasure"" TEXT NOT NULL,
                        ""SearchTimestamp"" TEXT NOT NULL,
                        ""Timestamp"" TEXT NOT NULL,
                        ""SamplingKind"" TEXT NOT NULL,
                        ""Representation"" TEXT NOT NULL, 
                        ""Content"" TEXT NOT NULL,
                        ""ProcessingSessionId"" TEXT,
                        ""ProcessingDate"" TEXT,
                        ""SentDate"" TEXT)");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append("DROP TABLE IF EXISTS DeviceEventsRawData");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

            qb.Append(@"CREATE TABLE IF NOT EXISTS ""DeviceEventsRawData"" (
                        ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        ""OperatorId"" TEXT NOT NULL,
                        ""SerialNumber"" TEXT NOT NULL,
                        ""SupplyPointCode"" TEXT,
                        ""ModelKind"" TEXT NOT NULL,
                        ""EventQueue"" TEXT NOT NULL,
                        ""SearchTimestamp"" TEXT NOT NULL,
                        ""Timestamp"" TEXT NOT NULL,
                        ""Content"" TEXT NOT NULL,
                        ""ProcessingSessionId"" TEXT,
                        ""ProcessingDate"" TEXT,
                        ""SentDate"" TEXT)");
            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
        }

        private async Task UpgradeToVersion12Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            qb.AddLine("CREATE INDEX idx_events_ope_sn_model_queue ON DeviceEventsRawData (OperatorId,SerialNumber,ModelKind,EventQueue);");
            qb.AddLine("CREATE INDEX idx_events_nullsentdate ON DeviceEventsRawData (SentDate) WHERE SentDate IS NULL;");
            qb.AddLine("CREATE INDEX idx_events_procsessid_procdate ON DeviceEventsRawData (ProcessingSessionId,ProcessingDate);");

            qb.AddLine("CREATE INDEX idx_readings_ope_sn_model_kind_repr ON DeviceReadingsRawData (OperatorId,SerialNumber,ModelKind,MeasureKind,Representation);");
            qb.AddLine("CREATE INDEX idx_readings_nullsentdate ON DeviceReadingsRawData (SentDate) WHERE SentDate IS NULL;");
            qb.AddLine("CREATE INDEX idx_readings_procsessid_procdate ON DeviceReadingsRawData (ProcessingSessionId,ProcessingDate);");

            qb.AddLine("CREATE INDEX idx_traces_ope_sn_model_kind ON DeviceTracesRawData (OperatorId,SerialNumber,ModelKind,MeasureKind);");
            qb.AddLine("CREATE INDEX idx_traces_nullsentdate ON DeviceTracesRawData (SentDate) WHERE SentDate IS NULL;");
            qb.AddLine("CREATE INDEX idx_traces_procsessid_procdate ON DeviceTracesRawData (ProcessingSessionId,ProcessingDate);");

            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
        }

        private async Task UpgradeToVersion13Async(CancellationToken cancellationToken)
        {
            var qb = UnitOfWork.CreateQueryBuilder();

            qb.AddLine("DELETE FROM DeviceEventsRawData;");

            qb.AddLine("DELETE FROM DeviceReadingsRawData;");

            qb.AddLine("DELETE FROM DeviceTracesRawData;");

            await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}