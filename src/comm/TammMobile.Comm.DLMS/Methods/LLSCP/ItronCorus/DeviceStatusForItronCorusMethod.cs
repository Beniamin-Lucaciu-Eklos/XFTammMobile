using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.LLSCP.ItronCorus.General
{
    public class DeviceStatusForItronCorusMethod : DeviceStatusMethod
    {
        public DeviceStatusForItronCorusMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 10, 0, 12, 255 }, 9, 1, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForItronCorusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DeviceStatus actualStatus = valuesForReading.Status.Value;
            DeviceStatus newStatus = valuesForWriting.Status.Value;

            if (actualStatus == DeviceStatus.InError)
                throw new ArgumentException("Actual Value not specified");

            if (newStatus == DeviceStatus.InError)
                throw new ArgumentException("New Value not specified");

            ushort scriptID = 0;

            if (newStatus == DeviceStatus.Normal)
            {
                if (actualStatus == DeviceStatus.Maintenance)
                    scriptID = 2;
                else
                    throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));

            }
            else if (newStatus == DeviceStatus.Maintenance)
            {
                if (actualStatus == DeviceStatus.Normal)
                    scriptID = 1;
                else
                    throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));
            }
            else
            {
                throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));
            }

            ActualStatus = actualStatus;
            NewStatus = newStatus;
            SetValue(scriptID);
        }

        public  DeviceStatus ActualStatus { get; set; }

        public DeviceStatus NewStatus { get; set; }
    }
}