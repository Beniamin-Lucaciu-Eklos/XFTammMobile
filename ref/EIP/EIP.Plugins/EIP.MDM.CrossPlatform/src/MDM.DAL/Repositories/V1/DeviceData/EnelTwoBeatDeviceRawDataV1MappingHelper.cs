using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData
{
    public static class EnelTwoBeatDeviceRawDataV1MappingHelper
    {
        public static string MapReachabilityStatusToMdmValue(string rawValue)
        {
            string[] rawValues = rawValue.SafeSplit(TrnSeparators.PropertiesSeparator);

            if (rawValues?.Length < 2)
                throw new ArgumentException(nameof(rawValue));

            string valueForStatus = rawValues[0] == EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusReacheable ? MdmDeviceDataReachabilityStatus.Reacheable.GetDbValue() : MdmDeviceDataReachabilityStatus.Unreacheable.GetDbValue();

            string valueForCommissioningDate = rawValues[1];

            Func<int, string> getAdditionalValueOrDefault = (index) =>
            {
                return rawValues.Length > index ? rawValues[index] : string.Empty;
            };

            string value = $"{valueForStatus}{TrnSeparators.PropertiesSeparator}{valueForCommissioningDate}{TrnSeparators.PropertiesSeparator}{getAdditionalValueOrDefault(2)}{TrnSeparators.PropertiesSeparator}{getAdditionalValueOrDefault(3)}{TrnSeparators.PropertiesSeparator}{getAdditionalValueOrDefault(4)}";

            return value;
        }

        public static string MapInstallationStatusToMdmValue(string rawValue)
        {
            string[] rawValues = rawValue.SafeSplit(TrnSeparators.PropertiesSeparator);

            if (rawValues?.Length < 2)
                throw new ArgumentException(nameof(rawValue));

            string valueForStatus = rawValues[0] == EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusInstalled ? MdmDeviceDataInstallationStatus.Installed.GetDbValue() : MdmDeviceDataInstallationStatus.Removed.GetDbValue();

            string valueForCommissioningDate = rawValues[1];

            Func<int, string> getAdditionalValueOrDefault = (index) =>
            {
                return rawValues.Length > index ? rawValues[index] : string.Empty;
            };

            string value = $"{valueForStatus}{TrnSeparators.PropertiesSeparator}{valueForCommissioningDate}{TrnSeparators.PropertiesSeparator}{getAdditionalValueOrDefault(2)}{TrnSeparators.PropertiesSeparator}{getAdditionalValueOrDefault(3)}{TrnSeparators.PropertiesSeparator}{getAdditionalValueOrDefault(4)}";

            return value;
        }
    }
}