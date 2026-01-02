using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnDoubleFilter : TrnFilter<double?>
    {
        public TrnDoubleFilter()
        {
        }

        public TrnDoubleFilter(double? value)
            : base(value)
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

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnDoubleArrayFilter : TrnFilter<List<double?>>
    {
        public TrnDoubleArrayFilter()
            : this(null)
        {
        }

        public TrnDoubleArrayFilter(params double?[] values)
            : base(values is not null ? new List<double?>(values) : new List<double?>())
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
            new TrnFilterMode[]
            {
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
                    case TrnFilterMode.Greater:
                    case TrnFilterMode.GreaterOrEqual:
                    case TrnFilterMode.Lesser:
                    case TrnFilterMode.LesserOrEqual:
                        return Value?.Count > 0 && Value.Any(x => x.HasValue);

                    case TrnFilterMode.Null:
                    case TrnFilterMode.NotNull:
                        return true;

                    case TrnFilterMode.Between:
                        {
                            if (FromValue.IsNullOrEmpty() || ToValue.IsNullOrEmpty())
                                return false;

                            int minIndex = Math.Min(FromValue.Count, ToValue.Count);

                            for (int i = 0; i < minIndex; i++)
                                if (FromValue[i].HasValue && ToValue[i].HasValue)
                                    return true;

                            return false;
                        }

                    default:
                        return false;
                }
            }
        }
    }
}