using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnHealthSettings : ITrnAcquireService<TrnHealthSettings>
    {
        public TrnHealthSettings Acquire(TrnHealthSettings other)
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
            return $"{HostId}{TrnHealthExtensions.KeySeparator}{ServiceName}{TrnHealthExtensions.KeySeparator}{ServiceVersion}";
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
