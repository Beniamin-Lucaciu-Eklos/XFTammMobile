using System;

namespace TammMobile.Core
{
    public class TMContextChangeEventArgs : EventArgs
    {
        public TMContextChangeEventArgs(ITMContext context)
        {
            Context = context;
        }

        public ITMContext Context { get; private set; }
    }
}
