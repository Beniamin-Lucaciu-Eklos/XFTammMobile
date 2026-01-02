namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnCloneService<out T>
    {
        T Clone();
    }
}
