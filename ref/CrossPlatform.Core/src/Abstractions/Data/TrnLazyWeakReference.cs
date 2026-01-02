using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnLazyWeakReference<T> where T : class
    {
        private readonly object _lock = new object();
        private readonly Func<T> _createReference;
        private WeakReference<T> _weakReference;

        public TrnLazyWeakReference(Func<T> createReference)
        {
            _createReference = createReference;
        }

        public T Value
        {
            get
            {
                lock (_lock)
                {
                    if (_weakReference is null || !_weakReference.TryGetTarget(out T reference))
                    {
                        reference = _createReference();
                        _weakReference = new WeakReference<T>(reference);
                    }

                    return reference;
                }
            }
        }
    }
}
