using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Core
{
    public abstract class ValueInfoNotifierBase : IObservable
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ValueInfoNotifierBase(string propertyName)
        {
            Initialize(propertyName);
        }

        private void Initialize(string propertyName)
        {
            using (MaskChanges())
            {
                if (propertyName.IsNullOrWhiteSpace())
                {
                    Type typeThis = GetType();
                    PropertyName = typeThis.Name;
                    if (typeThis.IsGenericType)
                    {
                        string name = typeThis.GetGenericArguments().FirstOrDefault()?.Name;
                        name = !name.IsNullOrWhiteSpace() ? name : GetType().Name;
                        PropertyName += name;
                    }
                }
                else
                {
                    PropertyName = propertyName;
                }

                PropertyChanged += OnMonitorChanged;
            }
        }

        public string PropertyName { get; protected set; }

        protected static readonly ValueInfoPropertyChangedEventArgs IsChangedArgs = ValueInfoPropertyChangedEventArgs.Create<ValueInfoNotifierBase>(x => x.IsChanged);
        private bool _isChanged;
        public bool IsChanged
        {
            get { return _isChanged; }
            set
            {
                if (_isChanged != value)
                {
                    _isChanged = value;
                    OnPropertyChanged(this, IsChangedArgs);
                }
            }
        }

        public void SetAsChanged()
        {
            IsChanged = true;
        }

        public virtual void AcceptChanges()
        {
            IsChanged = false;
        }

        protected TrnBusy MaskedChanges { get; } = new TrnBusy();

        public IDisposable MaskChanges() => MaskedChanges.Hold();

        [DebuggerStepThrough]
        private void OnMonitorChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e != IsChangedArgs)
                IsChanged = true;
        }

        [DebuggerStepThrough]
        protected virtual void OnPropertyChanged()
        {
            OnPropertyChanged(this, new ValueInfoPropertyChangedEventArgs(null));
        }

        [DebuggerStepThrough]
        protected virtual void OnPropertyChanged(string propertyName)
        {
            OnPropertyChanged(this, new ValueInfoPropertyChangedEventArgs(propertyName));
        }

        [DebuggerStepThrough]
        protected virtual void OnPropertyChanged<PropertyType>(Expression<Func<PropertyType>> property)
        {
            if (!MaskedChanges)
            {
                string propertyName = property.GetPropertyName();
                OnPropertyChanged(this, new ValueInfoPropertyChangedEventArgs(propertyName));
            }
        }

        protected virtual void OnPropertyChanged(object sender, ValueInfoPropertyChangedEventArgs e)
        {
            if (!MaskedChanges)
            {
                var handler = PropertyChanged;
                if (handler is not null)
                {
                    handler(sender, e);
                }
            }
        }
    }
}
