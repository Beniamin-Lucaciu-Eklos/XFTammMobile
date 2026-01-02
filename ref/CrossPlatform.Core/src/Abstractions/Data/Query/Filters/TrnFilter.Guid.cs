using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnGuidFilter : TrnFilter<Guid?>
    {
        public TrnGuidFilter()
            : this(null)
        {
        }

        public TrnGuidFilter(Guid? value)
            : base(value)
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
        };

        public override bool IsValid
        {
            get
            {
                switch (Mode)
                {
                    case TrnFilterMode.Equal:
                        return Value is not null;

                    default:
                        return false;
                }
            }
        }
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnGuidArrayFilter : TrnFilter<List<Guid?>>
    {
        public TrnGuidArrayFilter()
            : this(null)
        {
        }

        public TrnGuidArrayFilter(params Guid?[] values)
            : base(values is not null ? new List<Guid?>(values) : new List<Guid?>())
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
        };

        public override bool IsValid
        {
            get
            {
                switch (Mode)
                {
                    case TrnFilterMode.Equal:
                        return Value?.Count > 0 && Value.Any(x => x is not null);

                    default:
                        return false;
                }
            }
        }
    }
}