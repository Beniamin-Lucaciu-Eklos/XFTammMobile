using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.App;
using Terranova.Tamm.SharedLibraries.Test.App;

namespace Terranova.Tamm.SharedLibraries.Test;

public class TslContextBuilder<TContext> : TrnContextBuilder<TslDataSupportOptionsBuilder, TContext, TslContextOptions, TslContextBuilder<TContext>>
    where TContext : ITslContext
{
    public TslContextBuilder(TslDataSupportOptionsBuilder dataSupportSettingsBuilder)
        : base(dataSupportSettingsBuilder)
    {
    }
}