namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnOptionsService<TOptions>
    where TOptions : class, ITrnAcquireService<TOptions>, new()
{
    TOptions GetOptions();
}
