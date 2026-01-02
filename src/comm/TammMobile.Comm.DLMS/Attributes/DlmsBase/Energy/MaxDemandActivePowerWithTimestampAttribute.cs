using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy
{
    public abstract class MaxDemandActivePowerWithTimestampAttribute : DLMSAttribute<(double, DateTime)>
    {
        public MaxDemandActivePowerWithTimestampAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected abstract UnitMeasure GetDeviceUnitMeasure();

        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsData = value as DlmsData[];
            DlmsStruct dlmsStruct = (DlmsStruct)dlmsData[0];

            double power = Convert.ToUInt16(dlmsStruct.Value[0].Value, CultureInfo.InvariantCulture);
            byte[] timestamp = (byte[])dlmsStruct.Value[2].Value;

            ushort year = (ushort)((timestamp[0] << 8) | timestamp[1]);
            byte month = timestamp[2];
            byte day = timestamp[3];
            byte hour = timestamp[5];
            byte minute = timestamp[6];
            var dtPower = new DateTime(year, month, day, hour, minute, 0);

            SetValue((power, dtPower));
        }

        public override (double, DateTime) Value { get; protected set; }
    }
}