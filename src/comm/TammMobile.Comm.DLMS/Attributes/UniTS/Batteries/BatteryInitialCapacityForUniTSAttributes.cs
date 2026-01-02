using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Batteries
{
    public abstract class BatteryInitialCapacityBaseForUniTSAttribute : DLMSUIntAttribute
    {
        public BatteryInitialCapacityBaseForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                                            MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected abstract DeviceBattery WorkingBattery { get; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            BatteryInfo batteryInfo = valuesForWriting.BatteryChangeSettings.Value[WorkingBattery];
            SetValue((uint)batteryInfo.InitialCapacity.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (WorkingBattery == DeviceBattery.Battery0)
            {
                EnsureBattery0ValuesForReadings(valuesForReading);
                valuesForReading.Battery0.Value.InitialCapacity = (int?)Value;
            }
            else if (WorkingBattery == DeviceBattery.Battery1)
            {
                EnsureBattery1ValuesForReadings(valuesForReading);
                valuesForReading.Battery1.Value.InitialCapacity = (int?)Value;
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (WorkingBattery == DeviceBattery.Battery0)
            {
                EnsureBattery0ValuesForReadings(valuesForReading);
                valuesForReading.Battery0.Value.InitialCapacity = valuesForWriting.BatteryChangeSettings.Value[WorkingBattery].InitialCapacity;
            }
            else if (WorkingBattery == DeviceBattery.Battery1)
            {
                EnsureBattery1ValuesForReadings(valuesForReading);
                valuesForReading.Battery1.Value.InitialCapacity = valuesForWriting.BatteryChangeSettings.Value[WorkingBattery].InitialCapacity;
            }
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            if (WorkingBattery == DeviceBattery.Battery0)
            {
                EnsureBattery0ValuesForReadings(valuesForReading);
                valuesForReading.Battery0.Invalidate();
            }
            else if (WorkingBattery == DeviceBattery.Battery1)
            {
                EnsureBattery1ValuesForReadings(valuesForReading);
                valuesForReading.Battery1.Invalidate();
            }
        }

        private void EnsureBattery0ValuesForReadings(IDeviceValues valuesForReading)
        {
            if (valuesForReading.Battery0.Value is null)
                valuesForReading.Battery0.SetValue(new BatteryInfo());
        }

        private void EnsureBattery1ValuesForReadings(IDeviceValues valuesForReading)
        {
            if (valuesForReading.Battery1.Value is null)
                valuesForReading.Battery1.SetValue(new BatteryInfo());
        }
    }

    public class Battery0InitialCapacityForUniTSAttribute : BatteryInitialCapacityBaseForUniTSAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_0 };

        public Battery0InitialCapacityForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 6, 4, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery0InitialCapacityForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DeviceBattery WorkingBattery { get { return DeviceBattery.Battery0; } }
    }

    public class Battery1InitialCapacityForUniTSAttribute : BatteryInitialCapacityBaseForUniTSAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_1 };

        public Battery1InitialCapacityForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 96, 6, 4, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery1InitialCapacityForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DeviceBattery WorkingBattery { get { return DeviceBattery.Battery1; } }
    }
}