using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnMetricScopeKey
    {
        public const string GlobalCompanyId = "Env";
        public const int IdMaxLength = 29;

        protected TrnMetricScopeKey()
        {
        }

        public TrnMetricScopeKey(string id)
        {
            Id = TrnGuard.ThrowIfNullOrWhitespace(id, nameof(id));

            string[] parts = Id.SafeSplit(TrnMetricsExtensions.KeySeparator);

            Name = TrnGuard.ThrowIfNullOrWhitespace(parts[0], nameof(Name));
            Version = TrnGuard.ThrowIfNullOrWhitespace(parts[1], nameof(Version));
        }

        public TrnMetricScopeKey(string name, string version)
        {
            Name = TrnGuard.ThrowIfNullOrWhitespace(name, nameof(name));
            Version = TrnGuard.ThrowIfNullOrWhitespace(version, nameof(version));

            Id = string.Join(TrnMetricsExtensions.KeySeparator, Name.SubstituteMetricKeySeparators(), Version.SubstituteMetricKeySeparators());

            TrnGuard.ThrowIfOutOfRange(Id, nameof(Id), IdMaxLength);
        }

        public string Id { get; protected set; }

        public string Name { get; protected set; }

        public string Version { get; protected set; }

        public static implicit operator string(TrnMetricScopeKey scopeKey)
        {
            return scopeKey?.Id;
        }

        public static bool operator ==(TrnMetricScopeKey a, TrnMetricScopeKey b)
        {
            if (object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(TrnMetricScopeKey a, TrnMetricScopeKey b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            TrnMetricScopeKey stronglyTypedValue = obj as TrnMetricScopeKey;
            if ((object)stronglyTypedValue is null)
                return false;

            return Equals(stronglyTypedValue);
        }

        public bool Equals(TrnMetricScopeKey scopeKey)
        {
            if ((object)scopeKey is null)
                return false;

            if (!scopeKey.Id.Equals(Id))
                return false;

            if (!scopeKey.Name.Equals(Name))
                return false;

            if (!scopeKey.Version.Equals(Version))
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
