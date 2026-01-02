using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnDateTimeOffsetFilter : TrnFilter<DateTimeOffset?>
    {
        public TrnDateTimeOffsetFilter()
        {
        }

        public TrnDateTimeOffsetFilter(DateTimeOffset? value)
            : base(value)
        {
        }

        public TrnDateTimeOffsetFilter(DateTimeOffset? fromValue, DateTimeOffset? toValue)
            : base(fromValue, toValue)
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
            TrnFilterMode.NotEqual,
            TrnFilterMode.Greater,
            TrnFilterMode.GreaterOrEqual,
            TrnFilterMode.Lesser,
            TrnFilterMode.LesserOrEqual,
            TrnFilterMode.Null,
            TrnFilterMode.NotNull,
            TrnFilterMode.Between
        };

        public override bool IsValid
        {
            get
            {
                switch (Mode)
                {
                    case TrnFilterMode.Equal:
                    case TrnFilterMode.NotEqual:
                    case TrnFilterMode.Greater:
                    case TrnFilterMode.GreaterOrEqual:
                    case TrnFilterMode.Lesser:
                    case TrnFilterMode.LesserOrEqual:
                        return Value.HasValue;

                    case TrnFilterMode.Between:
                        return FromValue.HasValue && ToValue.HasValue;

                    case TrnFilterMode.Null:
                    case TrnFilterMode.NotNull:
                        return true;

                    default:
                        return false;
                }
            }
        }
    }
}