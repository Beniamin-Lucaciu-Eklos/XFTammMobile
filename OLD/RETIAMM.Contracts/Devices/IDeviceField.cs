using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceField
    {
        string Name { get; }
        string DescriptiveValue { get; }
        string PreviousDescriptiveValue { get; }
        object Value { get; }
        Type ValueType { get; }
        void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting);
        ValueExceptionBase ValueException { get; }
        bool HasValueException { get; }
        bool IsValid { get; }
        bool IsExpected { get; set; }
        bool IsValidAndExpected { get; }
        DeviceFieldWriteMode WriteMode { get; }
        Exception AknowledgeReading(IDeviceValues valuesForReading, Exception operationException);
        Exception AcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting, Exception operationException);
        void Invalidate(ValueExceptionBase valueException);
        IDevice Device { get; }
        IEnumerable<ModelParam> ModelParams { get; }
        MicroOperationParam MicroOpeParam { get; }
    }

    public interface IDeviceField<TValue> : IDeviceField
    {
        new TValue Value { get; }
        void SetValue(TValue value);
        void SetValue(TValue value, ValueExceptionBase valueException);
        void SetValue(IDeviceField<TValue> vi);
        void SetValue(IDeviceField<TValue> vi, bool isExpected);
        void SetValue(TValue value, ValueExceptionBase valueException, bool isExpected);
    }
}