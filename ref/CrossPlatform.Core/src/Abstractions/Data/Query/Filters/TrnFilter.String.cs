using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnStringFilter : TrnFilter<string>
    {
        public TrnStringFilter()
        {
        }

        public TrnStringFilter(string value)
            : base(value)
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
            TrnFilterMode.NotEqual,
            TrnFilterMode.Null,
            TrnFilterMode.NotNull,
            TrnFilterMode.Like,
            TrnFilterMode.StartsWith,
            TrnFilterMode.EndsWith
        };

        public override bool IsValid
        {
            get
            {
                switch (Mode)
                {
                    case TrnFilterMode.Equal:
                    case TrnFilterMode.NotEqual:
                    case TrnFilterMode.Like:
                    case TrnFilterMode.StartsWith:
                    case TrnFilterMode.EndsWith:
                        return !Value.IsNullOrWhiteSpace();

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
    public class TrnStringArrayFilter : TrnFilter<List<string>>
    {
        public TrnStringArrayFilter()
            : this(null)
        {
        }

        public TrnStringArrayFilter(params string[] values)
            : base(values is not null ? new List<string>(values) : new List<string>())
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
            TrnFilterMode.NotEqual,
            TrnFilterMode.Like,
            TrnFilterMode.StartsWith,
            TrnFilterMode.EndsWith
        };

        public override bool IsValid
        {
            get
            {
                switch (Mode)
                {
                    case TrnFilterMode.Equal:
                    case TrnFilterMode.NotEqual:
                    case TrnFilterMode.Like:
                    case TrnFilterMode.StartsWith:
                    case TrnFilterMode.EndsWith:
                        return Value?.Count > 0 && Value.Any(x => !x.IsNullOrWhiteSpace());

                    default:
                        return false;
                }
            }
        }
    }
}