using TammMobile.Core.Data;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace TammMobile.Core.Devices
{
    public static class TMDeviceExtensions
    {
        //TMBL Device Keys Filters
        public static DeviceSecurityKeysV1WfmFilters GetSecurityKeyFilters(this ITMDevice device)
        {
            var filters = new DeviceSecurityKeysV1WfmFilters
            {
                ForceDefaultKeys = new TrnBooleanFilter(false)
            };

            switch (device.Model.Protocol)
            {
                case TammMobileDeviceProtocolKind.Ctr:
                    filters.SupplyPointCode = new TrnStringFilter(device.SupplyPointCode.Value);
                    filters.RemoteReadingId = new TrnStringFilter(MdmWebApiMappingHelper.DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(device.SerialNumber.Value, device.SupplyPointCode?.Value, device.Model));
                    filters.Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>
                    (
                        MdmSecurityKeyKind.Management,
                        MdmSecurityKeyKind.Guarantor,
                        MdmSecurityKeyKind.Password
                    );
                    break;

                case TammMobileDeviceProtocolKind.EnelSmpr:
                    filters = EnelHelper.GetSecurityKeyFilters(device.SerialNumber.Value);
                    break;

                default:
                    if (device.Model.Kind != DeviceModelKind.LandisGyrZmdDlms)
                    {
                        filters.DeviceSerialNumber = new TrnStringFilter(MdmWebApiMappingHelper.DeviceSerialNumberToMdmSerialNumber(device.SerialNumber.Value, device.Model));
                        filters.RemoteReadingId = new TrnStringFilter(MdmWebApiMappingHelper.DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(device.SerialNumber.Value, device.SupplyPointCode?.Value,device.Model));
                    }
                    else
                    {
                        filters.RemoteReadingId = new TrnStringFilter(MdmWebApiMappingHelper.DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(device.SerialNumber.Value, device.SupplyPointCode?.Value, device.Model));
                    }

                    filters.Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>
                    (
                        MdmSecurityKeyKind.Installer,
                        MdmSecurityKeyKind.Management,
                        MdmSecurityKeyKind.Password
                    );
                    break;
            }

            return filters;
        }
    }
}
