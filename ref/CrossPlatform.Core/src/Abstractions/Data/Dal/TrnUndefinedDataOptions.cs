using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

[ExcludeFromCodeCoverage]
public sealed class TrnUndefinedDataOptions : TrnDataSupportOptions
{
    /// <summary>
    /// TrnUndefinedDataOptions
    /// </summary>
    public TrnUndefinedDataOptions()
    {
        Dto = TrnDtoSettings.Default;
        DatabaseKind = TrnDatabaseKind.Undefined;
    }
}
