using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Mobile.Core.App;

public interface ITrnMobileAppOptionsService : ITrnAppOptionsService
{
}

[ExcludeFromCodeCoverage]
public abstract class TrnMobileAppOptionsService<TOptions> : TrnAppOptionsService<TOptions>,
                                                                ITrnMobileAppOptionsService
    where TOptions : TrnMobileAppOptions, ITrnAcquireService<TOptions>, new()
{
    public TrnMobileAppOptionsService(IOptionsMonitor<TOptions> options)
        : base(options)
    {
    }
}
