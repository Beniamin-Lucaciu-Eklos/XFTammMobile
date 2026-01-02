using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnDataSupportFactory<TBuilder> : ITrnDIFactory<ITrnDataSupport, TBuilder>
    where TBuilder : TrnDataSupportOptionsBuilder<TBuilder>
{
    Lazy<ITrnDataSupport> Create(string name);
}

public abstract class TrnDataSupportFactory<TBuilder>
                        : TrnDIFactory<ITrnDataSupport, TBuilder>,
                            ITrnDataSupportFactory<TBuilder>
    where TBuilder : TrnDataSupportOptionsBuilder<TBuilder>
{
    protected TrnDataSupportFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected abstract TBuilder CreateBuilder();

    public virtual Lazy<ITrnDataSupport> Create(string name)
    {
        return new Lazy<ITrnDataSupport>(() =>
        {
            //var dataSupportsOptions = ServiceProvider.GetRequiredService<IOptions<TrnDataSupportsOptions>>();
            //var options = dataSupportsOptions.Value.First(x => x.Key == name);
            var dataSupport = CreateCore(null/*options.Value*/);
            return dataSupport;
        });
    }

    protected override ITrnDataSupport OnCreate()
    {
        var builder = CreateBuilder();

        var options = builder.Build();

        var dataSupport = CreateCore(options);

        return dataSupport;
    }

    protected override ITrnDataSupport OnCreate(Action<TBuilder> build)
    {
        var builder = CreateBuilder();

        build(builder);

        var options = builder.Build();

        var dataSupport = CreateCore(options);

        return dataSupport;
    }

    protected abstract ITrnDataSupport CreateCore(TrnDataSupportOptions options);
}
