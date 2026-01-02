using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnIntFilter : TrnFilter<int?>
    {
        public TrnIntFilter()
        {
        }

        public TrnIntFilter(int? value)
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
    public class TrnIntArrayFilter : TrnFilter<List<int?>>
    {
        public TrnIntArrayFilter()
            : this(null)
        {
        }

        public TrnIntArrayFilter(params int?[] values)
            : base(values is not null ? new List<int?>(values) : new List<int?>())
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
                        return Value?.Count > 0 && Value.Any(x => x.HasValue);

                    case TrnFilterMode.Null:
                    case TrnFilterMode.NotNull:
                        return true;

                    case TrnFilterMode.Between:
                        {
                            if(FromValue.IsNullOrEmpty() || ToValue.IsNullOrEmpty())
                                return false;

                            int minIndex = Math.Min(FromValue.Count, ToValue.Count);

                            for(int i = 0; i < minIndex; i++)
                                if(FromValue[i].HasValue && ToValue[i].HasValue)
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