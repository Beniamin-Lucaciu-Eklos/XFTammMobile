using System;
using System.Collections;

namespace Terranova.CrossPlatform.Mobile.Core.Data
{
    public interface INotifyValidationInfo
    {
        event EventHandler<string> ResultsChanged;
        bool HasResults { get; }
        IEnumerable GetResults(string propertyName);
    }
}
