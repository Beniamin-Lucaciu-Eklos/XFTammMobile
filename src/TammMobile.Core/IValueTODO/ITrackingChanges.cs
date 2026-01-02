using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace TammMobile.Core
{
    public interface ITrackingChanges : IChangeTracking
    {
        void SetAsChanged();
        IDisposable MaskChanges();
    }
}
