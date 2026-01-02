using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Data.Model;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;

namespace TammMobile.Core.Services.Db;

public interface IDbService : ITMService
{
    Task LoadAndConsolidateAppSettingsAsync(CancellationToken cancellationToken);

    Task<DbAppSetting> SearchAppSettingAsync(string parameter, CancellationToken cancellationToken);
    Task<IEnumerable<DbAppSetting>> SearchAppSettingsAsync(List<string> parameters, CancellationToken cancellationToken);
    Task<DbAppSetting> SaveAppSettingAsync(string id, string value, bool reloadSettings, CancellationToken cancellationToken);
    Task<TMAppOptions> SaveAppSettingsAsync(TMAppOptions options, CancellationToken cancellationToken);

    Task<TammMobileLicenseV1> SaveLicenseDataAsync(TammMobileLicenseV1 license, CancellationToken cancellationToken);

    Task<DbAppSetting> SaveCounterAsync(int counter, CancellationToken cancellationToken);
    int IncrementCounter(int counter);
    string BuildOnDemandExternalId(string internalCompanyId, int counter);

    Task SaveLastUserLoginAsync(ITrnMobileUser user, CancellationToken cancellationToken);

    Task<IEnumerable<DbCompany>> SearchCompaniesAsync(CancellationToken cancellationToken);
    Task<DbCompany> LoadCompanyAsync(string id, CancellationToken cancellationToken);
    Task<DbCompany> LoadCompanyByExternalIdAsync(string externalId, CancellationToken cancellationToken);

    Task<DbUser> LoadUserAsync(string userName, string companyId, CancellationToken cancellationToken);
    Task InsertOrUpdateLoggedUserAsync(string username, string password, string companyId, TrnAuthenticationKind authenticationKind, LoggedUserV1 loggedUser, CancellationToken cancellationToken);

    Task<DbOperator> LoadOperatorByCompanyAsync(string companyId, IEnumerable<string> operatorIdItems, CancellationToken cancellationToken);
    Task<IEnumerable<DbUserOperator>> SearchUserOperatorsAsync(string userId, CancellationToken cancellationToken);

    Task SyncMdmCompaniesV1ItemsAsync(List<CompanyV1> items, CancellationToken cancellationToken);
    Task SyncMdmOperatorsV1ItemsAsync(List<OperatorV1> items, string languageTag, CancellationToken cancellationToken);
    Task SyncMdmSwSettingsV1ItemsAsync(List<SwSettingV1> items, CancellationToken cancellationToken);

    Task<IEnumerable<string>> GetSwFeatureCodesAsync(string profileId, CancellationToken cancellationToken);
    Task SyncProfileFeaturesAsync(string id, IEnumerable<SwFeatureBaseInfoV1> profileFeatureItems, CancellationToken cancellationToken);

    Task<bool> IsDiagnosticsOutputModuleEnabledAsync(string companyId, CancellationToken cancellationToken);

