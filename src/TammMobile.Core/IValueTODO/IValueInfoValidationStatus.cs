using System.ComponentModel;
using TammMobile.Core.Devices;

namespace TammMobile.Core
{
    public enum ValueInfoValidationResult
    {
        Success,
        Critical,
        Warning,
    }

    public interface IValueInfoValidationStatus : INotifyPropertyChanged
    {
        TammDeviceValueException ValueException { get; set; }
        bool IsValid { get; }
        bool IsExpected { get; set; }
        bool IsValidAndExpected { get; }
        ValueInfoValidationResult ValidationResults { get; }
        //IValueInfoBehavior Behavior { get; }
        void SetValuesFromRule(IValueInfoRule rule);
    }
}
