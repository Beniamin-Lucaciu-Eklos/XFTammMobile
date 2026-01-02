using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnEnumCollection<T> : List<TrnEnum<T>> where T : struct, IConvertible
    {
        public TrnEnumCollection()
        {
        }

        public TrnEnumCollection(IEnumerable<TrnEnum<T>> collection)
            : base(collection)
        {
        }

        public TrnEnumCollection(ITrnContext context, params T[] items)
        {
            if (items is not null)
            {
                AddRange(items.Select(item => item.Wrap(context)));
            }
        }

        public bool Contains(T item)
        {
            return this.Any(x => x?.Value?.Equals(item) ?? false);
        }
    }
}
