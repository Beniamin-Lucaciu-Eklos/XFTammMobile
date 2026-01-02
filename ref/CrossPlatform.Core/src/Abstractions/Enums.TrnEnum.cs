using System;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnEnum : ITrnDto
    {
    }

    [DataContract]
    public class TrnEnum<T> : ITrnEnum
        where T : struct, IConvertible
    {
        [DataMember]
        [TrnMap(TrnProperty.Value)]
        public T? Value { get; private set; }

        [DataMember]
        [TrnMap(TrnProperty.Description)]
        public string Description { get; private set; }

        internal TrnEnum()
        {
        }

        internal TrnEnum(T? value)
            : this(value, value?.ToString())
        {
        }

        internal TrnEnum(T? value, string description)
        {
            Value = value;
            Description = description;
        }

        public static implicit operator T?(TrnEnum<T> te)
        {
            return te?.Value;
        }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .AddIf(!Description.IsNullOrEmpty(),
                        () => Description,
                        () => Value.IfNotNull(x => x.ToString(), () => base.ToString()));
        }
    }
}