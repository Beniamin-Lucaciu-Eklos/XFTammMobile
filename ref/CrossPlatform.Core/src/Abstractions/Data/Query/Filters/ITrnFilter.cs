using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum TrnFilterMode
    {
        Undefined = 0,
        Equal = 1,
        NotEqual = 2,
        GreaterOrEqual = 3,
        LesserOrEqual = 4,
        Null = 5,
        NotNull = 6,
        Like = 7,
        StartsWith = 8,
        EndsWith = 9,
        Between = 10,
        Greater = 11,
        Lesser = 12,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public interface ITrnFilter
    {
        TrnFilterMode Mode { get; set; }

        IEnumerable<TrnFilterMode> SupportedModes { get; }

        string Text { get; set; }

        bool IsValid { get; }

        void Validate(TrnFilterMode allowedAndDefaultMode);
        void Validate(IEnumerable<TrnFilterMode> allowedModes, TrnFilterMode defaultMode);

        string ToString(string propertyName);
    }

    public interface ITrnEnumFilter : ITrnFilter
    {
        string GetDbValue();
    }
}