using TammMobile.Comm.Modbus.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Batteries
{
    public abstract class MiniDLBatteryRemainBaseAttribute : ModbusNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLBatteryRemainBaseAttribute(ushort address, IDevice device)
            : base(address, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        protected long ValueInSecondsByFirmwareVersion(ITMDeviceData values)
        {
            bool isAncientFirmwareH = values.FirmwareVersionHAsBytes.Value.IsFirmwareVersionSmallerThan(new byte[] { 10, 1 });
            bool isAncientFirmwareL = values.FirmwareVersionLAsBytes.Value.IsFirmwareVersionSmallerThan(new byte[] { 5, 1 });

            long valueInSeconds;
            if (isAncientFirmwareH || isAncientFirmwareL)
            {
                valueInSeconds = Value * 3600;
            }
            else
            {
                valueInSeconds = Value * 3600 * 24;
            }

            return valueInSeconds;
        }

        protected override abstract void OnAcknowledgeReading(ITMDeviceData valuesForReading);

        protected override abstract void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading);

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}