    Task<IEnumerable<Data.DbWorkForceActivity>> SearchWorkForceActivitiesAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken);
    Task<IEnumerable<Data.DbWorkForceActivity>> SearchWorkForceActivitiesAsync(string operatorId, string externalId, CancellationToken cancellationToken);
    Task<IEnumerable<DbWorkForceActivity>> SaveWorkForceOrdersAsync(IEnumerable<WorkForceOrderV1> workForceOrderItems, WorkForceActivityOrigin origin, CancellationToken cancellationToken);
    Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SaveMassiveWorkForceDataReadingOrdersAsync(IEnumerable<WfmMassiveWorkForceDataReadingOrderV1> workForceOrderItems, CancellationToken cancellationToken);
    Task<IEnumerable<DbWorkForceDataReadingActivity>> SaveWorkForceDataReadingActivitiesAsync(IEnumerable<WfmWorkForceDataReadingOrderV1> dataReadingActivities, CancellationToken cancellationToken);

    Task<DbWorkForceActivity> CreateDbWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken);
    Task<DbWorkForceActivity> UpdateWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken);

    Task<IEnumerable<DbFirmwareVersion>> SearchFirmwareVersionsAsync(string idn, DeviceModelKind? deviceModelKind, string dfr, string cia, string vf, string fln, CancellationToken cancellationToken);

    Task<List<DbHesPlugin>> SaveHesPluginV1sAsync(List<HesPluginMainInfoV1> hesPluginV1s, string companyId, CancellationToken cancellationToken);
    Task<IEnumerable<DbHesPlugin>> SearchHesPluginsAsync(string companyId, CancellationToken cancellationToken);

    Task<IEnumerable<DbDeviceTraceRawData>> SearchDeviceTracesRawDataAsync
    (
        TrnLongFilter id,
        TrnStringFilter operatorId,
        TrnStringFilter serialNumber,
        TrnEnumFilter<DeviceModelKind> modelKind,
        TrnEnumFilter<DeviceMeasureKind> measureKind,
        TrnEnumFilter<DeviceMeasureSamplingKind> measureSamplingKind,
        TrnDateTimeFilter searchTimestamp,
        TrnDateTimeFilter timestamp,
        TrnStringFilter processingSessionId,
        TrnDateTimeFilter processingDate,
        TrnDateTimeFilter sentDate,
        int? maxItems,
        CancellationToken cancellationToken
    );

    Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchDeviceTracesForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken);

    Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchDeviceTracesForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken);

    Task<int> GetDeviceTracesCountAsync(string operatorId, bool? toSend, CancellationToken cancellationToken);

    Task<IEnumerable<DbDeviceTraceRawData>> MarkDeviceTracesRawDataToSendAsync
    (
         DeviceMeasureSamplingKind measureSamplingKind,
         string operatorId,
         string processingSessionId,
         DateTime processingDate,
         int? maxItems,
         CancellationToken cancellationToken
    );

    Task<int> CreateDeviceTracesRawDataAsync(List<DbDeviceTraceRawData> items, CancellationToken cancellationToken);

    Task DeleteDeviceTracesRawDataAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, DeviceMeasureKind? measureKind, CancellationToken cancellationToken);

    Task<int> UpdateSentDeviceTracesAsync(List<DbDeviceTraceRawData> items, DateTime sentDate, CancellationToken cancellationToken);

    Task<IEnumerable<DbDeviceReadingRawData>> SearchDeviceReadingsRawDataAsync
    (
        TrnLongFilter id,
        TrnStringFilter operatorId,
        TrnStringFilter serialNumber,
        TrnEnumFilter<DeviceModelKind> modelKind,
        TrnEnumFilter<DeviceMeasureKind> measureKind,
        TrnEnumFilter<DeviceMeasureRepresentation> measureRepresentation,
        TrnEnumFilter<DeviceMeasureSamplingKind> measureSamplingKind,
        TrnDateTimeFilter searchTimestamp,
        TrnDateTimeFilter timestamp,
        TrnStringFilter processingSessionId,
        TrnDateTimeFilter processingDate,
        TrnDateTimeFilter sentDate,
        int? maxItems,
        CancellationToken cancellationToken
    );

    Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchDeviceReadingsForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken);

    Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchDeviceReadingsForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken);

    Task<int> GetDeviceReadingsCountAsync(string operatorId, bool? toSend, CancellationToken cancellationToken);

    Task<IEnumerable<DbDeviceReadingRawData>> MarkDeviceReadingsRawDataToSendAsync
    (
        string operatorId,
        string processingSessionId,
        DateTime processingDate,
        int? maxItems,
        CancellationToken cancellationToken
    );

    Task<int> CreateDeviceReadingsRawDataAsync(List<DbDeviceReadingRawData> items, CancellationToken cancellationToken);
    Task DeleteDeviceReadingsRawDataAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, DeviceMeasureKind? measureKind, CancellationToken cancellationToken);
    Task<int> UpdateSentDeviceReadingsAsync(List<DbDeviceReadingRawData> items, DateTime sentDate, CancellationToken cancellationToken);

    Task<IEnumerable<DbDeviceEventRawData>> SearchDeviceEventsRawDataAsync
    (
        TrnLongFilter id,
        TrnStringFilter operatorId,
        TrnStringFilter serialNumber,
        TrnEnumFilter<DeviceModelKind> modelKind,
        TrnEnumFilter<MdmDeviceEventQueue> eventQueue,
        TrnDateTimeFilter searchTimestamp,
        TrnDateTimeFilter timestamp,
        TrnStringFilter processingSessionId,
        TrnDateTimeFilter processingDate,
        TrnDateTimeFilter sentDate,
        int? maxItems,
        CancellationToken cancellationToken
    );

    Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchDeviceEventsForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken);

    Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchDeviceEventsForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken);

    Task<int> GetDeviceEventsCountAsync(string operatorId, bool? toSend, CancellationToken cancellationToken);

    Task<IEnumerable<DbDeviceEventRawData>> MarkDeviceEventsRawDataToSendAsync
    (
         string operatorId,
         string processingSessionId,
         DateTime processingDate,
         int? maxItems,
         CancellationToken cancellationToken
    );

    Task<int> CreateDeviceEventsRawDataAsync(List<DbDeviceEventRawData> items, CancellationToken cancellationToken);
    Task DeleteDeviceEventsRawDataAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, MdmDeviceEventQueue? eventQueue, CancellationToken cancellationToken);
    Task<int> UpdateSentDeviceEventsAsync(List<DbDeviceEventRawData> items, DateTime sentDate, CancellationToken cancellationToken);

    Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchWorkForceDataReadingsAsync(string activitiesId, bool notSynchronizedOnly, CancellationToken cancellationToken);
    Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchWorkForceDataReadingsAsync(string activitiesId, string massiveId, CancellationToken cancellationToken);
    Task<DbWorkForceDataReadingActivity> UpdateWorkForceDataReadingActivityAsync(DbWorkForceDataReadingActivity dbWorkForceDataReadingActivity, CancellationToken cancellationToken);

    Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchMassiveWorkForceDataReadingOrdersAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken);
    Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchMassiveWorkForceDataReadingOrdersAsync(string operatorId, string externalId, CancellationToken cancellationToken);
    Task<DbMassiveWorkForceDataReadingOrder> UpdateMassiveWorkForceDataReadingOrderAsync(DbMassiveWorkForceDataReadingOrder dbMassiveWorkForceDataReadingOrder, CancellationToken cancellationToken);
    Task<IEnumerable<DbWorkForceDataReadingActivity>> LoadWorkForceDataReadingsAsync(string massiveId, bool notSynchronizedOnly, CancellationToken cancellationToken);
}

