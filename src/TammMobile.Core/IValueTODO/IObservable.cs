using System;
using System.ComponentModel;

namespace TammMobile.Core
{
    public interface IObservable : IChangeTracking, INotifyPropertyChanged
    {
        void SetAsChanged();
        IDisposable MaskChanges();
    }
}
