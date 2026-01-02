using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.Template.Data;
using Terranova.CrossPlatform.Mobile.Template.Model;

namespace Terranova.CrossPlatform.Mobile.Template.Services.Db
{
    public static class AppSettingsMappingHelper
    {
        private static readonly Lazy<AppSettingsToConfigurationMap> _appSettingsToConfigurationMap =
            new Lazy<AppSettingsToConfigurationMap>(() => new AppSettingsToConfigurationMap());

        private static readonly Lazy<ConfigurationToAppSettingsMap> _configurationToAppSettingsMap =
            new Lazy<ConfigurationToAppSettingsMap>(() => new ConfigurationToAppSettingsMap());

        public static List<DbAppSetting> MapConfigurationData(ITemplateAppConfiguration configurationData)
        {
            var items = _configurationToAppSettingsMap.Value.Values.Select(function => function(configurationData)).ToList();
            return items;
        }

        public static void FillConfigurationData(ITemplateAppConfiguration configuration, IEnumerable<DbAppSetting> settings)
        {
            settings.Each(setting =>
            {
                if (_appSettingsToConfigurationMap.Value.TryGetValue(setting.Id, out Action<ITemplateAppConfiguration, DbAppSetting> action))
                {
                    action(configuration, setting);
                }
            });
        }

     

        private class AppSettingsToConfigurationMap : TrnMapActions<string, ITemplateAppConfiguration, DbAppSetting>
        {
            protected override IDictionary<string, Action<ITemplateAppConfiguration, DbAppSetting>> GetActions()
            {
                return new Dictionary<string, Action<ITemplateAppConfiguration, DbAppSetting>>()
                {
                    [DbAppSettingKind.DatabaseVersion] = (c, s) => c.DatabaseVersion = s.Value.IfNullOrWhiteSpace(() => "0"),

                    [DbAppSettingKind.WebServerAddress] = (c, s) => c.WebServerAddress = s.Value,

                    [DbAppSettingKind.LastSynchronization] = (c, s) => c.LastSynchronizationTimestamp = s.Value.TryUnPackDateTimeyyyyMMddHHmm(),
                };
            }
        }

        private class ConfigurationToAppSettingsMap : TrnMapFunctions<string, ITemplateAppConfiguration, DbAppSetting>
        {
            protected override IDictionary<string, Func<ITemplateAppConfiguration, DbAppSetting>> GetFunctions()
            {
                var items = new Dictionary<string, Func<ITemplateAppConfiguration, DbAppSetting>>();

                void addItem(string kind, Func<ITemplateAppConfiguration, string> value) =>
                   items.Add(kind, configuration => new DbAppSetting(kind, value(configuration)));

                addItem(DbAppSettingKind.DatabaseVersion, c => c.DatabaseVersion);

                addItem(DbAppSettingKind.WebServerAddress, c => c.WebServerAddress);

                addItem(DbAppSettingKind.LastSynchronization, c => c.LastSynchronizationTimestamp.ToString());

                

                return items;
            }
        }

        private static string ActivityCounterToString(int value)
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
