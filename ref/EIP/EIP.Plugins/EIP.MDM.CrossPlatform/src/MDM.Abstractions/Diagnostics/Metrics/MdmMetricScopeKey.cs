using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmMetricScopeKey : TrnMetricScopeKey
    {
        public MdmMetricScopeKey(string id)
            : base(id)
        {
        }

        public MdmMetricScopeKey(string name, string version)
            : base(name, version)
        {
        }

        public static implicit operator string(MdmMetricScopeKey scopeKey)
        {
            return scopeKey?.Id;
        }

        public static bool operator ==(MdmMetricScopeKey a, MdmMetricScopeKey b)
        {
            if (object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(MdmMetricScopeKey a, MdmMetricScopeKey b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            MdmMetricScopeKey stronglyTypedValue = obj as MdmMetricScopeKey;
            if ((object)stronglyTypedValue == null)
                return false;

            return Equals(stronglyTypedValue);
        }

        public bool Equals(MdmMetricScopeKey scopeKey)
        {
            if ((object)scopeKey == null)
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
