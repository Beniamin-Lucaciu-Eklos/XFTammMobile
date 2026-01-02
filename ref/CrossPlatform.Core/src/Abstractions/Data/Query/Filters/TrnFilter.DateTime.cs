using System;
using System.Collections.Generic;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnDateTimeFilter : TrnFilter<DateTime?>
    {
        public TrnDateTimeFilter()
        {
        }

        public TrnDateTimeFilter(DateTime? value)
            : base(value)
        {
        }

        public TrnDateTimeFilter(DateTime? value, StringDateMode stringDateMode)
            : base(value)
        {
            StringDateMode = stringDateMode;
        }

        public TrnDateTimeFilter(DateTime? fromValue, DateTime? toValue)
            : base(fromValue, toValue)
        {
        }

        public TrnDateTimeFilter(DateTime? fromValue, DateTime? toValue, StringDateMode stringDateMode)
            : base(fromValue, toValue)
        {
            StringDateMode = stringDateMode;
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

        public StringDateMode StringDateMode { get; set; }
    }
}