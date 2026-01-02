using System;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Energy
{
    public abstract class IEC21ElsterCumulativePowerRegistersBaseAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PEAK_POWER };

        protected IEC21ElsterCumulativePowerRegistersBaseAttribute(string register, string registerArgument, ITMDevice device)
            : base(register, registerArgument, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterCumulativePowerRegistersBaseAttribute), SupportedModelParams);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ElsterRawData.Invalidate(exInvalidate);
        }
    }

    public class IEC21ElsterCumulativePowerRegisters001Attribute : IEC21ElsterCumulativePowerRegistersBaseAttribute
    {
        public IEC21ElsterCumulativePowerRegisters001Attribute(ITMDevice device)
            : base("510001", "40", device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterCumulativePowerRegisters001Attribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ElsterRawData.Value += Value;
        }
    }

    public class IEC21ElsterCumulativePowerRegisters002Attribute : IEC21ElsterCumulativePowerRegistersBaseAttribute
    {
        public IEC21ElsterCumulativePowerRegisters002Attribute(ITMDevice device)
            : base("510002", "40", device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterCumulativePowerRegisters002Attribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ElsterRawData.Value += Value;
        }
    }

    public class IEC21ElsterCumulativePowerRegisters003Attribute : IEC21ElsterCumulativePowerRegistersBaseAttribute
    {
        public IEC21ElsterCumulativePowerRegisters003Attribute(ITMDevice device)
            : base("510003", "40", device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterCumulativePowerRegisters003Attribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ElsterRawData.Value += Value;
        }
    }

    public class IEC21ElsterCumulativePowerRegisters004Attribute : IEC21ElsterCumulativePowerRegistersBaseAttribute
    {
        public IEC21ElsterCumulativePowerRegisters004Attribute(ITMDevice device)
            : base("510004", "40", device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterCumulativePowerRegisters004Attribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ElsterRawData.Value += Value;
        }
    }

    public class IEC21ElsterCumulativePowerRegisters005Attribute : IEC21ElsterCumulativePowerRegistersBaseAttribute
    {
        public IEC21ElsterCumulativePowerRegisters005Attribute(ITMDevice device)
            : base("510005", "20", device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterCumulativePowerRegisters005Attribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ElsterRawData.Value += Value;

            string MDStringValues = valuesForReading.ElsterRawData.Value;

            ElsterHelper.ExtractMaximumDemandPower(MDStringValues, out double maxDemandImp, out DateTime maxDemandImpTime, out double maxDemandExp, out DateTime maxDemandExpTime, out string sError);

            if (maxDemandExpTime != DateTime.MinValue)
            {
                valuesForReading.ExportedActivePeakPower.SetValue(maxDemandExp);
                valuesForReading.ExportedActivePeakPower.Timestamp = maxDemandExpTime;
            }
            else
            {
                valuesForReading.ExportedActivePeakPower.Value = 0;
            }
            valuesForReading.ExportedActivePeakPower.UnitMeasure = DeviceMeasureKind.ExportedActivePower.AsUnitMeasure();

            if (maxDemandImpTime != DateTime.MinValue)
            {
                valuesForReading.ImportedActivePeakPower.SetValue(maxDemandImp);
                valuesForReading.ImportedActivePeakPower.Timestamp = maxDemandImpTime;
            }
            else
            {
                valuesForReading.ImportedActivePeakPower.Value = 0;
            }
            valuesForReading.ImportedActivePeakPower.UnitMeasure = DeviceMeasureKind.ImportedActivePower.AsUnitMeasure();
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);

            valuesForReading.ExportedActivePeakPower.Invalidate(exInvalidate);
            valuesForReading.ImportedActivePeakPower.Invalidate(exInvalidate);
        }
    }
}