public class DbService : TMService, IDbService
{
    protected readonly Lazy<IAppSettingsRepository> _repoAppSettings;
    protected readonly Lazy<ISwSettingsRepository> _repoSwSettings;
    protected readonly Lazy<ICompanyRepository> _repoCompanies;
    protected readonly Lazy<IUsersRepository> _repoUsers;
    protected readonly Lazy<IWorkForceActivitiesRepository> _repoWorkForceActivities;
    protected readonly Lazy<ISwFeatureRepository> _repoProfileFeatures;
    protected readonly Lazy<IFirmwareVersionRepository> _repoFirmwareVersions;
    protected readonly Lazy<IHesPluginRepository> _repoHesPlugins;
    protected readonly Lazy<IDeviceTracesRawDataRepository> _repoDeviceTracesRawData;
    protected readonly Lazy<IDeviceReadingsRawDataRepository> _repoDeviceReadingsRawData;
    protected readonly Lazy<IDeviceEventsRawDataRepository> _repoDeviceEventsRawData;
    protected readonly Lazy<IWorkForceDataReadingActivityRepository> _repoWorkForceDataReadingActivities;
    protected readonly Lazy<IMassiveWorkForceDataReadingOrderRepository> _repoMassiveWorkForceDataReadingOrders;
    protected readonly Lazy<IDbSchemaRepository> _repoDbSchema;

    public DbService(ITMDI<IAppSettingsRepository> repoAppSettings,
                        ITMDI<ISwSettingsRepository> repoSwSettings,
                        ITMDI<ICompanyRepository> repoCompanies,
                        ITMDI<IUsersRepository> repoUsers,
                        ITMDI<IWorkForceActivitiesRepository> repoWorkForceActivities,
                        ITMDI<ISwFeatureRepository> repoProfileFeatures,
                        ITMDI<IFirmwareVersionRepository> repoFirmwareVersions,
                        ITMDI<IHesPluginRepository> repoHesPlugins,
                        ITMDI<IDeviceTracesRawDataRepository> repoDeviceTracesRawData,
                        ITMDI<IDeviceReadingsRawDataRepository> repoDeviceReadingsRawDataù,
                        ITMDI<IDeviceEventsRawDataRepository> repoDeviceEventsRawData,
                        ITMDI<IWorkForceDataReadingActivityRepository> repoWorkForceDataReadingActivities,
                        ITMDI<IMassiveWorkForceDataReadingOrderRepository> repoMassiveWorkForceDataReadingOrders,
                        ITMDI<IDbSchemaRepository> repoDbSchema)
    {
        _repoAppSettings = repoAppSettings.Use(() => UnitOfWork);
        _repoSwSettings = repoSwSettings.Use(() => UnitOfWork);
        _repoCompanies = repoCompanies.Use(() => UnitOfWork);
        _repoUsers = repoUsers.Use(() => UnitOfWork);
        _repoWorkForceActivities = repoWorkForceActivities.Use(() => UnitOfWork);
        _repoProfileFeatures = repoProfileFeatures.Use(() => UnitOfWork);
        _repoFirmwareVersions = repoFirmwareVersions.Use(() => UnitOfWork);
        _repoHesPlugins = repoHesPlugins.Use(() => UnitOfWork);
        _repoDeviceTracesRawData = repoDeviceTracesRawData.Use(() => UnitOfWork);
        _repoDeviceReadingsRawData = repoDeviceReadingsRawDataù.Use(() => UnitOfWork);
        _repoDeviceEventsRawData = repoDeviceEventsRawData.Use(() => UnitOfWork);
        _repoWorkForceDataReadingActivities = repoWorkForceDataReadingActivities.Use(() => UnitOfWork);
        _repoMassiveWorkForceDataReadingOrders = repoMassiveWorkForceDataReadingOrders.Use(() => UnitOfWork);
        _repoDbSchema = repoDbSchema.Use(() => UnitOfWork);
    }

