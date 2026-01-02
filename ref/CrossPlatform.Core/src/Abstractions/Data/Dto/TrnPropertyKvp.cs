using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [Serializable]
    public class TrnPropertyKvp : TrnKVPair<string, string>
    {
        public TrnPropertyKvp()
            : this(TrnProperty.Invalid, null)
        {
        }

        public TrnPropertyKvp(string property)
            : this(property, null)
        {
        }

        public TrnPropertyKvp(string property, string value)
        : base(property, value)
        {
        }

        public override string ToString()
        {
            return new TrnStringBuilder(Key, Value);
        }
    }

    public static class TrnPropertyExtensions
    {
        public static TrnPropertyKvp ToKvp(this string property)
        {
            return new TrnPropertyKvp(property);
        }

        public static TrnPropertyKvp ToKvp<T>(this string property, T value)
        {
            return new TrnPropertyKvp(property, $"{value}");
        }

        public static TrnPropertyKvp[] ToKvps(this IEnumerable<string> properties)
        {
            return properties?.Select(x => new TrnPropertyKvp(x)).ToArray();
        }
    }

    public class TrnPropertyKvpCollectionBuilder
    {
        private List<TrnPropertyKvp> _values = new List<TrnPropertyKvp>();

        public TrnPropertyKvpCollectionBuilder Add(string property)
        {
            _values.Add(property.ToKvp());
            return this;
        }

        public TrnPropertyKvpCollectionBuilder Add<T>(string property, T value)
        {
            _values.Add(property.ToKvp(value));
            return this;
        }

        public IEnumerable<TrnPropertyKvp> Values => _values;
    }
}