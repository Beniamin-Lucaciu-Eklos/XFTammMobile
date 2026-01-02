using System;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public enum TrnDtoMarkerTarget
    {
        Core = 0,
        MdmPlugin = 1,
        TpsPlugin = 2,
        SfPlugin = 3,
        Layout = 4,
        Qtec = 5,
        Tscg = 6,
        Mcdm = 7,
    }

    public enum TrnDtoMarkerKind
    {
        Class = 0,
        Interface = 1
    }

    public sealed class TrnDtoMarkerAttribute : Attribute
    {
        /// <summary>
        /// TrnDtoMarkerAttribute
        /// </summary>
        /// <param name="target">TrnDtoMarkerTarget target</param>
        /// <param name="kind">TrnDtoMarkerKind kind</param>
        public TrnDtoMarkerAttribute(TrnDtoMarkerTarget target, TrnDtoMarkerKind kind)
            : this(target, kind, null)
        {
        }

        /// <summary>
        /// TrnDtoMarkerAttribute
        /// </summary>
        /// <param name="target">TrnDtoMarkerTarget target</param>
        /// <param name="kind">TrnDtoMarkerKind kind</param>
        /// <param name="alias">string alias</param>
        public TrnDtoMarkerAttribute(TrnDtoMarkerTarget target, TrnDtoMarkerKind kind, string alias)
        {
            Target = target;
            Kind = kind;
            Alias = alias;
        }

        /// <summary>
        /// Target
        /// </summary>
        public TrnDtoMarkerTarget Target { get; private set; }

        /// <summary>
        /// Kind
        /// </summary>
        public TrnDtoMarkerKind Kind { get; private set; }

        /// <summary>
        /// Alias
        /// </summary>
        public string Alias { get; private set; }

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>Alias:{AliasValue}|Target:{TargetValue}</returns>
        public override string ToString()
        {
            return new TrnStringBuilder(Alias).Add(Target);
        }
    }
}
