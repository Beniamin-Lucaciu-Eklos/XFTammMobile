using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Elster.General
{
    public class SerialNumberForElsterAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SERIAL_NUMBER };

        public SerialNumberForElsterAttribute(ITMDevice device)
            : base("798001", "10", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SerialNumberForElsterAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            string serialNumber = null;
            string identification = value[0];

            try
            {
                identification = identification.Replace("(", "").Replace(")", "").Remove(0, 16);

                List<string> hexValuesSplit = new List<string>();

                for (int i = 0; i < identification.Length; i = i + 2)
                {
                    hexValuesSplit.Add(identification[i].ToString() + identification[i + 1].ToString());
                }

                foreach (string hex in hexValuesSplit)
                {
                    int val = Convert.ToInt32(hex, 16);

                    string stringValue = char.ConvertFromUtf32(val);
                    char charValue = (char)val;

                    serialNumber += charValue;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            Value = serialNumber;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }
    }
}
