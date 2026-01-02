using System;

namespace PersistentStore.Interfacce
{
    public interface IPusher<in T>
    {
        //(Simone) vale la pena di implementare una 
        //void CollectData(Ienumerable<T> t);
        //che nel caso non serva può comunque essere implementata con un foreach -> CollectData(T)  ????
        //Sostituibile da IWorker?
        void CollectData(T t);
        ulong TotalCount { get; }
        int ActualCount { get; }
    }
}
