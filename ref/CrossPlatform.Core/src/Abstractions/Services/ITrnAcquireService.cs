namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnAcquireService<in TSource1, in TSource2, out TDestination>
    {
        TDestination Acquire(TSource1 other1, TSource2 other2);
    }

    public interface ITrnAcquireService<in   TSource, out TDestination>
    {
        TDestination Acquire(TSource other);
    }

    public interface ITrnAcquireService<T> : ITrnAcquireService<T, T>
    {
    }
}
