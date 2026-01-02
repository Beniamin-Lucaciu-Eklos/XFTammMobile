using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnMetricsSettings : ITrnAcquireService<TrnMetricsSettings>
    {
        public TrnMetricsSettings()
        {
            ExportSettings = new TrnMetricsExportSettings();
        }

        public TrnMetricsSettings Acquire(TrnMetricsSettings other)
        {
            if (other is not null && other != this)
            {
                HostId = other.HostId;
                ServiceName = other.ServiceName;
                ServiceVersion = other.ServiceVersion;
                ServiceNamespace = other.ServiceNamespace;
            }

            return this;
        }

        public string GetId()
        {
            return $"{HostId}{TrnMetricsExtensions.KeySeparator}{ServiceName}{TrnMetricsExtensions.KeySeparator}{ServiceVersion}";
        }

        public string HostId { get; set; }

        public string ServiceName { get; set; }

        public string ServiceVersion { get; set; }

        public string ServiceNamespace { get; set; }

        public TrnMetricsExportSettings ExportSettings { get; set; }

        public override string ToString()
        {
            return GetId();
        }
    }
}
