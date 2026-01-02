using TammMobile.Comm.IEC21.Types.Readings.Events;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Readings
{
    public class IEC21MetersitEventLogbookAttribute : IEC21TMDeviceField<IEC21EventLogbookMetersitCaptureObjects>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        public IEC21MetersitEventLogbookAttribute(ITMDevice device)
            : base("9000", null, device, SupportedModelParams)
        {
        }

        public IEC21MetersitEventLogbookAttribute(string registerArgument, ITMDevice device) : base("9000", registerArgument, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitEventLogbookAttribute), SupportedModelParams);
        }

        public override IEC21EventLogbookMetersitCaptureObjects Value { get; protected set; }

        protected override void OnAcquireValue(string[] value)
        {
            if (value is null || value[0].IsNullOrEmpty())
                SetValue(null);
            else
            {
                var captureObjects = new IEC21EventLogbookMetersitCaptureObjects();

                captureObjects.SetData(value, Device.Model.DefaultScaler, Device.Logger);

                SetValue(captureObjects);
            }
        }
    }
}
