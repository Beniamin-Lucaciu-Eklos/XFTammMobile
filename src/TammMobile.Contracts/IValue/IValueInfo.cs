//using TammMobile.Contracts.Events;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Linq;
//using System.Text;

//namespace TammMobile.Contracts.IValue
//{
//    public enum IValueInfoInputType
//    {
//        None,
//        AlphaNumeric,
//        NumericRange
//    }

//    public interface IValueInfo : INotifyPropertyChanged, ITrackingChanges, IValueInfoValidationStatus, ITakingValues<IValueInfo>
//    {
//        string PropertyName { get; }
//        IValueInfoValidationContext Parent { get; }
//        IValueInfoValidationContext ValidationContext { get; }
//        void SetValidationContext(IValueInfoValidationContext validationContext);
//        object Value { get; set; }
//        int MaxLength { get; set; }
//        int MinIntValue { get; set; }
//        int MaxIntValue { get; set; }
//        IValueInfoInputType InputType { get; set; }
//        UnitMeasure UnitMeasure { get; set; }
//        DateTime? Timestamp { get; set; }
//        bool ValidationEnabled { get; set; }
//        WeakActionEventBase<IValueInfoValidationStatus> Validated { get; set; }
//        void Invalidate();
//        void Invalidate(ValueExceptionBase valueException);
//    }

//    public interface IValueInfo<T> : IValueInfo, ITakingValues<IValueInfo<T>>
//    {
//        event EventHandler<EventArgs> ValueChanged;
//        new T Value { get; set; }
//        void SetValue(T value);
//        void SetValue(T value, ValueExceptionBase valueException);
//        void SetValue(T value, ValueExceptionBase valueException, bool isExpected);
//        void SetValueExceptionIfNeeded(ValueExceptionBase valueException);
//    }
//}
