using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Events
{
    public abstract class WeakEventActionBase
    {
        public virtual WeakReference TargetObject { get; private set; }

        public WeakEventActionBase(object targetObject)
        {
            this.TargetObject = new WeakReference(targetObject);
        }
    }

    public abstract class WeakActionEventBase<T>
    {
        [DebuggerStepThrough]
        public static WeakActionEventBase<T> operator +(WeakActionEventBase<T> wae, Action<T> handler)
        {
            wae.Add(handler);
            return wae;
        }

        protected abstract void Add(Action<T> handler);

        [DebuggerStepThrough]
        public static WeakActionEventBase<T> operator -(WeakActionEventBase<T> wae, Action<T> handler)
        {
            wae.Remove(handler);
            return wae;
        }

        protected abstract void Remove(Action<T> handler);

        public abstract void Invoke(T arg);
    }
}
