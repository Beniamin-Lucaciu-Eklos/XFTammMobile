using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions;

public interface ITrnClearService<out T>
{
    T Clear();
}

public interface ITrnClearServiceAsync<T>
{
    Task<T> ClearAsync();
}
