using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core;
using Terranova.CrossPlatform.Core.Abstractions;
using System.Threading.Tasks;

namespace TammMobile.Comm.Modbus
{
    public abstract class ModbusFieldBase : TMDeviceField
    {
        public ModbusFieldBase(ushort address, ushort count, IDevice device, params ModelParam[] modelParams)
            : this(address, count, ModbusSlave.Slave1, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusFieldBase(ushort address, ushort count, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : this(address, count, ModbusSlave.Slave1, device, microOpeParam, modelParams)
        {
        }

        public ModbusFieldBase(ushort address, ushort count, ModbusSlave slave, IDevice device, params ModelParam[] modelParams)
            : this(address, count, slave, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusFieldBase(ushort address, ushort count, ModbusSlave slave, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
            ValueException = new MissingValueException();
            Address = address;
            RegistryCount = count;
            Slave = slave;
            Name = string.Format("{0}, Address:{1}, Count:{2}, Slave:{3}", Name, Address, RegistryCount, Slave);
        }

        public ushort Address { get; private set; }
        public ModbusSlave Slave { get; private set; }
        public ushort RegistryCount { get; protected set; }

        public abstract bool CanRead { get; }

        public abstract void Reset();

        public abstract ModbusRegisterType RegisterType { get; }

        public override string ToString()
        {
            return Name;
        }
    }

    public abstract class ModbusFieldBase<T> : ModbusFieldBase, IDeviceField<T>
    {
        public ModbusFieldBase(ushort address, ushort count, IDevice device, params ModelParam[] modelParams)
            : base(address, count, ModbusSlave.Slave1, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusFieldBase(ushort address, ushort count, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, ModbusSlave.Slave1, device, microOpeParam, modelParams)
        {
        }

        public ModbusFieldBase(ushort address, ushort count, ModbusSlave slave, IDevice device, params ModelParam[] modelParams)
            : base(address, count, slave, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusFieldBase(ushort address, ushort count, ModbusSlave slave, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, device, microOpeParam, modelParams)
        {
        }

        public override void Reset()
        {
            AcquireValue(new MissingValueException());
        }

        protected object _acquiredValue;
        public sealed override void AcquireValue(object value)
        {
            try
            {
                _acquiredValue = value;
                if (value is Exception)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Reading failed for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw MiniDLException.Create(((Exception)value).Message, (Exception)value);
                }
                else
                {
                    this.ValueException = null;

                    try
                    {
                        OnAcquireValue(value);
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " Invalid read value for " + this.ToString());
                        throw MiniDLValueParseException.Create(MiniDLError.OtherError, this.ToString(), value, typeof(T), ex);
                    }
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex, "Fail on read:{0}", this.ToString());
                this.ValueException = new CriticalValueException(ex);
                //intentional no rethrow
            }
        }

        protected abstract void OnAcquireValue(object value);

        public virtual void SetValue(T value)
        {
            SetValue(value, null, true);
        }

        public virtual void SetValue(T value, ValueException valueException)
        {
            SetValue(value, valueException, IsExpected);
        }

        public virtual void SetValue(IDeviceField<T> valueInfo)
        {
            SetValue(valueInfo.Value, valueInfo.ValueException, true);
        }

        public virtual void SetValue(IDeviceField<T> vi, bool isExpected)
        {
            SetValue(vi.Value, vi.ValueException, vi.IsExpected);
        }

        public virtual void SetValue(T value, ValueException valueException, bool isExpected)
        {
            ValueException = valueException;
            Value = value;
        }

        protected override sealed object OnGetValue()
        {
            return Value;
        }

        public new abstract T Value { get; protected set; }

        public override Type ValueType { get { return typeof(T); } }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //nothing to do here
        }

        public override void Invalidate(ValueException valueException)
        {
            Value = default(T);
            ValueException = valueException;
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //managed by derived classes
        }

        protected override string BuildDescriptiveValue(ITMDeviceData values)
        {
            //managed by derived classes
            return null;
        }
    }
}
