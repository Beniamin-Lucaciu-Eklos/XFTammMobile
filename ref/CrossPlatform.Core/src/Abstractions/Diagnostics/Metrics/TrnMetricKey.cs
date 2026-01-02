using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnMetricKey
    {
        protected TrnMetricKey()
        {
        }

        public TrnMetricKey(string id)
        {
            Id = TrnGuard.ThrowIfNullOrWhitespace(id, nameof(id));

            string[] parts = Id.SafeSplit(TrnMetricsExtensions.KeySeparator);

            Scope = new TrnMetricScopeKey(parts[0], parts[1]);
            Name = TrnGuard.ThrowIfNullOrWhitespace(parts[2], nameof(Name));
            Version = TrnGuard.ThrowIfNullOrWhitespace(parts[3], nameof(Version));
        }

        public TrnMetricKey(TrnMetricScopeKey scope, string name, string version)
        {
            Scope = TrnGuard.ThrowIfNull(scope, nameof(scope));
            Name = TrnGuard.ThrowIfNullOrWhitespace(name, nameof(name));
            Version = TrnGuard.ThrowIfNullOrWhitespace(version, nameof(version));

            Id = string.Join(TrnMetricsExtensions.KeySeparator,
                                Scope,
                                Name.SubstituteMetricKeySeparators(),
                                Version.SubstituteMetricKeySeparators());
        }

        public string Id { get; protected set; }

        public TrnMetricScopeKey Scope { get; protected set; }

        public string Name { get; protected set; }

        public string Version { get; protected set; }

        public static implicit operator string(TrnMetricKey metricKey)
        {
            return metricKey?.Id;
        }

        public static bool operator ==(TrnMetricKey a, TrnMetricKey b)
        {
            if (object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(TrnMetricKey a, TrnMetricKey b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            TrnMetricKey stronglyTypedValue = obj as TrnMetricKey;
            if ((object)stronglyTypedValue is null)
                return false;

            return Equals(stronglyTypedValue);
        }

        public bool Equals(TrnMetricKey metricKey)
        {
            if ((object)metricKey is null)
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

        public override string ToString()
        {
            return Id;
        }
    }
}
