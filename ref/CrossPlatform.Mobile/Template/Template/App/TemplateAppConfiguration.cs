using System;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplateAppConfiguration : ITrnAppConfiguration
    {
        string WfmId { get; set; }
        string WebServerAddress { get; set; }

        string EipMode { get; set; }

        DateTime? LastSynchronizationTimestamp { get; set; }
        bool OfflineForced { get; set; }
        string OpticalProbePort { get; set; }

        int AppActivityLastCounter { get; set; }

        bool HasLicenseManagement { get; set; }
        bool HasUserProfileManagement { get; set; }

        TimeSpan WebApiLoginTimeout { get; }
        TimeSpan WebApiTimeout { get; set; }

        string HandHeldId { get; set; }
    }

    public class TemplateAppConfiguration : ITemplateAppConfiguration
    {
        public string WfmId { get; set; }

        public ITrnAppVersion Version { get; } = new TrnAppVersion();

        public string DatabaseVersion { get; set; }

        public DateTime? LastSynchronizationTimestamp { get; set; }

        public string WebServerAddress { get; set; }

        public string EipMode { get; set; }

        public bool OfflineForced { get; set; }

        public string OpticalProbePort { get; set; }

        public int AppActivityLastCounter { get; set; }

        public TimeSpan WebApiLoginTimeout { get; set; }

        public TimeSpan WebApiTimeout { get; set; }

        public bool HasLicenseManagement { get; set; }

        public bool HasUserProfileManagement { get; set; }

        public string HandHeldId { get; set; }
    }
}
