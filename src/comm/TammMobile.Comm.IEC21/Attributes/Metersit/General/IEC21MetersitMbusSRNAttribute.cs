using System;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitMbusSRNAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SERIAL_NUMBER_METERSIT_MBUS };

        public IEC21MetersitMbusSRNAttribute(ITMDevice device)
            : base("7001", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitMbusSRNAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            try
            {
                base.OnAcquireValue(value);

                SetValue(IEC21MetersitHelper.ConvertToMetersitMbusLdn(Value));
            }
            catch (Exception ex)
            {
                _ = ex;

                //Non rilanciare eccezione volutamente: questo registro se leggibile deve sovrascrivere quello classico della matricola
                //Il costruttore dice sia sempre accessibile ma se così non fosse bloccherebbe inutilmente 
                //la comunicazione col meter
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (!Value.IsNullOrWhiteSpace())
                valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do
        }
    }
}