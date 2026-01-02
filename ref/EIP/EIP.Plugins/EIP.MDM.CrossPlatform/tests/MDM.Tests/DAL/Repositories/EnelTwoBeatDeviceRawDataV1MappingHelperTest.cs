using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.Tamm.Abstractions.Devices;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnelTwoBeatDeviceRawDataV1MappingHelperTest : MdmParallelTester
    {
        public static IEnumerable<object[]> GetReachabilityStatusToMdmValueData()
        {
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusReacheable, new DateTime(2021, 11, 09, 10, 0, 0), "S", "False", "PLC" };
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusReacheable, new DateTime(2021, 11, 09, 10, 0, 0), null, null, null };
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusUnreacheable, new DateTime(2021, 11, 09, 10, 0, 0), "S", "False", "PLC" };
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusUnreacheable, new DateTime(2021, 11, 09, 10, 0, 0), null, null, null };
        }

        [Theory, MemberData(nameof(GetReachabilityStatusToMdmValueData))]
        public void MapReachabilityStatusToMdmValue(string rawStatus, DateTime timestamp, string lineOfCommunication, string invertedPhaseFlag, string sourceOfCommissioning)
        {
            var rawValue = DeviceRawDataV1MappingHelper.BuildRawReachabilityOrInstallationStatusInfoValue(rawStatus, timestamp, lineOfCommunication, invertedPhaseFlag, sourceOfCommissioning);
            var mdmValue = EnelTwoBeatDeviceRawDataV1MappingHelper.MapReachabilityStatusToMdmValue(rawValue);

            var mdmStatus = rawStatus == EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusReacheable ? MdmDeviceDataReachabilityStatus.Reacheable.GetDbValue() : MdmDeviceDataReachabilityStatus.Unreacheable.GetDbValue();

            AssertTrue(mdmValue == string.Join(TrnSeparators.PropertiesSeparator, mdmStatus, timestamp.PackDateTimeyyyyMMddHHmmss(), lineOfCommunication, invertedPhaseFlag, sourceOfCommissioning));
        }

        public static IEnumerable<object[]> GetInstallationStatusToMdmValueData()
        {
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusInstalled, new DateTime(2021, 11, 09, 10, 0, 0), "S", "False", "PLC" };
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusInstalled, new DateTime(2021, 11, 09, 10, 0, 0), null, null, null };
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusRemoved, new DateTime(2021, 11, 09, 10, 0, 0), "S", "False", "PLC" };
            yield return new object[] { EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusRemoved, new DateTime(2021, 11, 09, 10, 0, 0), null, null, null };
        }

        [Theory, MemberData(nameof(GetInstallationStatusToMdmValueData))]
        public void MapInstallationStatusToMdmValue(string rawStatus, DateTime timestamp, string lineOfCommunication, string invertedPhaseFlag, string sourceOfCommissioning)
        {
            var rawValue = DeviceRawDataV1MappingHelper.BuildRawReachabilityOrInstallationStatusInfoValue(rawStatus, timestamp, lineOfCommunication, invertedPhaseFlag, sourceOfCommissioning);
            var mdmValue = EnelTwoBeatDeviceRawDataV1MappingHelper.MapInstallationStatusToMdmValue(rawValue);

            var mdmStatus = rawStatus == EnelTwoBeatV1XmlMappingHelper.CommissioningMeterStatusInstalled ? MdmDeviceDataInstallationStatus.Installed.GetDbValue() : MdmDeviceDataInstallationStatus.Removed.GetDbValue();

            AssertTrue(mdmValue == string.Join(TrnSeparators.PropertiesSeparator, mdmStatus, timestamp.PackDateTimeyyyyMMddHHmmss(), lineOfCommunication, invertedPhaseFlag, sourceOfCommissioning));
        }
    }
}
