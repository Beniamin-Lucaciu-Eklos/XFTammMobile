using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Contracts.Devices
{
    public abstract class TMDeviceField : IDeviceField
    {
        private List<ModelParam> _modelParams;

        public TMDeviceField(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
        {
            MicroOpeParam = microOpeParam;
            Device = device;
            _modelParams = modelParams != null ? new List<ModelParam>(modelParams) : new List<ModelParam>();
        }

        public string Name { get; protected set; }

        public string DescriptiveValue { get; set; }

        public string PreviousDescriptiveValue { get; set; }

        public object Value { get { return OnGetValue(); } }

        public abstract Type ValueType { get; }

        protected abstract object OnGetValue();

        public ValueExceptionBase ValueException { get; protected set; }

        public bool HasValueException { get { return ValueException != null; } }

        public bool IsExpected { get; set; }

        public virtual bool IsValid { get { return !HasValueException; } }

        public bool IsValidAndExpected { get { return IsValid & IsExpected; } }

        public TMDeviceFieldWriteMode WriteMode { get; protected set; }

        public bool IsSkipWriting { get; protected set; }

        public abstract void AcquireValue(object value);

        public abstract void SetValue(IDeviceData valuesForReading, IDeviceData valuesForWriting);

        public abstract void Invalidate(ValueExceptionBase valueException);

        protected abstract void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceData valuesForReading);

        protected abstract void OnAcknowledgeReading(IDeviceData valuesForReading);

        public Exception AknowledgeReading(IDeviceData valuesForReading, Exception operationException)
        {
            Exception exAcknowlegde = null;

            try
            {
                if (operationException != null)
                    throw operationException;

                if (IsValid)
                {
                    try
                    {
                        PreviousDescriptiveValue = BuildDescriptiveValue(valuesForReading);
                    }
                    catch (Exception)
                    {
                        //intentionally not rethrown
                    }

                    OnAcknowledgeReading(valuesForReading);

                    try
                    {
                        DescriptiveValue = BuildDescriptiveValue(valuesForReading);
                    }
                    catch (Exception)
                    {
                        //intentionally not rethrown
                    }
                }
                else
                {
                    exAcknowlegde = ValueException;
                    InvalidateReading(ValueException, valuesForReading);
                }
            }
            catch (ValueExceptionBase ex)
            {
                exAcknowlegde = ex;
                try
                {
                    InvalidateReading(ex, valuesForReading);
                }
                catch
                {
                    // intentionally not rethrown
                }
                // intentionally not rethrown
            }
            catch (Exception ex)
            {
                exAcknowlegde = ex;
                try
                {
                    InvalidateReading(new CriticalValueException(ex), valuesForReading);
                }
                catch
                {
                    // intentionally not rethrown
                }
                // intentionally not rethrown
            }

            return exAcknowlegde;
        }

        protected abstract void OnAcknowledgeWriting(IDeviceData valuesForReading, IDeviceData valuesForWriting);

        public Exception AcknowledgeWriting(IDeviceData valuesForReading, IDeviceData valuesForWriting, Exception operationException)
        {
            Exception exAcknowlegde = null;
            try
            {
                if (operationException != null)
                    throw operationException;

                PreviousDescriptiveValue = BuildDescriptiveValue(valuesForReading);
                OnAcknowledgeWriting(valuesForReading, valuesForWriting);
                DescriptiveValue = BuildDescriptiveValue(valuesForWriting);
            }
            catch (Exception ex)
            {
                exAcknowlegde = ex;

                try
                {
                    InvalidateReading(new CriticalValueException(ex), valuesForReading);
                }
                catch
                {
                    // intentionally not rethrown
                }
                // intentionally not rethrown
            }

            return exAcknowlegde;
        }

        [DebuggerStepThrough]
        protected Exception DoSafe(Action toDo, Action<ValueExceptionBase> whenError)
        {
            try
            {
                toDo();
                return null;
            }
            catch (Exception ex)
            {
                whenError(new CriticalValueException(ex));
                return ex;
            }
        }

        protected abstract string BuildDescriptiveValue(IDeviceData values);

        public IDevice Device { get; private set; }

        public IEnumerable<ModelParam> ModelParams { get { return _modelParams; } }

        public MicroOperationParam MicroOpeParam { get; private set; }
    }
}