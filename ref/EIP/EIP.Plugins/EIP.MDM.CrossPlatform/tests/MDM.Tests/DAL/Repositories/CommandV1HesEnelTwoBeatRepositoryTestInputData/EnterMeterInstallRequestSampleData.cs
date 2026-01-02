using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnterMeterInstallRequestSampleData
    {
        public static readonly DateTime DefaultWorkForceExecutionTimestamp = new DateTime(2019, 10, 1, 0, 0, 0);

        public string CompanyInternalId { get; set; }

        public string SupplyPointCode { get; set; }

        public string MeterSerialNumber { get; set; }

        public string DeviceId { get; set; }

        public string TariffCode { get; set; }

        public string StatusWord { get; set; }

        public string ExtendedStatusWord { get; set; }

        public string HwVersion { get; set; }

        public string SwVersion { get; set; }

        public string SwVersion2 { get; set; }

        public string FixedSwVersion { get; set; }

        public uint? LoadProfileSamplingFrequency { get; set; }

        public string CalendarCode { get; set; }

        public bool? DisconnectableSupply { get; set; }

        public uint? ReadingDay { get; set; }

        public uint? ReadingMonth { get; set; }

        public uint? ReadingRecurrence { get; set; }

        public bool? BidirectionalSupply { get; set; }

        public string GeographicalAreaCode { get; set; }

        public DateTime? WorkForceExecutionTimestamp { get; set; }

        public MdmNetworkConnectionKind? NetworkConnection { get; set; }

        public MdmNetworkVoltageKind? NetworkVoltage { get; set; }

        public Type ExpectedType { get; set; }

        public MdmDeviceStatusKind? DeviceStatus { get; set; }
    }

    public class EnterMeterInstallCheckData
    {
        public string InstallationType { get; set; }
        public installMeterRequestTechnology1_3 Technology { get; set; }
    }

    public class EnterMeterInstallCheckData1_4
    {
        public string InstallationType { get; set; }
        public installMeterRequestTechnology1_4 Technology { get; set; }
    }

    public class EnterMeterInstallData
    {
        public EnterMeterInstallData() { }

        public EnterMeterInstallData(EnterMeterInstallRequestSampleData request, EnterMeterInstallCheckData check)
        {
            requestData = request;
            checkData = check;
        }

        public EnterMeterInstallCheckData checkData { get; set; }

        public EnterMeterInstallRequestSampleData requestData { get; set; }

    }

    public class EnterMeterInstallData1_4
    {
        public EnterMeterInstallData1_4() { }

        public EnterMeterInstallData1_4(EnterMeterInstallRequestSampleData request, EnterMeterInstallCheckData1_4 check)
        {
            requestData = request;
            checkData = check;
        }

        public EnterMeterInstallCheckData1_4 checkData { get; set; }

        public EnterMeterInstallRequestSampleData requestData { get; set; }

    }

    public class EnterMeterInstallRequestForEnelTwoBeatTheoryData : TheoryData<EnterMeterInstallRequestSampleData>
    {
        public EnterMeterInstallRequestForEnelTwoBeatTheoryData()
        {
            Add(new EnterMeterInstallRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                DeviceId = "a81022d939d7",
                TariffCode = "EDYB3FM",
                StatusWord = "0000000011000000",
                ExtendedStatusWord = "0000000000000000",
                HwVersion = "M21233",
                SwVersion = "62",
                FixedSwVersion = "03",
                LoadProfileSamplingFrequency = 15u,
                CalendarCode = "it_cal",
                DisconnectableSupply = true,
                ReadingDay = 31u,
                ReadingMonth = 1u,
                ReadingRecurrence = 1u,
                BidirectionalSupply = true,
                GeographicalAreaCode = "21008OLT",
                WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                ExpectedType = typeof(InternalCommandHesV1)
            }); //(TestName = "InstallMeter_EnterRequest: Ok parameters");

            Add(new EnterMeterInstallRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                DeviceId = "a81022d939d7",
                TariffCode = "EDYB3FM",
                StatusWord = "1111",
                ExtendedStatusWord = "0000000000000000",
                HwVersion = "M21233",
                SwVersion = "62",
                SwVersion2 = "App2Sw",
                LoadProfileSamplingFrequency = 15u,
                CalendarCode = "it_cal",
                DisconnectableSupply = true,
                ReadingDay = 31u,
                ReadingMonth = 1u,
                ReadingRecurrence = 1u,
                BidirectionalSupply = true,
                GeographicalAreaCode = "21008OLT",
                WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException)
            }); //(TestName = "InstallMeter_EnterRequest: Ko, different StatusWord");
        }
    }
}
