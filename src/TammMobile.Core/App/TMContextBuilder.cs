using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core;

public class TMContextBuilder : TrnContextBuilder<TMDataSupportOptionsBuilder, ITMContext, TMContextSettings, TMContextBuilder>
{
    public TMContextBuilder(TMDataSupportOptionsBuilder dataSupportSettingsBuilder)
        : base(dataSupportSettingsBuilder)
    {
    }
}
