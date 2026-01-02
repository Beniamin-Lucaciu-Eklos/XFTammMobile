using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnEnumFilter<T> : TrnFilter<T?>, ITrnEnumFilter
        where T : struct, IConvertible
    {
        public TrnEnumFilter()
        {
        }

        public TrnEnumFilter(T? value)
            : base(value)
        {
        }

        public string GetDbValue()
        {
            var dbValue = Value?.GetDbValue();
            return dbValue;
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
            TrnFilterMode.NotEqual,
            TrnFilterMode.Null,
            TrnFilterMode.NotNull,
        };

        public override bool IsValid
        {
            get
            {
                switch (Mode)
                {
                    case TrnFilterMode.Equal:
                    case TrnFilterMode.NotEqual:
                        return Value.HasValue;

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
    public class TrnEnumArrayFilter<T> : TrnFilter<List<T>>
        where T : struct, IConvertible
    {
        public TrnEnumArrayFilter()
            : this(null)
        {
        }

        public TrnEnumArrayFilter(params T[] values)
            : base(values is not null ? new List<T>(values) : new List<T>())
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
            TrnFilterMode.NotEqual,
        };

        public override bool IsValid
        {
            get
            {
                switch (Mode)
                {
                    case TrnFilterMode.Equal:
                    case TrnFilterMode.NotEqual:
                        return Value?.Count > 0;

                    default:
                        return false;
                }
            }
        }
    }
}