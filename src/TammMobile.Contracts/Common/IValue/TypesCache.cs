using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TammMobile.Common.IValue
{
    public class TypesCache
    {
        private const BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;

        private IDictionary<Type, IDictionary<string, PropertyInfo>> _cache = new ConcurrentDictionary<Type, IDictionary<string, PropertyInfo>>();

        private IDictionary<string, PropertyInfo> StorePropertyInfo(Type type)
        {
            var propInfos = new ConcurrentDictionary<string, PropertyInfo>();

            foreach (PropertyInfo pi in type.GetProperties(bindingFlags).Where(p => p.DeclaringType == type))
            {
                propInfos[pi.Name] = pi;
            }

            if (type.BaseType == null)
                return propInfos;

            foreach (var prop in GetPropertyInfo(type.BaseType).Values)
            {
                propInfos[prop.Name] = prop;
            }

            return propInfos;
        }

        public IDictionary<string, PropertyInfo> GetPropertyInfo(Type type)
        {
            IDictionary<string, PropertyInfo> propInfos;

            if (!_cache.TryGetValue(type, out propInfos))
            {
                propInfos = StorePropertyInfo(type);
                _cache[type] = propInfos;
            }

            return propInfos;
        }
    }
}
