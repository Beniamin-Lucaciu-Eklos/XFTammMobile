using System;
using System.Diagnostics;
using System.Globalization;
using TammMobile.Comm.Dlms.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms
{
    public enum DLMSSelectorMode
    {
        RANGE_DESCRIPTOR = 1,
        ENTRY_DESCRIPTOR = 2,
        NONE = 3
    }

    public abstract class DLMSFieldBase : TMDeviceField
    {
        protected readonly Lazy<DlmsAttributeDescriptor> _tsmAttribute;

        public DLMSFieldBase(byte[] obis, ushort classId, byte id,
                                ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
            _tsmAttribute = new Lazy<DlmsAttributeDescriptor>(() => OnAttributeCreation(obis, classId, id));
            ValueException = new TammMissingDeviceValueException();

            string formattedObis = string.Format(CultureInfo.InvariantCulture, "{0}-{1}:{2}.{3}.{4}.{5}",
                                                    TSMAttribute.Obis[0], TSMAttribute.Obis[1], TSMAttribute.Obis[2], TSMAttribute.Obis[3], TSMAttribute.Obis[4], TSMAttribute.Obis[5]);

            Name = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3}", GetType().Name.Replace("Attribute", string.Empty), formattedObis, TSMAttribute.ClassId, TSMAttribute.AttributeId);
        }

        public DlmsAttributeDescriptor TSMAttribute => _tsmAttribute.Value;

        public DlmsSelectiveAccessDescriptor TSMSelector { get; set; }

        protected virtual DlmsAttributeDescriptor OnAttributeCreation(byte[] obis, ushort classId, byte id)
        {
            if (Device.Model.SupportsShortName)
            {
                ushort dlmsShortName = DLMSShortNameMap.Instance.Get(Device, obis, id);
                return new DlmsAttributeDescriptor(classId, id, dlmsShortName, obis);
            }
            else
            {
                return new DlmsAttributeDescriptor(classId, id, obis);
            }
        }

        public virtual Tsm.Dlms.Type.DlmsData TypedValue { get { throw new NotImplementedException(); } }
    }

    public abstract class DLMSFieldBase<T> : DLMSFieldBase
    {
        public DLMSFieldBase(byte[] obis, ushort classId, byte id,
                                ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected object _acquiredValue;

        public sealed override ITammDeviceField AcquireValue(object value)
        {
            try
            {
                _acquiredValue = value;

                if (value is TsmFixupException tsmFixupException)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed (Timeout) for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw DLMSException.Create("Timeout", tsmFixupException);
                }
                else if (value is TsmException tsmException)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, tsmException.Message));
                    if (tsmException.Result == Result.TemporaryFail)
                    {
                        throw new DLMSTemporaryException(tsmException.Message);
                    }
                    else
                    {
                        throw DLMSException.Create(tsmException.Message, tsmException);
                    }
                }
                else if (value is Exception exception)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, exception.Message));
                    throw DLMSException.Create(exception.Message, exception);
                }
                else
                {
                    ValueException = null;

                    try
                    {
                        OnAcquireValue(value);
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " Invalid Acquired value for " + ToString());
                        throw DLMSValueParseException.Create(DLMSError.OtherError, ToString(), value, typeof(T), ex);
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

        protected abstract void OnAcquireValue(object value);

        public virtual void SetValue(T value)
        {
            SetValue(value, null, true);
        }

        public virtual void SetValue(T value, TammDeviceValueException valueException)
        {
            SetValue(value, valueException, IsExpected);
        }

        public virtual void SetValue(T value, TammDeviceValueException valueException, bool isExpected)
        {
            ValueException = valueException;
            Value = value;
            IsExpected = isExpected;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //managed by derived classes
        }

        protected override sealed object OnGetValue()
        {
            return Value;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //managed by derived classes
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //managed by derived classes
            return null;
        }

        public new abstract T Value { get; protected set; }

        public override Type ValueType { get { return typeof(T); } }
    }
}