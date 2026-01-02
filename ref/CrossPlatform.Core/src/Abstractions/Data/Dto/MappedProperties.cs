using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    internal class MappedProperties : IEnumerable<MappedProperty>
    {
        private readonly List<MappedProperty> _mappedProperties;
        protected readonly Type _type;

        /// <summary>
        /// MappedProperties
        /// </summary>
        /// <param name="type">Type type</param>
        public MappedProperties(Type type)
        {
            _type = type;
            _mappedProperties = new List<MappedProperty>
            (
                _type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                        .Select(pi => new MappedProperty(pi))
                        .Where(x => x.IsValid)
            );
        }

        /// <summary>
        /// FindByName
        /// </summary>
        /// <param name="name">string name</param>
        /// <returns>MappedProperty</returns>
        public MappedProperty FindByName(string name)
        {
            var mp = _mappedProperties.FirstOrDefault(x => x.Name.SafeEqualsIgnoreCase(name));
            return mp;
        }

        /// <summary>
        /// GetEnumerator
        /// Returns an enumerator that iterates through the System.Collections.Generic.List MappedProperty
        /// </summary>
        /// <returns>A System.Collections.Generic.List MappedProperty .Enumerator for the System.Collections.Generic.List MappedProperty.</returns>
        public IEnumerator<MappedProperty> GetEnumerator()
        {
            return _mappedProperties.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _mappedProperties.GetEnumerator();
        }
    }

    internal class MappedProperties<T> : MappedProperties
    {
        /// <summary>
        /// MappedProperties
        /// </summary>
        public MappedProperties()
            : base(typeof(T))
        {
        }
    }
}