using TammMobile.Comm.Dlms.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;

namespace TammMobile.Comm.Dlms
{
    public static class DLMSOperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelKind modelKind, DeviceModelVersionKind modelVersion)
        {
            switch (modelKind)
            {
                case DeviceModelKind.DigicomGateway:
                //case DeviceModelKind.TiesseGateway:
                //case DeviceModelKind.MenowattGateway:
                //case DeviceModelKind.TerranovaGateway:
                    return DLMSUniTSGatewayDeviceOperationMap.Instance;

                case DeviceModelKind.ItronGallusCell:
                    return DLMSItronGallusDeviceOperationMap.Instance;

                case DeviceModelKind.ItronGallusSvg:
                    {
                        if (modelVersion == DeviceModelVersionKind.ItronGallusSVGR1)
                            return DLMSItronRF1sVGDeviceOperationMap.Instance;
                        else
                            return DLMSItronGallusSVGR2DeviceOperationMap.Instance;
                    }

                case DeviceModelKind.ItronRf1Svg:
                    return DLMSItronRF1sVGDeviceOperationMap.Instance;

                case DeviceModelKind.ItronCorus:
                    return DLMSItronCorusDeviceOperationMap.Instance;

                case DeviceModelKind.IskraMT880:
                    return DLMSIskraMT880DeviceOperationMap.Instance;

                case DeviceModelKind.ActarisSL7000:
                    return DLMSActarisSL7000DeviceOperationMap.Instance;

                case DeviceModelKind.LandisGyrZmdDlms:
                    return DLMSLandisGyrZMDDeviceOperationMap.Instance;

                case DeviceModelKind.AemEus169:
                case DeviceModelKind.AemEus2169:
                case DeviceModelKind.AemEusGsm:
                    return DLMSUniTSAemEusDeviceOperationMap.Instance;

                case DeviceModelKind.FiorentiniSsmIcon250Lte:
                    return DLMSFiorentiniSSMIcon250LteDeviceOperationMap.Instance;

                case DeviceModelKind.MetersitDomusNext169Dlms:
                case DeviceModelKind.MetersitDomusNextGprsDlms:
                case DeviceModelKind.MetersitDomusNextNBIoTDlms:
                    return DLMSUniTSMetersitDomusNextDeviceOperationMap.Instance;

                default:
                    return DLMSUniTS_11_12_DeviceOperationMap.Instance;
            }
        }
    }
}
