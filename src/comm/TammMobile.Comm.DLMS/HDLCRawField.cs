using System;
using System.Collections.Generic;
using System.Diagnostics;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.Dlms
{
    public class HDLCRawField : ITMDeviceField
    {
        public HDLCRawField()
        {
            Parameters = new List<TammDeviceFieldModelParam>();
        }

        public bool HasValueException { get { return ValueException is not null; } }

        public bool IsExpected { get; set; }

        public bool IsValid { get; private set; }

        public bool IsValidAndExpected { get; private set; }

        public string Name { get; private set; }

        public ITammDeviceField AcquireValue(object value)
        {
            try
            {
                if (value is Exception)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw DLMSException.Create(((Exception)value).Message, (Exception)value);
                }
                else if (value is TsmFixupException)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed (Timeout) for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw DLMSException.Create("Timeout", (TsmFixupException)value);
                }
                else
                {
                    ValueException = null;

                    try
                    {
                        Response = (Tsm.Buffer)value;
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " Invalid Acquired value for " + ToString());
                        throw DLMSValueParseException.Create(DLMSError.OtherError, ToString(), value, null, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Device.Logger.WriteError(ex, b => b.Add($"Fail on Acquire:{ToString()}"));
                ValueException = new TammCriticalDeviceValueException(ex);
                //intentional no rethrow
            }

            return this;
        }

        public Tsm.Buffer Response { get; private set; }

        public byte[] Value { get; private set; }

        object ITammDeviceField.Value => Value;

        public Type ValueType { get { return typeof(byte[]); } }

        public TammDeviceValueException ValueException { get; private set; }

        public void SetValue(byte[] value)
        {
            SetValue(value, null, true);
        }

        public void SetValue(byte[] value, TammDeviceValueException valueException)
        {
            SetValue(value, valueException, true);
        }

        public void SetValue(byte[] value, TammDeviceValueException valueException, bool isExpected)
        {
            Value = value;
            ValueException = valueException;
            IsExpected = isExpected;
            IsValid = valueException is null;
            IsValidAndExpected = isExpected & IsValid;
            Response = null;
        }

        public void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //nothing to do here
        }

        public void Reset()
        {
            Value = default(byte[]);
            ValueException = IValueConstants.DefaultException;
            IsExpected = true;
            IsValid = false;
            IsValidAndExpected = false;
            Name = null;
            Response = null;
        }

        public Exception AcknowledgeReading(IDeviceValues valuesForReading, Exception operationException)
        {
            return null;
        }

        public Exception AcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting, Exception operationException)
        {
            return null;
        }

        public void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            throw new NotImplementedException();
        }

        public MicroOperationParam MicroOpeParam => MicroOperationParam.Unassigned;

        public string DescriptiveValue
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string PreviousDescriptiveValue
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public TammDeviceFieldReadMode ReadMode => throw new NotImplementedException();

        public TammDeviceFieldWriteMode WriteMode => throw new NotImplementedException();

        public ITMDevice Device => throw new NotSupportedException();

        public IEnumerable<TammDeviceFieldModelParam> Parameters { get; }
    }
}