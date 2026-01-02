using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;
using Terranova.Tamm.Protocols.MeterBus;
using Terranova.Tamm.Protocols.MeterBus.Water;
using Tsm.Oms;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Protocols.MeterBus
{
    public class OmsTester : TslTester
    {
        private static readonly byte[] SampleRawFrame = "1E44A511830140017B077A9F2B1005396BD179CB5E7C61BEC4BB0AB363BBA1".ParseHexStringAsByteArray();
        private static readonly byte[] SampleClearFrame = "1E44A511830140017B077A9F2B10052F2F0413DA03000002FD1710002F2F2F".ParseHexStringAsByteArray();
        private static readonly string SampleKey = "768D328F2C658EBDE4666BB8BB7C69F7";

        [Fact]
        public void TestExtractOmsInfo()
        {
            IOmsParser parser = new OmsParser();

            OmsData omsData = parser.ExtractOmsInfo(SampleRawFrame);

            Assert.False(omsData.IsClearFrame);
        }

        [Fact]
        public void TestDecrypt()
        {
            IOmsParser parser = new OmsParser();

            byte[] decryptedFrame = parser.Decrypt(SampleRawFrame, SampleKey);

            Assert.Equal(SampleClearFrame, decryptedFrame);
        }

        [Fact]
        public void TestExtractWaterData()
        {
            IOmsParser parser = new OmsParser();

            string serialNumber = "sampleSerialNumber";
            DateTime? receivedTimestamp = DateTime.Now;

            WaterMeterBusData waterData = parser.GetWaterData(serialNumber, receivedTimestamp, SampleClearFrame);

            Assert.Equal(0.986, Math.Round(waterData.Totalizer.Value, 3));
        }
    }
}
