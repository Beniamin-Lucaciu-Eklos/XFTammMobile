using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tsm;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLSensor1Attribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLSensor1Attribute(IDevice device)
            : this(203, 5, ModbusSlave.Slave2, device)
        {
        }

        public MiniDLSensor1Attribute(ushort address, ushort count, ModbusSlave slave, IDevice device)
            : base(address, count, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLSensor1Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            string[] content = ((System.Collections.IEnumerable)value)
                               .Cast<object>()
                               .Select(x => x.ToString())
                               .ToArray();

            short tipo = short.Parse(content[0], CultureInfo.InvariantCulture);
            float fval = float.Parse(content[1], CultureInfo.InvariantCulture);

            if (tipo != 0)
                this.Value = fval.ToString(CultureInfo.InvariantCulture);
            else
                this.Value = TammMobile.Resources.ResourcesHelper.GetResourceString("SensorOff");
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
        }
    }
}
