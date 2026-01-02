using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using static System.FormattableString;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [DataContract]
    public abstract class TrnFilter<T> : ITrnFilter
    {
        protected TrnFilter()
            : this(default(T))
        {
        }

        protected TrnFilter(T value)
        {
            Value = value;
            Mode = TrnFilterMode.Equal;
        }

        protected TrnFilter(T fromValue, T toValue)
        {
            FromValue = fromValue;
            ToValue = toValue;
            Mode = TrnFilterMode.Between;
        }

        [IgnoreDataMember]
        public abstract IEnumerable<TrnFilterMode> SupportedModes { get; }

        [IgnoreDataMember]
        public abstract bool IsValid { get; }

        public virtual void Validate(TrnFilterMode allowedAndDefaultMode)
        {
            Validate(allowedAndDefaultMode.EnvelopInArray(), allowedAndDefaultMode);
        }

        public virtual void Validate(IEnumerable<TrnFilterMode> allowedModes, TrnFilterMode defaultMode)
        {
            if (Mode == TrnFilterMode.Undefined)
            {
                if (!SupportedModes.Contains(defaultMode))
                    throw new InvalidOperationException($"Default Mode {defaultMode} is not supported");

                Mode = defaultMode;
            }

            if (!allowedModes.Contains(Mode))
            {
                Mode = TrnFilterMode.Undefined;
            }
        }

        [DataMember]
        public T Value { get; set; }

        [DataMember]
        public T FromValue { get; set; }

        [DataMember]
        public T ToValue { get; set; }

        [DataMember]
        public TrnFilterMode Mode { get; set; }

        [IgnoreDataMember]
        public string Text { get; set; }

        public string ToString(string propertyName)
        {
            return $"{propertyName}{TrnSeparators.ValuesSeparator}{ToString()}";
        }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(Text)
                .Add(Mode)
                .AddIf(Mode == TrnFilterMode.Between,
                        () => Invariant($"{FromValue}{TrnSeparators.RangeValuesSeparator}{ToValue}"),
                        () => Value);
        }
    }
}