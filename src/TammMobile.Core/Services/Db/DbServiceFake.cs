#if DEBUG_TEST_FEATURES
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Mdm;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Services.Db;

public class DbServiceFake : DbService
{
    public DbServiceFake(ITMDI<IAppSettingsRepository> repoAppSettings,
                            ITMDI<ISwSettingsRepository> repoSwSettings,
                            ITMDI<ICompanyRepository> repoCompanies,
                            ITMDI<IUsersRepository> repoUsers,
                            ITMDI<IWorkForceActivitiesRepository> repoWorkForceActivities,
                            ITMDI<ISwFeatureRepository> repoProfileFeatures,
                            ITMDI<IFirmwareVersionRepository> repoFirmwareVersions,
                            ITMDI<IHesPluginRepository> repoHesPlugins,
                            ITMDI<IDeviceTracesRawDataRepository> repoDeviceTracesRawData,
                            ITMDI<IDeviceReadingsRawDataRepository> repoDeviceReadingsRawData,
                            ITMDI<IDeviceEventsRawDataRepository> repoDeviceEventsRawData,
                            ITMDI<IWorkForceDataReadingActivityRepository> repoWorkForceDataReadingActivities,
                            ITMDI<IMassiveWorkForceDataReadingOrderRepository> repoMassiveWorkForceDataReadingOrders,
                            ITMDI<IDbSchemaRepository> repoDbSchema)
        : base(repoAppSettings, repoSwSettings, repoCompanies, repoUsers, repoWorkForceActivities, repoProfileFeatures, repoFirmwareVersions, repoHesPlugins,
                 repoDeviceTracesRawData, repoDeviceReadingsRawData, repoDeviceEventsRawData, repoWorkForceDataReadingActivities,
                 repoMassiveWorkForceDataReadingOrders, repoDbSchema)
    {
    }

    protected override async Task FillSoftwareOptionsAsync(TMSoftwareOptions options, CancellationToken cancellationToken)
    {
        var swSettings = await _repoSwSettings.Value.SearchAsync(cancellationToken).ConfigureAwait(false);

        if (UnitOfWork.Context.Application.DebugOptions.HasUserAllTammMobileCodesEnabled)
        {
            var companies = swSettings.Select(x => x.CompanyId).Distinct().ToList();

            MdmHelper.TammMobileModuleCodes.Each(x =>
            {
                foreach (var company in companies)
                {
                    var setting = swSettings.FirstOrDefault(y => y.CompanyId == company && y.Key == x);
                    if (setting is null)
                    {
                        setting = new DbSwSetting { CompanyId = company, Key = x };
                        swSettings.Add(setting);
                    }
                    setting.Value = "X";
                }
            });
        }

        options.Acquire(swSettings);
    }
}
#endif