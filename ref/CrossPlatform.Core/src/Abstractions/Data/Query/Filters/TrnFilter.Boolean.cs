using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnBooleanFilter : TrnFilter<bool?>
    {
        public TrnBooleanFilter()
        {
        }

        public TrnBooleanFilter(bool? value)
            : base(value)
        {
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
            TrnFilterMode.NotEqual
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

                    default:
                        return false;
                }
            }
        }
    }
}