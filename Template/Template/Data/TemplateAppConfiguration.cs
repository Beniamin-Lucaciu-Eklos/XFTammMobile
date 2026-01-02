using System;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{
    public interface ITemplateAppConfiguration : ITrnMobileAppConfiguration
    {
        string WebServerAddress { get; set; }
        DateTime? LastSynchronizationTimestamp { get; set; }
        TimeSpan WebApiLoginTimeout { get; }
        TimeSpan WebApiTimeout { get; set; }
    }

    public class TemplateAppConfiguration : ITemplateAppConfiguration
    {
        public ITrnAppVersion Version { get; protected set; }

        public DateTime? LastSynchronizationTimestamp { get; set; }

        public string WebServerAddress { get; set; }


        public TimeSpan WebApiLoginTimeout { get; set; }

        public TimeSpan WebApiTimeout { get; set; }


        public ITrnMobileAppStorageInfo StorageInfo { get; protected set; }

        ITrnAppStorageInfo ITrnAppConfiguration.StorageInfo => StorageInfo;

        public string DatabaseName { get; set; }

        public string DatabaseVersion { get; set; }

        public string LanguageTag { get; protected set; }

        public bool LogTraceEnabled { get; protected set; }

        public string Name { get; set; }
    }
}
