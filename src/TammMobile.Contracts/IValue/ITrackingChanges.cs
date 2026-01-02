using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.IValue
{
    public interface ITrackingChanges : IChangeTracking
    {
        void SetAsChanged();
        bool MaskedChanges { get; }
        IDisposable MaskChanges();
    }
}
