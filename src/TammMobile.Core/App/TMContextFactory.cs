using System;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core;

public interface ITMContextFactory : ITrnContextFactory<TMDataSupportOptionsBuilder,
                                                        TMContextSettings,
                                                        ITMContext,
                                                        TMContextBuilder>
{
}

public class TMContextFactory : TrnContextFactory<TMDataSupportOptionsBuilder,
                                                        TMContextSettings,
                                                        ITMContext,
                                                        TMContextBuilder>,
                                ITMContextFactory
{
    public TMContextFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override TMContextBuilder CreateBuilder()
    {
        var builder = new TMContextBuilder(new TMDataSupportOptionsBuilder(ServiceProvider));
        return builder;
    }
}