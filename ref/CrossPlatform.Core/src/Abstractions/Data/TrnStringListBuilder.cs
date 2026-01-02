using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnStringListBuilder
    {
        private List<string> _values = new List<string>();

        public TrnStringListBuilder Add(string value)
        {
            _values.Add(value);
            return this;
        }

        public TrnStringListBuilder Add(IEnumerable<string> values)
        {
            _values.AddRange(values);
            return this;
        }

        public IEnumerable<string> Values => _values;
    }
}