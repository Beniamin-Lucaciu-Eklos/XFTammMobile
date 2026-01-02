using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnObserver<T> : IObserver<T>
    {
        private readonly Action<T> _onNext;
        private readonly Action _onCompleted;

        public TrnObserver()
            : this(null, null)
        {
        }

        public TrnObserver(Action<T> onNext)
            : this(onNext, null)
        {
        }

        public TrnObserver(Action<T> onNext, Action onCompleted)
        {
            _onNext = onNext ?? new Action<T>(_ => { });
            _onCompleted = onCompleted ?? new Action(() => { });
        }

        public virtual void OnNext(T value)
        {
            _onNext(value);
        }

        public virtual void OnError(Exception error)
        {
        }

        public virtual void OnCompleted()
        {
            _onCompleted();
        }
    }

    public class TrnKeyValueObserver : TrnObserver<KeyValuePair<string, object>>
    {
        public TrnKeyValueObserver()
        {
        }

        public TrnKeyValueObserver(Action<KeyValuePair<string, object>> onNext)
            : base(onNext)
        {
        }

        public TrnKeyValueObserver(Action<KeyValuePair<string, object>> onNext, Action onCompleted)
            : base(onNext, onCompleted)
        {
        }
    }
}
