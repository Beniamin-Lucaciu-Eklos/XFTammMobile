using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnterMeterUpdateRequestSampleData
    {
        public static readonly DateTime DefaultWorkForceExecutionTimestamp = new DateTime(2019, 10, 1, 0, 0, 0);

        public string CompanyInternalId { get; set; }

        public string SupplyPointCode { get; set; }

        public string MeterSerialNumber { get; set; }

        public string TariffCode { get; set; }

        public string StatusWord { get; set; }

        public string ExtendedStatusWord { get; set; }

        public string ExtendedStatusWord2 { get; set; }

        public string ExtendedStatusWord3 { get; set; }

        public string HwVersion { get; set; }

        public string SwVersion { get; set; }

        public string FixedSwVersion { get; set; }

        public uint? LoadProfileSamplingFrequency { get; set; }

        public string CalendarCode { get; set; }

        public bool? DisconnectableSupply { get; set; }

        public uint? ReadingDay { get; set; }

        public uint? ReadingMonth { get; set; }

        public uint? ReadingRecurrence { get; set; }

        public bool? BidirectionalSupply { get; set; }

        public DateTime? WorkForceExecutionTimestamp { get; set; }

        public Type ExpectedType { get; set; }

        //public static IEnumerable<object[]> Parameters =>
        //new List<object[]>
        //{
        //    new object[] {"00D4", "IT005E00053283", "08T9M5C2416604029", "EDYB3FM", "0000000011000000", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, WorkForceExecutionTimestamp, typeof(InternalCommandHesV1) }, // TestName = "UpdateMeter_EnterRequest: Ok parameters"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", "EDYB3FM", "1111", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, WorkForceExecutionTimestamp, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "UpdateMeter_EnterRequest: Ko parameters"
        //    new object[] { "00D4", "IT005E00053283", null, "EDYB3FM", "0000000011000000", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, WorkForceExecutionTimestamp, typeof(System.Xml.Schema.XmlSchemaValidationException) }, // TestName = "UpdateMeter_EnterRequest: missing SerialNumber"
        //};
    }

    public class EnterMeterUpdateRequestTheoryData : TheoryData<EnterMeterUpdateRequestSampleData>
    {
        public EnterMeterUpdateRequestTheoryData()
        {
            Add(new EnterMeterUpdateRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                TariffCode = "EDYB3FM",
                StatusWord = "0000000011000000",
                ExtendedStatusWord = "0000000000000000",
                ExtendedStatusWord2 = "1000000000000000",
                ExtendedStatusWord3 = "0000000000000001",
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
                WorkForceExecutionTimestamp = EnterMeterUpdateRequestSampleData.DefaultWorkForceExecutionTimestamp,
                ExpectedType = typeof(InternalCommandHesV1)
            });// TestName = "UpdateMeter_EnterRequest: Ok parameters"

            Add(new EnterMeterUpdateRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                TariffCode = "EDYB3FM",
                StatusWord = "1111",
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
                WorkForceExecutionTimestamp = EnterMeterUpdateRequestSampleData.DefaultWorkForceExecutionTimestamp,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException)
            });// TestName = "UpdateMeter_EnterRequest: Ko parameters"

            Add(new EnterMeterUpdateRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = null,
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
                WorkForceExecutionTimestamp = EnterMeterUpdateRequestSampleData.DefaultWorkForceExecutionTimestamp,
                ExpectedType = typeof(System.Xml.Schema.XmlSchemaValidationException)
            });// TestName = "UpdateMeter_EnterRequest: missing SerialNumber"

        }
    }
}
