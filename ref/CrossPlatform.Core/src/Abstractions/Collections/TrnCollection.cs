using System.Collections;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnCollection<T> : IEnumerable<T>
    {
        protected readonly HashSet<T> _underlyingItems = new HashSet<T>();

        /// <summary>
        /// TrnCollection
        /// </summary>
        /// <param name="items">array items of T</param>
        public TrnCollection(params T[] items)
        {
            items?.Each(x => _underlyingItems.Add(x));
        }

        /// <summary>
        /// Returns an enumerator that iterates through a System.Collections.Generic.HashSet
        /// object.
        /// </summary>
        /// <returns>System.Collections.Generic.HashSet.Enumerator object for the System.Collections.Generic.HashSet</returns>
        public IEnumerator<T> GetEnumerator()
        {
            return _underlyingItems.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _underlyingItems.GetEnumerator();
        }
    }
}
