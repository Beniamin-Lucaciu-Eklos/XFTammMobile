using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmMetricKey : TrnMetricKey
    {
        public MdmMetricKey(string id)
        {
            Id = TrnGuard.ThrowIfNullOrWhitespace(id, nameof(id));

            string[] parts = Id.SafeSplit(TrnMetricsExtensions.KeySeparator);

            Scope = new MdmMetricScopeKey(parts[0], parts[1]);
            Name = TrnGuard.ThrowIfNullOrWhitespace(parts[2], nameof(Name));
            Version = TrnGuard.ThrowIfNullOrWhitespace(parts[3], nameof(Version));
        }

        public MdmMetricKey(MdmMetricScopeKey scope, string name, string version)
        {
            Scope = TrnGuard.ThrowIfNull(scope, nameof(scope));
            Name = TrnGuard.ThrowIfNullOrWhitespace(name, nameof(name));
            Version = TrnGuard.ThrowIfNullOrWhitespace(version, nameof(version));

            Id = string.Join(TrnMetricsExtensions.KeySeparator,
                                Scope,
                                Name.SubstituteMetricKeySeparators(),
                                Version.SubstituteMetricKeySeparators());
        }

        public new MdmMetricScopeKey Scope { get => (MdmMetricScopeKey)base.Scope; protected set => base.Scope = value; }

        public static implicit operator string(MdmMetricKey metricKey)
        {
            return metricKey?.Id;
        }

        public static bool operator ==(MdmMetricKey a, MdmMetricKey b)
        {
            if (object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(MdmMetricKey a, MdmMetricKey b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            MdmMetricKey stronglyTypedValue = obj as MdmMetricKey;
            if ((object)stronglyTypedValue == null)
                return false;

            return Equals(stronglyTypedValue);
        }

        public bool Equals(MdmMetricKey metricKey)
        {
            if ((object)metricKey == null)
                return false;

            if (!metricKey.Scope.Equals(Scope))
                return false;

            if (!metricKey.Name.Equals(Name))
                return false;

            if (!metricKey.Version.Equals(Version))
                return false;

            return true;
        }

        public override int GetHashCode()
        {
            return Id?.GetHashCode() ?? 0;
        }
    }
}
