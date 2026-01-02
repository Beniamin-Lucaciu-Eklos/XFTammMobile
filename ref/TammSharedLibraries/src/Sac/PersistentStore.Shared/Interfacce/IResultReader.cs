using System;
using System.Collections.Generic;


namespace PersistentStore
{
    public interface IResultReader
    {
        bool AddResultAddedHandler(ResultAddedEventHandler handler);        
    }
}
