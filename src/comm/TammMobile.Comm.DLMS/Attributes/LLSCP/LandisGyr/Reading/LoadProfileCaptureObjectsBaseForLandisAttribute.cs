using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading
{
    public abstract class LoadProfileCaptureObjectsBaseForLandisAttribute : DLMSAttribute<DeviceSearchCriteria<DateTime>>
    {
        public LoadProfileCaptureObjectsBaseForLandisAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParam)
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
