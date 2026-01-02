namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnDefaultService<out T>
    {
        T ResetToDefaults();
    }
}
