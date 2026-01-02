using System;
using System.Collections.Generic;
using System.Diagnostics;
using TammMobile.Common.IValue;
using TammMobile.Core;

namespace TammMobile.Common.IValue
{
    public class ObservableValue<T> : ValueInfoNotifierBase
    {
        public event EventHandler<EventArgs> ValueChanged;

        public ObservableValue(string propertyName)
            : base(propertyName)
        {
        }

        public readonly static ValueInfoPropertyChangedEventArgs ValueArgs = ValueInfoPropertyChangedEventArgs.Create<ObservableValue<T>>(x => x.Value, true);
        private T _value;
        public virtual T Value
        {
            [DebuggerStepThrough]
            get { return _value; }
            set
            {
                if (!EqualityComparer<T>.Default.Equals(_value, value))
                {
                    _value = value;
                    OnPropertyChanged(this, ValueArgs);
                    OnValueChanged();
                }
            }
        }

        [DebuggerStepThrough]
        protected virtual void OnValueChanged()
        {
            OnValueChanged(this, EventArgs.Empty);
        }

        protected virtual void OnValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                var handler = this.ValueChanged;
                if (handler != null)
                {
                    handler(sender, e);
                }
            }
        }

        public override string ToString()
        {
            return string.Format("{0}:{1}", PropertyName, Value);
        }
    }
}
