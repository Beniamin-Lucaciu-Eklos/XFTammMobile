using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public enum TammDeviceFieldReadMode
    {
        None,
        Value,
        Selector,
        Trace,
        TraceC,
        Table
    }

    public enum TammDeviceFieldWriteMode
    {
        None,
        Register,
        ExecuteDirect,
        ExecuteByPreparing,
        Program,
        Exec,
        UploadFirmware
    }

    public interface ITammDeviceField
    {
        string Name { get; }
        object Value { get; }
        Type ValueType { get; }
        TammDeviceValueException ValueException { get; }
        bool HasValueException { get; }
        bool IsValid { get; }
        bool IsExpected { get; set; }
        bool IsValidAndExpected { get; }

        TammDeviceFieldReadMode ReadMode { get; }
        TammDeviceFieldWriteMode WriteMode { get; }

        ITammDeviceField AcquireValue(object value);

        IEnumerable<TammDeviceFieldModelParam> Parameters { get; }
    }

    public abstract class TammDeviceField : ITammDeviceField
    {
        private readonly List<TammDeviceFieldModelParam> _parameters;

        public TammDeviceField(params TammDeviceFieldModelParam[] parameters)
        {
            _parameters = parameters is not null ? new List<TammDeviceFieldModelParam>(parameters) : new List<TammDeviceFieldModelParam>();
            ReadMode = TammDeviceFieldReadMode.Value;
            WriteMode = TammDeviceFieldWriteMode.Program;
        }

        public string Name { get; protected set; }

        public object Value => OnGetValue();

        protected abstract object OnGetValue();

        public abstract Type ValueType { get; }

        public TammDeviceValueException ValueException { get; protected set; }

        public bool HasValueException { get { return ValueException is not null; } }

        public virtual bool IsValid { get { return !HasValueException; } }

        public bool IsExpected { get; set; }

        public bool IsValidAndExpected { get { return IsValid & IsExpected; } }

        public TammDeviceFieldReadMode ReadMode { get; protected set; }

        public TammDeviceFieldWriteMode WriteMode { get; protected set; }

        public abstract ITammDeviceField AcquireValue(object value);

        public IEnumerable<TammDeviceFieldModelParam> Parameters { get { return _parameters; } }

        public override string ToString()
        {
            return new TrnStringBuilder(Name).AddIf(() => $" - {nameof(Value)}", Value.ValueToString());
        }
    }
}
