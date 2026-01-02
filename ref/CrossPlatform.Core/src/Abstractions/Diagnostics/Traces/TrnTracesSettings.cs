using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnTracesSettings : ITrnAcquireService<TrnTracesSettings>
    {
        public TrnTracesSettings Acquire(TrnTracesSettings other)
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
            return $"{HostId}{TrnTracesExtensions.KeySeparator}{ServiceName}{TrnTracesExtensions.KeySeparator}{ServiceVersion}";
        }

        public string HostId { get; set; }

        public string ServiceName { get; set; }

        public string ServiceVersion { get; set; }

        public string ServiceNamespace { get; set; }

        public override string ToString()
        {
            return GetId();
        }
    }
}
