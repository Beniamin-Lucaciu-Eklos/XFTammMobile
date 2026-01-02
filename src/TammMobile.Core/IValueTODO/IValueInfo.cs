using System;
using System.ComponentModel;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core.Devices;

namespace TammMobile.Core
{
    public enum IValueInfoInputType
    {
        None,
        AlphaNumeric,
        NumericRange
    }

    public interface IValueInfo : INotifyPropertyChanged, ITrackingChanges, IValueInfoValidationStatus, ITrnAcquireService<IValueInfo>
    {
        string PropertyName { get; }
        IValueInfoValidationContext Parent { get; }
        IValueInfoValidationContext ValidationContext { get; }
        void SetValidationContext(IValueInfoValidationContext validationContext);
        object Value { get; set; }
        int MaxLength { get; set; }
        int MinIntValue { get; set; }
        int MaxIntValue { get; set; }
        IValueInfoInputType InputType { get; set; }
        UnitMeasure UnitMeasure { get; set; }
        DateTime? Timestamp { get; set; }
        bool ValidationEnabled { get; set; }
        void Invalidate();
        void Invalidate(TammDeviceValueException valueException);
    }

    public interface IValueInfo<T> : IValueInfo, ITrnAcquireService<IValueInfo<T>>
    {
        event EventHandler<EventArgs> ValueChanged;
        new T Value { get; set; }
        void SetValue(T value);
        void SetValue(T value, TammDeviceValueException valueException);
        void SetValue(T value, TammDeviceValueException valueException, bool isExpected);
        void SetValueExceptionIfNeeded(TammDeviceValueException valueException);
    }
}
