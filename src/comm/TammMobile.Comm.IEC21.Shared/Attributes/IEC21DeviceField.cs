using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes
{
    public enum IEC21SelectorMode : byte
    {
        RANGE_DESCRIPTOR = 1,
        NONE = 2
    }

    public abstract class IEC21TMDeviceField : TMDeviceField
    {
        protected const string DefaultRegisterArgument = null;
        protected const char DefaultCommandTypeId = '1';
        protected const int DefaultRegistersCount = 1;

        protected IEC21TMDeviceField(string register, string registerArgument, char commandTypeId, int registersCount, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(device, microOpeParam, modelParams)
        {
            Register = register;
            RegisterArgument = registerArgument;
            CommandTypeId = commandTypeId;
            RegistersCount = registersCount;
            ValueException = new TammMissingDeviceValueException();
            Name = $"{GetType().Name.Replace("Attribute", string.Empty)}, Register:{Register}, Argument:{RegisterArgument}";
        }

        public string Register { get; protected set; }

        public string RegisterArgument { get; protected set; }

        public char CommandTypeId { get; protected set; }

        public int RegistersCount { get; protected set; }

        public virtual IEC21TypedValue TypedValue { get { throw new NotImplementedException(); } }
    }

    public abstract class IEC21TMDeviceField<T> : IEC21TMDeviceField
    {
        protected IEC21TMDeviceField(string register, string registerArgument, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
           : this(register, registerArgument, DefaultCommandTypeId, DefaultRegistersCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected IEC21TMDeviceField(string register, string registerArgument, char commandTypeId, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, registerArgument, commandTypeId, DefaultRegistersCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected IEC21TMDeviceField(string register, string registerArgument, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, registerArgument, DefaultCommandTypeId, registersCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected IEC21TMDeviceField(string register, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, DefaultRegisterArgument, DefaultCommandTypeId, registersCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected IEC21TMDeviceField(string register, string registerArgument, char commandTypeId, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, registerArgument, commandTypeId, registersCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected IEC21TMDeviceField(string register, string registerArgument, char commandTypeId, int registersCount, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
           : base(register, registerArgument, commandTypeId, registersCount, device, microOpeParam, modelParams)
        {
        }

        protected object _acquiredValue;

        public sealed override ITammDeviceField AcquireValue(object value)
        {
            try
            {
                _acquiredValue = value;

                if (value is TammCriticalDeviceValueException exValue)
                {
                    throw exValue;
                }
                else if (value is OperationCanceledException exCanceled)
                {
                    throw exCanceled;
                }
                else if (value is Exception exCritical)
                {
                    throw exCritical;
                }
                else
                {
                    ValueException = null;

                    if (value is string[])
                        OnAcquireValue((string[])value);
                    else
                        OnAcquireValue(new string[] { (string)value });
                }
            }
            catch (TammCriticalDeviceValueException ex)
            {
                Device.Logger.WriteError(ex, b => b.Add($"Fail on Acquire:{ToString()}"));
                ValueException = ex;
                //intentional not rethrown
            }
            catch (Exception ex)
            {
                Device.Logger.WriteError(ex, b => b.Add($"Fail on Acquire:{ToString()}"));
                ValueException = new TammCriticalDeviceValueException(ex);
                //intentional not rethrown
            }

            return this;
        }

        protected abstract void OnAcquireValue(string[] value);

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
