using TammMobile.Comm.IEC21.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;

namespace TammMobile.Comm.IEC21
{
    public static class IEC21OperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelKind modelKind)
        {
            switch (modelKind)
            {
                //case DeviceModelKind.CewePrometer:
                //    return IEC21CewePometerDeviceOperationMap.Instance;

                case DeviceModelKind.IskraMT831:
                case DeviceModelKind.IskraMT851:
                case DeviceModelKind.IskraMT860:
                    return IEC21IskraDeviceOperationMap.Instance;

                case DeviceModelKind.EmhLZQJ:
                    return IEC21EmhDeviceOperationMap.Instance;

                case DeviceModelKind.Siemens7E:
                    return IEC21SiemensDeviceOperationMap.Instance;

                case DeviceModelKind.ElsterA1700:
                    return IEC21ElsterDeviceOperationMap.Instance;

                case DeviceModelKind.LandisGyrZmdIec:
                    return IEC21LandisGyrIecDeviceOperationMap.Instance;

                default:
                    return IEC21MetersitDeviceOperationMap.Instance;
            }
        }
    }
}
