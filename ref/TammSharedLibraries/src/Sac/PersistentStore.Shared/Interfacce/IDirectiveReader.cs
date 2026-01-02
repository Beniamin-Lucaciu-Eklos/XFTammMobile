using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedDataStore;

namespace PersistentStore
{
    public interface IDirectiveReader
    {
        bool SetDirectiveAddedHandler(DirectiveAddedEventHandler handler);
        //void RemoveDirectiveAddedHandler(DirectiveAddedEventHandler handler);
    }
}
