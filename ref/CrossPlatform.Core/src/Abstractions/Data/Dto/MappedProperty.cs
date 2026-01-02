using System;
using System.Linq;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    internal class MappedProperty<T> : MappedProperty
    {
        /// <summary>
        /// MappedProperty
        /// </summary>
        public MappedProperty()
            : base(typeof(T))
        {
        }
    }

    internal class MappedProperty : TrnPropertyInfo
    {
        private Lazy<MappedProperties> _properties;

        /// <summary>
        /// MappedProperty
        /// </summary>
        /// <param name="pi">PropertyInfo pi</param>
        public MappedProperty(PropertyInfo pi)
            : this(pi, null)
        {
        }

        protected MappedProperty(Type type)
            : this(null, type)
        {
        }

        private MappedProperty(PropertyInfo pi, Type type)
        {
            Initialize(pi, type);
        }

        private void Initialize(PropertyInfo pi, Type type)
        {
            if (pi is not null)
            {
                UnderlyingPropertyInfo = pi;
                Attribute = UnderlyingPropertyInfo.GetCustomAttributes(AbstractionsTypeCache.TrnMapAttribute, false).FirstOrDefault() as TrnMapAttribute;
                _properties = new Lazy<MappedProperties>(() => new MappedProperties(UnderlyingPropertyInfo.PropertyType));

                string name = Attribute?.Value ?? pi.Name;
                Initialize(name, null, null, null, null, pi.PropertyType);
            }
            else if (type is not null)
            {
                UnderlyingPropertyInfo = null;
                Attribute = null;
                _properties = new Lazy<MappedProperties>(() => new MappedProperties(type));

                Initialize(null, null, null, null, null, type);
            }
            else
            {
                UnderlyingPropertyInfo = null;
                Attribute = null;
                _properties = new Lazy<MappedProperties>(() => new MappedProperties(typeof(object)));
                Initialize(null, null, null, null, null, null);
            }
        }

        /// <summary>
        /// Properties
        /// </summary>
        public MappedProperties Properties => _properties.Value;

        /// <summary>
        /// IsDto
        /// returns true if UnderlyingPropertyInfo IsDto otherwise false
        /// </summary>
        public bool IsDto => UnderlyingPropertyInfo?.PropertyType.IsDto() ?? false;

        /// <summary>
        /// IsValid
        /// </summary>
        public bool IsValid
        {
            get
            {
                bool isValid = UnderlyingPropertyInfo is not null && Attribute is not null && !Attribute.Value.IsNullOrWhiteSpace();
                return isValid;
            }
        }

        /// <summary>
        /// GetValue
        /// </summary>
        /// <param name="dto">ITrnDto dto</param>
        /// <returns>object</returns>
        public object GetValue(ITrnDto dto)
        {
            object value = dto is not null ? UnderlyingPropertyInfo?.GetValue(dto) : null;
            return value;
        }

        /// <summary>
        /// UnderlyingPropertyInfo
        /// </summary>
        public PropertyInfo UnderlyingPropertyInfo { get; private set; }

        /// <summary>
        /// Attribute
        /// </summary>
        public TrnMapAttribute Attribute { get; private set; }
    }
}