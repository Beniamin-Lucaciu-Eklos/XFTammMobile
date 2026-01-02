using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types.DroneKompact;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Enigma.Attributes.DroneKompact
{
    public class SettingsModeAndPowerModeAttribute : EnigmaFieldBase<SettingsModeAndPowerModeStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { /*ModelParam.EnigmaDroneKompact*/ };

        public SettingsModeAndPowerModeAttribute()
            : this(null)
        {
        }

        public SettingsModeAndPowerModeAttribute(IDevice device)
            : base(0x96, TMDeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new SettingsModeAndPowerModeStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(SettingsModeAndPowerModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaValues = valuesForReading.Enigma;

            //EX999DK Actually not implemented for DK
            //DoSafe(() => enigmaValues.DeviceWorkingModeValue.SetValue((EnigmaDeviceWorkingModeValue)Value.QDeviceWorkingMode.Value),
            //    ex => enigmaValues.DeviceWorkingModeValue.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => enigmaValues.PowerSupplyModeValue.SetValue((EnigmaPowerSupplyModeValues)Value.QDevicePowerSupplyMode.Value),
            //    ex => enigmaValues.PowerSupplyModeValue.Invalidate(ex));
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            //EX999DK Actually not implemented for DK
            //if (enigmaForWriting.DeviceWorkingModeValue.Value != enigmaForReading.DeviceWorkingModeValue.Value)
            //    Value.QDeviceWorkingMode.Value = ConvertDeviceWorkingModeValueToByte(enigmaForWriting.DeviceWorkingModeValue.Value);

            //EX999DK Actually not implemented for DK
            //if (enigmaForWriting.PowerSupplyModeValue.Value != enigmaForReading.PowerSupplyModeValue.Value)
            //    Value.QDevicePowerSupplyMode.Value = ConvertPowerSupplyModeValueToByte(enigmaForWriting.PowerSupplyModeValue.Value);

            SetValue(Value);
        }

        private byte ConvertDeviceWorkingModeValueToByte(EnigmaDeviceWorkingModeValue value)
        {
            switch (value)
            {
                case EnigmaDeviceWorkingModeValue.Realtime:
                    return 1;
                case EnigmaDeviceWorkingModeValue.Normal:
                default:
                    return 0;
            }
        }

        private byte ConvertPowerSupplyModeValueToByte(EnigmaPowerSupplyModeValue value)
        {
            switch (value)
            {
                case EnigmaPowerSupplyModeValue.ExternalPowerSupply:
                    return 1;
                case EnigmaPowerSupplyModeValue.Battery:
                default:
                    return 0;
            }
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            //EX999DK Actually not implemented for DK
            //if (Value.QDeviceWorkingMode.IsValueTouched())
            //    enigmaForReading.DeviceWorkingModeValue.SetValue(enigmaForWriting.DeviceWorkingModeValue.Value, enigmaForWriting.DeviceWorkingModeValue.ValueException);

            //EX999DK Actually not implemented for DK
            //if (Value.QDevicePowerSupplyMode.IsValueTouched())
            //    enigmaForReading.PowerSupplyModeValue.SetValue(enigmaForWriting.PowerSupplyModeValue.Value, enigmaForWriting.PowerSupplyModeValue.ValueException);
        }

        public override SettingsModeAndPowerModeStructure Value { get; protected set; }
    }
}
