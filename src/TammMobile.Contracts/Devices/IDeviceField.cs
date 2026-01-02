using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.UnitsOfWork;

namespace TammMobile.Contracts.Devices
{
    public interface ITMDeviceField
    {
        string Name { get; }
        string DescriptiveValue { get; }
        string PreviousDescriptiveValue { get; }
        object Value { get; }
        Type ValueType { get; }
        void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting);
        ValueExceptionBase ValueException { get; }
        bool HasValueException { get; }
        bool IsValid { get; }
        bool IsExpected { get; set; }
        bool IsValidAndExpected { get; }
        TMDeviceFieldWriteMode WriteMode { get; }
        Exception AknowledgeReading(ITMDeviceData valuesForReading, Exception operationException);
        Exception AcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting, Exception operationException);
        void Invalidate(ValueExceptionBase valueException);
        ITMDevice Device { get; }
        IEnumerable<ModelParam> ModelParams { get; }
        MicroOperationParam MicroOpeParam { get; }
    }

    public interface ITMDeviceField<TValue> : ITMDeviceField
    {
        new TValue Value { get; }
        void SetValue(TValue value);
        void SetValue(TValue value, ValueExceptionBase valueException);
        void SetValue(ITMDeviceField<TValue> vi);
        void SetValue(ITMDeviceField<TValue> vi, bool isExpected);
        void SetValue(TValue value, ValueExceptionBase valueException, bool isExpected);
    }
}