    public virtual async Task<DbAppSetting> SearchAppSettingAsync(string parameter, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(parameter, () => UnitOfWork.Resources, p => p.Add(nameof(parameter)));

            var dbSettings = await _repoAppSettings.Value.SearchAsync(new TrnStringArrayFilter(parameter), cancellationToken).ConfigureAwait(false);
            return dbSettings.FirstOrDefault();
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<IEnumerable<DbAppSetting>> SearchAppSettingsAsync(List<string> parameters, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(parameters, () => UnitOfWork.Resources, p => p.Add(nameof(parameters)));

            return _repoAppSettings.Value.SearchAsync(new TrnStringArrayFilter(parameters.ToArray()), cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    //TMBL [SHARING] update options
    public virtual async Task LoadAndConsolidateAppSettingsAsync(CancellationToken cancellationToken)
    {
        try
        {
            var appOptions = UnitOfWork.Context.Application.Services.GetRequiredService<ITrnOptionsSingleton<TMAppOptions>>();
            appOptions.Value.DeviceId = UnitOfWork.TsmService.GetDeviceId();

            var softwareOptions = UnitOfWork.Context.Application.Services.GetRequiredService<ITrnOptionsSingleton<TMSoftwareOptions>>();
            try
            {
                await _repoAppSettings.Value.FillAsync(appOptions.Value, cancellationToken).ConfigureAwait(false);

                await FillSoftwareOptionsAsync(softwareOptions.Value, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                var sqliteException = ex as Microsoft.Data.Sqlite.SqliteException;
                if (sqliteException?.ErrorCode != -2147467259)
                    throw;
            }

            string currentDatabaseVersion = appOptions.Value.DatabaseVersion;
            appOptions.Value.DatabaseVersion = await _repoDbSchema.Value.UpgradeDatabaseAsync(currentDatabaseVersion, cancellationToken).ConfigureAwait(false);

            await SaveAppSettingAsync(DbAppSettingKind.DatabaseVersion,
                                        appOptions.Value.DatabaseVersion.ToString(CultureInfo.InvariantCulture),
                                        false,
                                        cancellationToken)
            .ConfigureAwait(false);

            appOptions.NotifyChange();
            softwareOptions.NotifyChange();
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    protected virtual async Task FillSoftwareOptionsAsync(TMSoftwareOptions options, CancellationToken cancellationToken)
    {
        var swSettings = await _repoSwSettings.Value.SearchAsync(cancellationToken).ConfigureAwait(false);
        options.Acquire(swSettings);
    }

    //TMBL [SHARING] update options
    public virtual Task<DbAppSetting> SaveAppSettingAsync(string id, string value, bool reloadSettings, CancellationToken cancellationToken)
    {
        return SaveAppSettingAsync(new DbAppSetting() { Id = id, Value = value }, reloadSettings, cancellationToken);
    }

    //TMBL [SHARING] update options
    public virtual async Task<DbAppSetting> SaveAppSettingAsync(DbAppSetting setting, bool reloadSettings, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(setting, () => UnitOfWork.Resources, p => p.Add(nameof(DbAppSetting)));

            var dbSetting = await _repoAppSettings.Value.SaveAsync(setting, cancellationToken).ConfigureAwait(false);

            if (reloadSettings)
            {
                var options = UnitOfWork.Context.Application.Services.GetRequiredService<ITrnOptionsSingleton<TMAppOptions>>();

                AppSettingsMappingHelper.FillSettingsData(options.Value, setting);

                options.NotifyChange();
            }
            return setting;
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    //TMBL [SHARING] update options
    public virtual async Task<TMAppOptions> SaveAppSettingsAsync(TMAppOptions options, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(options, () => UnitOfWork.Resources, p => p.Add(nameof(options)));

            await _repoAppSettings.Value.SaveAsync(options, cancellationToken).ConfigureAwait(false);

            var appOptions = UnitOfWork.Context.Application.Services.GetRequiredService<ITrnOptionsSingleton<TMAppOptions>>();

            appOptions.Value.Acquire(options);

            appOptions.NotifyChange();

            return options;
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<TammMobileLicenseV1> SaveLicenseDataAsync(TammMobileLicenseV1 license, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(license, () => UnitOfWork.Resources, p => p.Add(nameof(TammMobileLicenseV1)));

            return _repoAppSettings.Value.SaveAsync(license, cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual int IncrementCounter(int counter)
    {
        if (counter <= 0 || counter >= 99999999)
            counter = 1;
        else
            counter += 1;

        return counter;
    }

    public virtual Task<DbAppSetting> SaveCounterAsync(int counter, CancellationToken cancellationToken)
    {
        return SaveAppSettingAsync(DbAppSettingKind.AppActivityCounter, AppSettingsMappingHelper.ActivityCounterToString(counter), true, cancellationToken);
    }

    public virtual async Task SaveLastUserLoginAsync(ITrnMobileUser user, CancellationToken cancellationToken)
    {
        await SaveAppSettingAsync(DbAppSettingKind.LastLoggedInUserName, user.Name, false, cancellationToken).ConfigureAwait(false);
        await SaveAppSettingAsync(DbAppSettingKind.LastLoggedInCompanyId, user.CompanyId, true, cancellationToken).ConfigureAwait(false);
    }

    public virtual Task<IEnumerable<DbCompany>> SearchCompaniesAsync(CancellationToken cancellationToken)
    {
        return _repoCompanies.Value.SearchAsync(cancellationToken);
    }

    public virtual Task<DbCompany> LoadCompanyAsync(string id, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(id, () => UnitOfWork.Resources, p => p.Add(nameof(id)));

            return _repoCompanies.Value.LoadAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<DbCompany> LoadCompanyByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(externalId, () => UnitOfWork.Resources, p => p.Add(nameof(externalId)));

            return _repoCompanies.Value.LoadByExternalIdAsync(externalId, cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<DbUser> LoadUserAsync(string userName, string companyId, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.InvalidKey(userName, () => UnitOfWork.Resources, p => p.Add(nameof(userName)));
            TrnValidation.Against.InvalidKey(companyId, () => UnitOfWork.Resources, p => p.Add(nameof(companyId)));

            return _repoUsers.Value.LoadUserAsync(userName, companyId, cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task InsertOrUpdateLoggedUserAsync(string userName, string password, string companyId,
                                                        TrnAuthenticationKind authenticationKind, LoggedUserV1 loggedUser,
                                                        CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(userName, () => UnitOfWork.Resources, p => p.Add(nameof(userName)));
            TrnValidation.Against.MissingParameter(password, () => UnitOfWork.Resources, p => p.Add(nameof(password)));
            TrnValidation.Against.MissingParameter(companyId, () => UnitOfWork.Resources, p => p.Add(nameof(companyId)));
            TrnValidation.Against.MissingParameter(!authenticationKind.HasDefinedValue(), () => UnitOfWork.Resources, p => p.Add(nameof(TrnAuthenticationKind)));
            TrnValidation.Against.MissingParameter(loggedUser, () => UnitOfWork.Resources, p => p.Add(nameof(LoggedUserV1)));

            var dbUser = new DbUser
            (
                 userId: loggedUser.Id,
                 username: userName,
                 companyId: companyId,
                 password: password,
                 authenticationKind: authenticationKind
            );

            return UnitOfWork.TransactionalAsync(async inTransaction =>
            {
                await _repoUsers.Value.DeleteUserAsync(dbUser.Id, cancellationToken).ConfigureAwait(false);
                await _repoUsers.Value.SaveUserAsync(dbUser, cancellationToken).ConfigureAwait(false);
                await _repoUsers.Value.SyncOperatorsAsync(loggedUser.Operators, loggedUser.Language.Value?.ToLanguageTag(), cancellationToken).ConfigureAwait(false);
                await _repoUsers.Value.InsertUserOperatorsAsync(loggedUser, cancellationToken).ConfigureAwait(false);
            });
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<DbOperator> LoadOperatorByCompanyAsync(string companyId, IEnumerable<string> operatorIdItems, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.InvalidKey(companyId, () => UnitOfWork.Resources, p => p.Add(nameof(companyId)));
            TrnValidation.Against.MissingParameter(operatorIdItems, () => UnitOfWork.Resources,
                                                        p => p.Add(nameof(operatorIdItems)).Add(operatorIdItems));

            return _repoUsers.Value.LoadOperatorByCompanyAsync(new TrnStringFilter(companyId), new TrnStringArrayFilter(operatorIdItems?.ToArray()), cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<IEnumerable<DbUserOperator>> SearchUserOperatorsAsync(string userId, CancellationToken cancellationToken)
    {
        try
        {
            var fltUserId = new TrnStringFilter(userId);

            return _repoUsers.Value.SearchUserOperatorsAsync(fltUserId, cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task SyncMdmCompaniesV1ItemsAsync(List<CompanyV1> items, CancellationToken cancellationToken)
    {
        return _repoCompanies.Value.SyncCompaniesAsync(items, cancellationToken);
    }

    public virtual Task SyncMdmOperatorsV1ItemsAsync(List<OperatorV1> items, string languageTag, CancellationToken cancellationToken)
    {
        return _repoUsers.Value.SyncOperatorsAsync(items, languageTag, cancellationToken);
    }

    public virtual Task SyncMdmSwSettingsV1ItemsAsync(List<SwSettingV1> items, CancellationToken cancellationToken)
    {
        return _repoSwSettings.Value.SynchronizeAsync(items, cancellationToken);
    }

    public virtual Task<IEnumerable<string>> GetSwFeatureCodesAsync(string profileId, CancellationToken cancellationToken)
    {
        return _repoProfileFeatures.Value.GetCodesForAsync(profileId, cancellationToken);
    }

    public virtual Task SyncProfileFeaturesAsync(string id, IEnumerable<SwFeatureBaseInfoV1> profileFeatureItems, CancellationToken cancellationToken)
    {
        return _repoProfileFeatures.Value.SynchronizeAsync(id, profileFeatureItems, cancellationToken);
    }

    public virtual Task<IEnumerable<Data.DbWorkForceActivity>> SearchWorkForceActivitiesAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken)
    {
        return _repoWorkForceActivities.Value.SearchAsync(operatorId, notSynchronizedOnly, cancellationToken);
    }

    public virtual Task<IEnumerable<Data.DbWorkForceActivity>> SearchWorkForceActivitiesAsync(string operatorId, string externalId, CancellationToken cancellationToken)
    {
        return _repoWorkForceActivities.Value.SearchAsync(operatorId, externalId, cancellationToken);
    }

    public virtual Task<IEnumerable<DbWorkForceActivity>> SaveWorkForceOrdersAsync(IEnumerable<WorkForceOrderV1> workForceOrderItems, WorkForceActivityOrigin origin, CancellationToken cancellationToken)
    {
        return _repoWorkForceActivities.Value.CreateWorkForceOrdersIfNeededAsync(workForceOrderItems, origin, cancellationToken);
    }

    public virtual Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SaveMassiveWorkForceDataReadingOrdersAsync(IEnumerable<WfmMassiveWorkForceDataReadingOrderV1> massiveWorkForceDataReadingOrderItems, CancellationToken cancellationToken)
    {
        return _repoMassiveWorkForceDataReadingOrders.Value.CreateMassiveWorkForceDataReadingOrdersIfNeededAsync(massiveWorkForceDataReadingOrderItems, cancellationToken);
    }

    public virtual Task<IEnumerable<DbWorkForceDataReadingActivity>> SaveWorkForceDataReadingActivitiesAsync(IEnumerable<WfmWorkForceDataReadingOrderV1> dataReadingActivities, CancellationToken cancellationToken)
    {
        return _repoWorkForceDataReadingActivities.Value.CreateWorkForceDataReadingActivitiesIfNeededAsync(dataReadingActivities, cancellationToken);
    }

    public virtual Task<DbWorkForceActivity> CreateDbWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken)
    {
        return _repoWorkForceActivities.Value.CreateDbWorkForceActivityAsync(dbWorkForceActivity, cancellationToken);
    }

    public virtual Task<DbWorkForceActivity> UpdateWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken)
    {
        return _repoWorkForceActivities.Value.UpdateWorkForceActivityAsync(dbWorkForceActivity, cancellationToken);
    }

    public virtual Task<IEnumerable<DbFirmwareVersion>> SearchFirmwareVersionsAsync(string idn, DeviceModelKind? deviceModelKind, string dfr, string cia, string vf, string fln, CancellationToken cancellationToken)
    {
        return _repoFirmwareVersions.Value.SearchAsync(idn, deviceModelKind, dfr, cia, vf, fln, cancellationToken);
    }

    public virtual async Task<bool> IsDiagnosticsOutputModuleEnabledAsync(string companyId, CancellationToken cancellationToken)
    {
        try
        {
            TrnValidation.Against.MissingParameter(companyId, () => UnitOfWork.Resources, p => p.Add(nameof(companyId)));

            var diagnosticsModule = await SearchAppSettingAsync(DbAppSettingKind.MDO, cancellationToken).ConfigureAwait(false);

            return diagnosticsModule is not null;
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<List<DbHesPlugin>> SaveHesPluginV1sAsync(List<HesPluginMainInfoV1> hesPluginV1s, string companyId, CancellationToken cancellationToken)
    {
        try
        {
            return _repoHesPlugins.Value.SaveAsync(hesPluginV1s, companyId, cancellationToken);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public virtual Task<IEnumerable<DbHesPlugin>> SearchHesPluginsAsync(string companyId, CancellationToken cancellationToken)
    {
        return _repoHesPlugins.Value.SearchAsync(companyId, cancellationToken);
    }

    public virtual Task<IEnumerable<DbDeviceTraceRawData>> SearchDeviceTracesRawDataAsync
    (
        TrnLongFilter id,
        TrnStringFilter operatorId,
        TrnStringFilter serialNumber,
        TrnEnumFilter<DeviceModelKind> modelKind,
        TrnEnumFilter<DeviceMeasureKind> measureKind,
        TrnEnumFilter<DeviceMeasureSamplingKind> measureSamplingKind,
        TrnDateTimeFilter searchTimestamp,
        TrnDateTimeFilter timestamp,
        TrnStringFilter processingSessionId,
        TrnDateTimeFilter processingDate,
        TrnDateTimeFilter sentDate,
        int? maxItems,
        CancellationToken cancellationToken
    )
    {
        return _repoDeviceTracesRawData.Value.SearchAsync
        (
            id, operatorId, serialNumber, modelKind, measureKind, measureSamplingKind, searchTimestamp, timestamp, processingSessionId, processingDate, sentDate, maxItems, cancellationToken
        );
    }

    public Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchDeviceTracesForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken)
    {
        return _repoDeviceTracesRawData.Value.SearchForDataArchiveGroupedByModelAndSerialNumberAsync(operatorId, cancellationToken);
    }

    public Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchDeviceTracesForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken)
    {
        return _repoDeviceTracesRawData.Value.SearchForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(operatorId, modelKind, serialNumber, cancellationToken);
    }

    public Task<int> GetDeviceTracesCountAsync(string operatorId, bool? toSend, CancellationToken cancellationToken)
    {
        return _repoDeviceTracesRawData.Value.GetCountAsync(new TrnStringFilter(operatorId), toSend, cancellationToken);
    }

    public virtual Task<IEnumerable<DbDeviceTraceRawData>> MarkDeviceTracesRawDataToSendAsync
    (
         DeviceMeasureSamplingKind measureSamplingKind,
         string operatorId,
         string processingSessionId,
         DateTime processingDate,
         int? maxItems,
         CancellationToken cancellationToken
    )
    {
        return _repoDeviceTracesRawData.Value.MarkToSendAsync
        (
            measureSamplingKind, operatorId, processingSessionId, processingDate, maxItems, cancellationToken
        );
    }

    public Task<int> CreateDeviceTracesRawDataAsync(List<DbDeviceTraceRawData> items, CancellationToken cancellationToken)
    {
        return _repoDeviceTracesRawData.Value.CreateAsync(items, cancellationToken);
    }

    public virtual Task DeleteDeviceTracesRawDataAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, DeviceMeasureKind? measureKind, CancellationToken cancellationToken)
    {
        return _repoDeviceTracesRawData.Value.DeleteAsync(operatorId, deviceModelKind, serialNumber, measureKind, cancellationToken);
    }

    public virtual Task<int> UpdateSentDeviceTracesAsync(List<DbDeviceTraceRawData> items, DateTime sentDate, CancellationToken cancellationToken)
    {
        return _repoDeviceTracesRawData.Value.UpdateSentItemsAsync(items, sentDate, cancellationToken);
    }

    public virtual Task<IEnumerable<DbDeviceReadingRawData>> SearchDeviceReadingsRawDataAsync(
         TrnLongFilter id,
         TrnStringFilter operatorId,
         TrnStringFilter serialNumber,
         TrnEnumFilter<DeviceModelKind> modelKind,
         TrnEnumFilter<DeviceMeasureKind> measureKind,
         TrnEnumFilter<DeviceMeasureRepresentation> measureRepresentation,
         TrnEnumFilter<DeviceMeasureSamplingKind> measureSamplingKind,
         TrnDateTimeFilter searchTimestamp,
         TrnDateTimeFilter timestamp,
         TrnStringFilter processingSessionId,
         TrnDateTimeFilter processingDate,
         TrnDateTimeFilter sentDate,
         int? maxItems,
         CancellationToken cancellationToken
    )
    {
        return _repoDeviceReadingsRawData.Value.SearchAsync(
            id,
            operatorId,
            serialNumber,
            modelKind,
            measureKind,
            measureRepresentation,
            measureSamplingKind,
            searchTimestamp,
            timestamp,
            processingSessionId,
            processingDate,
            sentDate,
            maxItems,
            cancellationToken);
    }

    public Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchDeviceReadingsForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken)
    {
        return _repoDeviceReadingsRawData.Value.SearchForDataArchiveGroupedByModelAndSerialNumberAsync(operatorId, cancellationToken);
    }

    public Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchDeviceReadingsForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken)
    {
        return _repoDeviceReadingsRawData.Value.SearchForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(operatorId, modelKind, serialNumber, cancellationToken);
    }

    public Task<int> GetDeviceReadingsCountAsync(string operatorId, bool? toSend, CancellationToken cancellationToken)
    {
        return _repoDeviceReadingsRawData.Value.GetCountAsync(new TrnStringFilter(operatorId), toSend, cancellationToken);
    }

    public virtual Task<IEnumerable<DbDeviceReadingRawData>> MarkDeviceReadingsRawDataToSendAsync
    (
         string operatorId,
         string processingSessionId,
         DateTime processingDate,
         int? maxItems,
         CancellationToken cancellationToken
    )
    {
        return _repoDeviceReadingsRawData.Value.MarkToSendAsync
        (
            operatorId, processingSessionId, processingDate, maxItems, cancellationToken
        );
    }

    public Task<int> CreateDeviceReadingsRawDataAsync(List<DbDeviceReadingRawData> items, CancellationToken cancellationToken)
    {
        return _repoDeviceReadingsRawData.Value.CreateAsync(items, cancellationToken);
    }

    public virtual Task DeleteDeviceReadingsRawDataAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, DeviceMeasureKind? measureKind, CancellationToken cancellationToken)
    {
        return _repoDeviceReadingsRawData.Value.DeleteAsync(operatorId, deviceModelKind, serialNumber, measureKind, cancellationToken);
    }

    public virtual Task<int> UpdateSentDeviceReadingsAsync(List<DbDeviceReadingRawData> items, DateTime sentDate, CancellationToken cancellationToken)
    {
        return _repoDeviceReadingsRawData.Value.UpdateSentItemsAsync(items, sentDate, cancellationToken);
    }

    public virtual Task<IEnumerable<DbDeviceEventRawData>> SearchDeviceEventsRawDataAsync(
         TrnLongFilter id,
         TrnStringFilter operatorId,
         TrnStringFilter serialNumber,
         TrnEnumFilter<DeviceModelKind> modelKind,
         TrnEnumFilter<MdmDeviceEventQueue> eventQueue,
         TrnDateTimeFilter searchTimestamp,
         TrnDateTimeFilter timestamp,
         TrnStringFilter processingSessionId,
         TrnDateTimeFilter processingDate,
         TrnDateTimeFilter sentDate,
         int? maxItems,
         CancellationToken cancellationToken
    )
    {
        return _repoDeviceEventsRawData.Value.SearchAsync(
         id,
         operatorId,
         serialNumber,
         modelKind,
         eventQueue,
         searchTimestamp,
         timestamp,
         processingSessionId,
         processingDate,
         sentDate,
         maxItems,
         cancellationToken);
    }

    public Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchDeviceEventsForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken)
    {
        return _repoDeviceEventsRawData.Value.SearchForDataArchiveGroupedByModelAndSerialNumberAsync(operatorId, cancellationToken);
    }

    public Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchDeviceEventsForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken)
    {
        return _repoDeviceEventsRawData.Value.SearchForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(operatorId, modelKind, serialNumber, cancellationToken);
    }

    public Task<int> GetDeviceEventsCountAsync(string operatorId, bool? toSend, CancellationToken cancellationToken)
    {
        return _repoDeviceEventsRawData.Value.GetCountAsync(new TrnStringFilter(operatorId), toSend, cancellationToken);
    }

    public virtual Task<IEnumerable<DbDeviceEventRawData>> MarkDeviceEventsRawDataToSendAsync
    (
            string operatorId,
            string processingSessionId,
            DateTime processingDate,
            int? maxItems,
            CancellationToken cancellationToken
    )
    {
        return _repoDeviceEventsRawData.Value.MarkToSendAsync
        (
        operatorId, processingSessionId, processingDate, maxItems, cancellationToken
        );
    }

    public Task<int> CreateDeviceEventsRawDataAsync(List<DbDeviceEventRawData> items, CancellationToken cancellationToken)
    {
        return _repoDeviceEventsRawData.Value.CreateAsync(items, cancellationToken);
    }

    public virtual Task DeleteDeviceEventsRawDataAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, MdmDeviceEventQueue? eventQueue, CancellationToken cancellationToken)
    {
        return _repoDeviceEventsRawData.Value.DeleteAsync(operatorId, deviceModelKind, serialNumber, eventQueue, cancellationToken);
    }

    public virtual Task<int> UpdateSentDeviceEventsAsync(List<DbDeviceEventRawData> items, DateTime sentDate, CancellationToken cancellationToken)
    {
        return _repoDeviceEventsRawData.Value.UpdateSentItemsAsync(items, sentDate, cancellationToken);
    }

    public virtual Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchWorkForceDataReadingsAsync(string activitiesId, bool notSynchronizedOnly, CancellationToken cancellationToken)
    {
        return _repoWorkForceDataReadingActivities.Value.SearchAsync(activitiesId, notSynchronizedOnly, cancellationToken);
    }

    public virtual Task<IEnumerable<DbWorkForceDataReadingActivity>> LoadWorkForceDataReadingsAsync(string massiveId, bool notSynchronizedOnly, CancellationToken cancellationToken)
    {
        return _repoWorkForceDataReadingActivities.Value.LoadAsync(massiveId, notSynchronizedOnly, cancellationToken);
    }

    public virtual Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchWorkForceDataReadingsAsync(string activitiesId, string externalId, CancellationToken cancellationToken)
    {
        return _repoWorkForceDataReadingActivities.Value.SearchAsync(activitiesId, externalId, cancellationToken);
    }

    public virtual Task<DbWorkForceDataReadingActivity> UpdateWorkForceDataReadingActivityAsync(DbWorkForceDataReadingActivity dbWorkForceDataReadingActivity, CancellationToken cancellationToken)
    {
        return _repoWorkForceDataReadingActivities.Value.UpdateAsync(dbWorkForceDataReadingActivity, cancellationToken);
    }

    public virtual Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchMassiveWorkForceDataReadingOrdersAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken)
    {
        return _repoMassiveWorkForceDataReadingOrders.Value.SearchAsync(operatorId, notSynchronizedOnly, cancellationToken);
    }

    public virtual Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchMassiveWorkForceDataReadingOrdersAsync(string operatorId, string externalId, CancellationToken cancellationToken)
    {
        return _repoMassiveWorkForceDataReadingOrders.Value.SearchAsync(operatorId, externalId, cancellationToken);
    }

    public virtual Task<DbMassiveWorkForceDataReadingOrder> UpdateMassiveWorkForceDataReadingOrderAsync(DbMassiveWorkForceDataReadingOrder dbMassiveWorkForceDataReadingOrder, CancellationToken cancellationToken)
    {
        return _repoMassiveWorkForceDataReadingOrders.Value.UpdateAsync(dbMassiveWorkForceDataReadingOrder, cancellationToken);
    }

    public virtual string BuildOnDemandExternalId(string internalCompanyId, int counter)
    {
        var safeUserInfo = UnitOfWork.Context.User.Name.SubstringSafe(0, 4).PadLeft(4, '#');
        var externalId = $"{internalCompanyId}{safeUserInfo}{(counter).ToString("0000", CultureInfo.InvariantCulture)}"
                            .ToUpperInvariant();
        return externalId;
    }
}