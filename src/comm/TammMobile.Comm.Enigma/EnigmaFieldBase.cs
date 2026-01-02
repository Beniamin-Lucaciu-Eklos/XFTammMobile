using TammMobile.Comm.Enigma.Types;
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.Enigma
{
    public abstract class EnigmaFieldBase : TMDeviceField, IWriteable, IReadable
    {
        public EnigmaFieldBase(byte structureID, TMDeviceFieldWriteMode writeMode, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
            StructureID = structureID;
            WriteMode = writeMode;
            ValueException = new MissingValueException();

            string formattedInfos = string.Format(CultureInfo.InvariantCulture, "Structure:0x{0}",
                                            StructureID.ToString("X2"));
            Name = string.Format(CultureInfo.InvariantCulture, "{0} {1}", GetType().Name.Replace("Attribute", string.Empty), formattedInfos);
        }

        public abstract void ReadFrom(Stream src);

        public abstract void WriteTo(Stream dst);

        public byte StructureID { get; private set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public abstract class EnigmaFieldBase<T> : EnigmaFieldBase, IDeviceField<T> where T : IEnigmaStructure
    {
        public EnigmaFieldBase(byte structureID, TMDeviceFieldWriteMode writeMode, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(structureID, writeMode, device, microOpeParam, modelParams)
        {
        }

        public sealed override void AcquireValue(object value)
        {
            ValueException = null;            
        }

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
            IsExpected = isExpected;
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //managed by derived classes
        }

        protected override sealed object OnGetValue()
        {
            return Value;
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

        public sealed override void ReadFrom(Stream src)
        {
            Value.ReadFrom(src);
        }

        public sealed override void WriteTo(Stream dst)
        {
            Value.WriteTo(dst);
        }

        protected override string BuildDescriptiveValue(ITMDeviceData values)
        {
            //managed by derived classes
            return null;
        }

        public new abstract T Value { get; protected set; }

        public override Type ValueType { get { return typeof(T); } }
    }
}