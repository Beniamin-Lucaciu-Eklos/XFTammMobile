using System;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class TrnMapAttribute : Attribute
    {
        /// <summary>
        /// TrnMapAttribute
        /// </summary>
        /// <param name="value">string value</param>
        public TrnMapAttribute(string value)
        {
            Value = value;
        }

        /// <summary>
        /// Value
        /// </summary>
        public string Value { get; private set; }

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>TrnMapAttribute|Value:{Value}</returns>
        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Value), Value);
        }
    }
}
