using TammMobile.Common.IValue;
using TammMobile.Contracts;
using TammMobile.Contracts.Events;
using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Windows;
using TammMobile.Common.Extensions;
using TammMobile.Core;

namespace TammMobile.Common.IValue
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
                if (string.IsNullOrWhiteSpace(propertyName))
                {
                    Type typeThis = GetType();
                    PropertyName = typeThis.Name;
                    if (typeThis.IsGenericType)
                    {
                        PropertyName += typeThis.GetGenericArguments().FirstOrDefault().With(x => x.Name, GetType().Name);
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

        public bool MaskedChanges { get; protected set; }

        [DebuggerStepThrough]
        public IDisposable MaskChanges()
        {
            bool oldValue = MaskedChanges;
            MaskedChanges = true;
            return new WhenDoneAction(() => MaskedChanges = oldValue);
        }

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
                if (handler != null)
                {
                    handler(sender, e);
                }
            }
        }
    }
}
