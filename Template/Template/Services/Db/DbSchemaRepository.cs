using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Template.Model;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.Services.Db
{
    public interface IDbSchemaRepository : ITemplateRepository<ITemplateUnitOfWork>
    {
        Task<string> UpgradeDatabaseAsync();
    }

    public class DbSchemaRepository : TemplateRepository<ITemplateUnitOfWork>, IDbSchemaRepository
    {
        private readonly Dictionary<int, Func<Task>> _versions;

        public DbSchemaRepository()
        {
            _versions = new Dictionary<int, Func<Task>>();
            _versions.Add(1, () => Task.CompletedTask);
        }

        public async Task<string> UpgradeDatabaseAsync()
        {
            try
            {
                int currentVersion = UnitOfWork.Context.Configuration.DatabaseVersion.TryParseAsInt(CultureInfo.InvariantCulture) ?? 0;
                int lastProcessedVersion = currentVersion;

                var applicableVersions = GetApplicableVersions(currentVersion).ToList();

                bool shouldApply = applicableVersions.Count != 0;
                if (shouldApply)
                {
                    int targetVersion = applicableVersions.Last();

                    await UnitOfWork.TransactionalAsync(async inTransaction =>
                    {
                        foreach (var applicableVersion in applicableVersions)
                        {
                            int processingVersion = applicableVersion;

                            await _versions[applicableVersion]().ConfigureAwait(false);

                            lastProcessedVersion = processingVersion;
                        }

                        await SaveDbVersionAsync(lastProcessedVersion).ConfigureAwait(false);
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


        private Task SaveDbVersionAsync(int dbVersion)
        {
            return UnitOfWork.DbService
                .SaveAppSettingAsync(DbAppSettingKind.DatabaseVersion, dbVersion.ToString(CultureInfo.InvariantCulture));
        }
    }
}
