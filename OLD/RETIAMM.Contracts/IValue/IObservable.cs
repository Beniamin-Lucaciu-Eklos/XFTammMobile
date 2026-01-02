using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.IValue
{
    public interface IObservable : IChangeTracking, INotifyPropertyChanged
    {
        void SetAsChanged();
        bool MaskedChanges { get; }
        IDisposable MaskChanges();
    }
}
