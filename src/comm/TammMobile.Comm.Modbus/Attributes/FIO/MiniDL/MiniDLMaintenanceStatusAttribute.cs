using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLMaintenanceStatusAttribute : ModbusNumericAttribute<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLMaintenanceStatusAttribute(IDevice device)
            : base(241, 1, ModbusSlave.Slave1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLMaintenanceStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            TMDeviceStatus status = Value == 0 ? TMDeviceStatus.Normal: TMDeviceStatus.Maintenance;
            valuesForReading.Status.SetValue(status, this.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}
