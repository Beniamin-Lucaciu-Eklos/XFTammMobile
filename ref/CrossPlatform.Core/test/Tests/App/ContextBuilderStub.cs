using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.App;

namespace Terranova.CrossPlatform.Core.Tests;

public class ContextBuilderStub : TrnContextBuilder<DataSupportOptionsBuilderStub, IContextStub, ContextOptionsStub, ContextBuilderStub>
{
    public ContextBuilderStub(DataSupportOptionsBuilderStub dataSupportSettingsBuilder)
        : base(dataSupportSettingsBuilder)
    {
    }
}