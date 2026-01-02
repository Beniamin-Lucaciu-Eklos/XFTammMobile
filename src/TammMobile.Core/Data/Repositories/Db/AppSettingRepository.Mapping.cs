using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TammMobile.Core.App;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;

namespace TammMobile.Core.Data
{
    public static class AppSettingsMappingHelper
    {
        private static readonly Lazy<AppSettingsToConfigurationMap> _appSettingsToConfigurationMap =
            new Lazy<AppSettingsToConfigurationMap>(() => new AppSettingsToConfigurationMap());

        private static readonly Lazy<ConfigurationToAppSettingsMap> _configurationToAppSettingsMap =
            new Lazy<ConfigurationToAppSettingsMap>(() => new ConfigurationToAppSettingsMap());

        public static List<DbAppSetting> MapSettingsData(TMAppOptions settings)
        {
            var items = _configurationToAppSettingsMap.Value.Values.Select(function => function(settings)).ToList();
            return items;
        }

        public static void FillSettingsData(TMAppOptions settings, params DbAppSetting[] dbSettings)
        {
            dbSettings.Each(setting =>
            {
                if (_appSettingsToConfigurationMap.Value.TryGetValue(setting.Id, out Action<TMAppOptions, DbAppSetting> action))
                {
                    action(settings, setting);
                }
            });
        }

        public static List<DbAppSetting> MapLicenseAppSettings(TammMobileLicenseV1 item)
        {
            var items = new List<DbAppSetting>();
            items.Add(new DbAppSetting(DbAppSettingKind.LicenseStatus, item?.Status?.Value?.ValueToString()));
            items.Add(new DbAppSetting(DbAppSettingKind.LicenseExpirationDate, item?.ExpirationDate?.PackDateTimeyyyyMMddHHmm()));
            items.Add(new DbAppSetting(DbAppSettingKind.ActivationKey, item?.ActivationKey?.ToHexString()));
            items.Add(new DbAppSetting(DbAppSettingKind.HandHeldId, item?.HandHeldId));

            return items;
        }

        private class AppSettingsToConfigurationMap : TrnMapActions<string, TMAppOptions, DbAppSetting>
        {
            protected override IDictionary<string, Action<TMAppOptions, DbAppSetting>> GetActions()
            {
                return new Dictionary<string, Action<TMAppOptions, DbAppSetting>>()
                {
                    [DbAppSettingKind.DatabaseVersion] = (c, s) => c.DatabaseVersion = s.Value.IfNullOrWhiteSpace(() => "0"),

                    [DbAppSettingKind.WebServerAddress] = (c, s) => c.WebServerAddress = s.Value,

                    [DbAppSettingKind.SerializedCommDevice] = (c, s) => c.SerializedCommDevice = s.Value,

                    [DbAppSettingKind.WfmId] = (c, s) => c.WfmId = s.Value,

                    [DbAppSettingKind.LastSynchronization] = (c, s) => c.LastSynchronizationTimestamp = s.Value.TryUnPackDateTimeyyyyMMddHHmm(),

                    [DbAppSettingKind.EipMode] = (c, s) => c.EipMode = s.Value,

                    [DbAppSettingKind.OfflineForced] = (c, s) => c.OfflineForced = s.Value.TryParseAsBoolean() ?? false,

                    [DbAppSettingKind.AppActivityCounter] = (c, s) => c.AppActivityLastCounter = TryParseActivityCounter(s.Value) ?? 0,

                    [DbAppSettingKind.HandHeldId] = (c, s) => c.HandHeldId = s.Value,

                    [DbAppSettingKind.LastLoggedInUserName] = (c, s) => c.LastLoggedInUserName = s.Value,

                    [DbAppSettingKind.LastLoggedInCompanyId] = (c, s) => c.LastLoggedInCompanyId = s.Value
                };
            }
        }

        private class ConfigurationToAppSettingsMap : TrnMapFunctions<string, TMAppOptions, DbAppSetting>
        {
            protected override IDictionary<string, Func<TMAppOptions, DbAppSetting>> GetFunctions()
            {
                var items = new Dictionary<string, Func<TMAppOptions, DbAppSetting>>();

                void addItem(string kind, Func<TMAppOptions, string> value) =>
                   items.Add(kind, configuration => new DbAppSetting(kind, value(configuration)));

                addItem(DbAppSettingKind.DatabaseVersion, c => c.DatabaseVersion);

                addItem(DbAppSettingKind.WebServerAddress, c => c.WebServerAddress);

                addItem(DbAppSettingKind.EipMode, c => c.EipMode);

                addItem(DbAppSettingKind.SerializedCommDevice, c => c.SerializedCommDevice);

                addItem(DbAppSettingKind.WfmId, c => c.WfmId);

                addItem(DbAppSettingKind.OfflineForced, c => c.OfflineForced.ToString(CultureInfo.InvariantCulture));

                addItem(DbAppSettingKind.AppActivityCounter, c => ActivityCounterToString(c.AppActivityLastCounter));

                addItem(DbAppSettingKind.HandHeldId, c => c.HandHeldId);

                addItem(DbAppSettingKind.LastLoggedInCompanyId, c => c.LastLoggedInCompanyId);

                return items;
            }
        }

        public static string ActivityCounterToString(int value)
        {
            return value.ToString("X", CultureInfo.InvariantCulture);
        }

        private static int? TryParseActivityCounter(string hexaDecimalValue)
        {
            int.TryParse(hexaDecimalValue, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int activityCounter);
            return activityCounter;
        }
    }
}