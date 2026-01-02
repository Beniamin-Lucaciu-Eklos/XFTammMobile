using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading
{
    public abstract class LoadProfileCaptureObjectForActarisAttribute : DLMSAttribute<DeviceSearchCriteria<DateTime>>
    {
        public LoadProfileCaptureObjectForActarisAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParam)
            : base(obis, classId, id, device, microOpeParam, modelParam)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
        }

        public DeviceMeasuresSearchResult GetSearchResult() => BuildResult();

        protected abstract DeviceMeasuresSearchResult BuildResult();

        public override DeviceSearchCriteria<DateTime> Value { get; protected set; }
    }
}
