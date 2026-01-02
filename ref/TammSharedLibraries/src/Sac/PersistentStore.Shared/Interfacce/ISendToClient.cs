using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistentStore.Interfacce
{
    public interface ISendToClient<T>
    {
        bool SendToClient(T item);  //Non sarebbe male un rename tipo ProcessSingleObject ed aggiunger un ProcessMultipleObjects
    }
}
