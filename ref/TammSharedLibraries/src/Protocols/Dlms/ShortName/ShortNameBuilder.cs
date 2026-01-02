using System;
using System.Collections.Generic;
using Terranova.Tamm.Protocols.Abstractions.Dlms.ShortName;

namespace Terranova.Tamm.Protocols.Dlms.ShortName
{
    public class DlmsShortNameBuilder<T>
        where T : IDlmsShortNameItemData, new()
    {
        private readonly List<T> _items;

        public DlmsShortNameBuilder()
        {
            _items = new List<T>();
        }

        public DlmsShortNameBuilder<T> Add(Action<T> item)
        {
            var newItem = new T();
            item(newItem);
            _items.Add(newItem);

            return this;
        }

        public IReadOnlyList<T> Build() => _items;
    }
}
