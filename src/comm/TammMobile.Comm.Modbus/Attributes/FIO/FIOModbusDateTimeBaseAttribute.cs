using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO
{
    public abstract class FIOModbusDateTimeBaseAttribute : ModbusAttribute<DateTime>
    {
        public FIOModbusDateTimeBaseAttribute(ushort address, ModbusSlave slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, 6, slave, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            int year, month, day, hours, minutes, seconds;

            string[] content = ((System.Collections.IEnumerable)value)
                                .Cast<object>()
                                .Select(x => x.ToString())
                                .ToArray();

            year = int.Parse(content[0], CultureInfo.InvariantCulture);
            month = int.Parse(content[1], CultureInfo.InvariantCulture);
            day = int.Parse(content[2], CultureInfo.InvariantCulture);
            hours = int.Parse(content[3], CultureInfo.InvariantCulture);
            minutes = int.Parse(content[4], CultureInfo.InvariantCulture);
            seconds = int.Parse(content[5], CultureInfo.InvariantCulture);

            Value = new DateTime(year, month, day, hours, minutes, seconds);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.DateTime; } }

        public override DateTime Value { get; protected set; }
    }
}