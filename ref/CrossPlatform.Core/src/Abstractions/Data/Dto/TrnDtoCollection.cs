using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [DataContract]
    public class TrnDtoCollection : List<TrnDto>
    {
        private readonly List<TrnPropertyInfo> _properties;
        private readonly DtoDescriptor _descriptor;
        private readonly TrnDtoSettings _dtoSettings;

        public TrnDtoCollection()
            : this(TrnDtoSettings.Default)
        {
        }

        public TrnDtoCollection(TrnDtoSettings dtoSettings)
            : this(new List<TrnDto>(), new List<TrnPropertyInfo>(), dtoSettings, null)
        {
        }

        public TrnDtoCollection(IEnumerable<dynamic> items, TrnDtoSettings dtoSettings)
        {
            _dtoSettings = dtoSettings;

            if (items is not null && items.Count() > 0)
            {
                foreach (var item in items)
                {
                    IDictionary<string, object> dict = (IDictionary<string, object>)item;
                    Add(new TrnDto(dict, _dtoSettings));
                }
                _properties = new List<TrnPropertyInfo>(GetAllPropertiesFromDynamic(items));
            }
            else
                _properties = new List<TrnPropertyInfo>();
        }

        internal TrnDtoCollection(IEnumerable<TrnPropertyInfo> properties, TrnDtoSettings dtoSettings, DtoDescriptor descriptor)
            : this(null, properties, dtoSettings, descriptor)
        {
        }

        private TrnDtoCollection(IEnumerable<TrnDto> items, IEnumerable<TrnPropertyInfo> properties,
                                    TrnDtoSettings dtoSettings, DtoDescriptor descriptor)
        {
            _dtoSettings = dtoSettings;

            if (items is not null)
                AddRange(items);

            if (descriptor is not null)
            {
                if (properties is not null)
                    _properties = new List<TrnPropertyInfo>(GetOrderedMappedProperties(properties, descriptor));
                else
                    _properties = new List<TrnPropertyInfo>(GetAllMappedProperties(descriptor));
            }
            else
            {
                _properties = new List<TrnPropertyInfo>(properties ?? new List<TrnPropertyInfo>());
            }

            _descriptor = descriptor;
        }

        private static IEnumerable<TrnPropertyInfo> GetAllPropertiesFromDynamic(IEnumerable<dynamic> items)
        {
            List<TrnPropertyInfo> properties = new List<TrnPropertyInfo>();

            if (items is not null && items.Count() > 0)
            {
                var item = items.First();
                foreach (var kvp in (IDictionary<string, object>)item)
                {
                    var itemWithNonNullValue = items.FirstOrDefault(x => ((IDictionary<string, object>)x)[kvp.Key] is not null);

                    if (itemWithNonNullValue is not null)
                        properties.Add(new TrnPropertyInfo(kvp.Key, (((IDictionary<string, object>)itemWithNonNullValue)[kvp.Key].GetType())));
                    else
                        properties.Add(new TrnPropertyInfo(kvp.Key));
                }
            }

            return properties;
        }

        private static IEnumerable<MappedProperty> GetOrderedMappedProperties(IEnumerable<TrnPropertyInfo> properties,
                                                                                DtoDescriptor descriptor)
        {
            List<MappedProperty> mappedProperties = new List<MappedProperty>();

            var allRootProperties = descriptor.GetAllRootPropertiesInTree();

            foreach (var property in properties)
            {
                var mp = allRootProperties.Find(x => x.PathName.SafeEqualsIgnoreCase(property.PathName));

                if (mp is not null)
                {
                    mappedProperties.Add(mp);
                    allRootProperties.Remove(mp);
                }
                else
                {
                    var child = descriptor.FindChildInTree(property.PathName);
                    if (child is not null)
                    {
                        var childKnownProperties = allRootProperties.FindAll(x => x.PathName.StartsWith(property.PathName, StringComparison.OrdinalIgnoreCase));
                        foreach (var childKnownProperty in childKnownProperties)
                        {
                            mappedProperties.Add(childKnownProperty);
                            allRootProperties.Remove(childKnownProperty);
                        }
                    }
                }
            }

            foreach (var remainingProperty in allRootProperties)
            {
                mappedProperties.Add(remainingProperty);
            }

            return mappedProperties;
        }

        private static IEnumerable<MappedProperty> GetAllMappedProperties(DtoDescriptor descriptor)
        {
            List<MappedProperty> mappedProperties = descriptor.GetAllRootPropertiesInTree();
            return mappedProperties;
        }

        public void RemoveLast()
        {
            if (Count > 0)
                RemoveAt(Count - 1);
        }

        public void RemoveLastItems(int count)
        {
            if (count > 0 && Count > 0)
            {
                if (count > Count)
                    count = Count;

                int index = Count - count;

                RemoveRange(index, count);
            }
        }

        public TrnPropertyInfo GetPropertyWithPathName(string pathName)
        {
            var property = _properties.First(x => x.PathName.SafeEqualsIgnoreCase(pathName));
            return property;
        }

        public KeyValuePair<string, object> GetMemberByPathName(TrnDto apiDto, string pathName)
        {
            var property = GetPropertyWithPathName(pathName);
            var apiDtoProperty = apiDto.FirstOrDefault(x => x.Key.SafeEqualsIgnoreCase(property?.UniqueName));
            return apiDtoProperty;
        }

        public IEnumerable<TrnDtoCollection> Partition(int size)
        {
            var elements = new List<TrnDtoCollection>();

            var partitions = EnumerableExtensions.Partition(this, size);

            foreach (var partition in partitions)
            {
                var element = new TrnDtoCollection(partition, _properties, _dtoSettings, _descriptor);
                elements.Add(element);
            }

            return elements;
        }

        public IEnumerable<TrnPropertyInfo> Properties => _properties;

        public T ConvertTo<T>()
        {
            var json = this.SerializeAsJson(TrnJsonSettings.Legacy);
            T entity = json.DeserializeJson<T>(TrnJsonSettings.Legacy);
            return entity;
        }
    }
}