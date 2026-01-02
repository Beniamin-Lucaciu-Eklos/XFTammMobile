using System;
using System.Collections.Generic;
using Terranova.Tamm.Protocols.Abstractions.Dlms.Electric;

namespace Terranova.Tamm.Protocols.Dlms.Electric
{
    public class DlmsEnergyCountersBuilder<T>
        where T : IDlmsEnergyCountersItemData, new()
    {
        private readonly List<T> _items;

        public DlmsEnergyCountersBuilder()
        {
            _items = new List<T>();
        }

        public DlmsEnergyCountersBuilder<T> Add(Action<T> item)
        {
            var newItem = new T();
            item(newItem);
            _items.Add(newItem);

            return this;
        }

        public IReadOnlyList<T> Build() => _items;
    }
}
