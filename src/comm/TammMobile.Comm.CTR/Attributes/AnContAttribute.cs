using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System;
using System.Linq;
using System.Text;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class AnContAttribute : CtrDeviceField<AnContParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SERIAL_NUMBER };

        private static Calibro DefaultCalibro = Calibro.G40;

        public AnContAttribute(ITMDevice device)
            : base(CtrObj.An_CONT, device, SupportedMicroOpeParam, SupportedModelParams)
        {           
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AnContAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            SetValue(new AnContParameters
            {
                Calibro = ParseCalibro(value.InternalInfo.anagraficaContatore.Calibro),
                AssociatedMeterSerialNumber = value.InternalInfo.anagraficaContatore.MatricolaCont
            });
        }

        private static Calibro ParseCalibro(float? calibro)
        {
            Calibro parsedValue;

            if (calibro is not null && calibro > 0)
            {
                float valueForComparison = (float)Math.Round(calibro.Value, 1);
                parsedValue = Enum.GetValues(typeof(Calibro)).OfType<Calibro>().FirstOrDefault(x => x.MaxFlow() == valueForComparison);
            }
            else
                parsedValue = Calibro.Undefined;

            return parsedValue;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AssociatedMeterSerialNumber.SetValue(Value.AssociatedMeterSerialNumber, ValueException);
            valuesForReading.AssociatedMeterSize.SetValue(Value.Calibro, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AssociatedMeterSerialNumber.SetValue(Value.AssociatedMeterSerialNumber, valuesForWriting.AssociatedMeterSerialNumber.ValueException);
            valuesForReading.AssociatedMeterSize.SetValue(Value.Calibro, valuesForWriting.AssociatedMeterSize.ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            AnContParameters newValue = new AnContParameters();

            newValue.AssociatedMeterSerialNumber = valuesForWriting.AssociatedMeterSerialNumber.IsValid ? valuesForWriting.AssociatedMeterSerialNumber.Value : valuesForReading.AssociatedMeterSerialNumber.Value;
            //newValue.Calibro 

            if (valuesForWriting.AssociatedMeterSize.IsValid)
            {
                newValue.Calibro = ParseCalibro(valuesForWriting.AssociatedMeterSize.Value.MaxFlow());
            }
            else if (valuesForReading.AssociatedMeterSize.IsValid)
            {
                newValue.Calibro = ParseCalibro(valuesForReading.AssociatedMeterSize.Value.MaxFlow());
            }
            else
                newValue.Calibro = DefaultCalibro;

            SetValue(newValue);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AssociatedMeterSerialNumber.Invalidate(exInvalidate);
            valuesForReading.AssociatedMeterSize.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Format("{0} - {1}", Value.AssociatedMeterSerialNumber, Value.Calibro.ValueToString());
            return descriptiveValue;
        }

        public override AnContParameters Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = "Axxx" + ";" + (Value.Calibro > 0 ? Value.Calibro.ValueToString() : DefaultCalibro) + ";" + Value.AssociatedMeterSerialNumber;
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }
    }
}
