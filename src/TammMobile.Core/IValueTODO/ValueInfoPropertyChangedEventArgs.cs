using System;
using System.ComponentModel;
using System.Linq.Expressions;

namespace TammMobile.Core
{
    public class ValueInfoPropertyChangedEventArgs : PropertyChangedEventArgs
    {
        public static ValueInfoPropertyChangedEventArgs Create(string propertyName)
        {
            return new ValueInfoPropertyChangedEventArgs(propertyName);
        }

        public static ValueInfoPropertyChangedEventArgs Create<TProperty>(Expression<Func<TProperty, Object>> property)
        {
            return new ValueInfoPropertyChangedEventArgs(property.GetPropertyName());
        }

        public static ValueInfoPropertyChangedEventArgs Create<TProperty>(Expression<Func<TProperty, Object>> property, bool needsValidation)
        {
            return new ValueInfoPropertyChangedEventArgs(property.GetPropertyName(), needsValidation);
        }

        public ValueInfoPropertyChangedEventArgs(string propertyName)
            : base(propertyName)
        {
        }

        public ValueInfoPropertyChangedEventArgs(string propertyName, bool needsValidation)
            : base(propertyName)
        {
            NeedsValidation = needsValidation;
        }

        public bool NeedsValidation { get; set; }
    }
}
