using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class StandardHesIntegrationV1XmlRepositoryTest : MdmParallelTester
    {
        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingPublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/readings/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/readings/publishes/1.0 ReadingPublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:Readings>    <tm:Reading      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>      <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>      <tm:Type>Daily</tm:Type>      <tm:Values>210$10$20$30$40$50$60</tm:Values>      <tm:Validity>Valid</tm:Validity>      <tm:Origin>Spontaneous</tm:Origin>    </tm:Reading>    <tm:Reading      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Timestamp>2023-01-01T09:30:15</tm:Timestamp>      <tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity>      <tm:Type>Instantaneous</tm:Type>      <tm:Values>310$10$20$30$40$50$160</tm:Values>      <tm:Validity>Invalid</tm:Validity>    </tm:Reading>  </tm:Readings></tm:ReadingPublish>")]
        public void StandardHesIntegrationXml_ParsePublishReading_Success(string publishReading)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                StandardHesIntegrationV1XmlRepository repo = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                List<InternalReadingRawDataV1> readings = repo.ParsePublishReading(publishReading);

                Assert.True(readings?.Count == 2, "Expected 2 readings");
                Assert.True(readings.All(x => x.DeviceSerialNumber == "14T9M5C0000000001"), "Expected device serial number 14T9M5C0000000001");
                Assert.True(readings.Where(x => x.ReadingType == MdmReadingType.Instantaneous).Count() == 1, "One istantaneous reading expected");
                Assert.True(readings.Where(x => x.ReadingType == MdmReadingType.Daily).Count() == 1, "One daily reading expected");
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingPublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/readings/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/readings/publishes/1.0 ReadingPublish-1.0.xsd\">  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>RE01</tm:ErrorCode>  <tm:ErrorMessage>General Publish Error</tm:ErrorMessage></tm:ReadingPublish>")]
        public void StandardHesIntegrationXml_ParsePublishReading_Failed(string publishReading)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                StandardHesIntegrationV1XmlRepository repo = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                List<InternalReadingRawDataV1> readings = repo.ParsePublishReading(publishReading);

                Assert.True(readings == null, "Expected no readings");
            }
        }

        [Theory]
        [InlineData("3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$1|2$3|0$3|0$3|0$3|0$3|0$3|0$4|0$2|1$3|0$3|0$3|0$3|0$2|1$2|2$3|0$3|0$3|0$2|2$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0")]
        public void StandardHesIntegrationXml_ParseLoadProfileSample(string loadProfileSample)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                StringBuilder computed = new StringBuilder();

                int hour = 0;
                int sampleNum = 0;

                string[] samples = loadProfileSample.Split(new char[] { '$' });
                foreach (string sample in samples)
                {
                    computed.Append($"Hour {hour} - Minute {sampleNum}: ");

                    List<string> valueAndValidity = sample.Split(new char[] { '|' }).ToList();
                    if (valueAndValidity.Count < 2)
                    {
                        computed.Append($"NO SAMPLE");
                    }
                    else
                    {
                        computed.Append($"Value: {valueAndValidity[0]} - Validity: {StandardHesIntegrationV1XmlMappingHelper.MapLoadProfilesSampleValidity(valueAndValidity[1])} ({valueAndValidity[1]})");
                    }

                    sampleNum += 15;
                    if (sampleNum == 75)
                    {
                        hour++;
                        sampleNum = 15;
                    }

                    computed.Append(Environment.NewLine);
                }

                uow.Logger.WriteDebug($"Parsing sample:{Environment.NewLine}{loadProfileSample}");
                uow.Logger.WriteDebug($"Computed sample result:{Environment.NewLine}{computed.ToString()}");
            }
        }

        [Theory]
        [InlineData(StandardHesIntegrationConstants.PublishLoadProfileQueueName, "loadprofiles/publishes|,")]
        [InlineData(StandardHesIntegrationConstants.PublishReadingsQueueName, "readings/publishes|,")]
        [InlineData(StandardHesIntegrationConstants.PublishReadingsQueueName, "")]
        public void GetXmlMessageVersionForCompanyOfDefault(string queueName, string serverFeaturesRaw)
        {
            var messageVersion = StandardHesIntegrationV1XmlMappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, serverFeaturesRaw);
            Assert.True(messageVersion != StandardHesIntegrationQueueKind.Unknown);
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LoadProfilePublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0 LoadProfilePublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:LoadProfiles>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedReactiveInductiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedReactiveInductiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedReactiveCapacitiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>  </tm:LoadProfiles></tm:LoadProfilePublish>")]
        public void ParsePublishLoadProfile_Success(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    StandardHesIntegrationV1XmlRepository repo = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    List<InternalQuarterHourLoadProfileRawDataV1> rawData = repo.ParsePublishLoadProfile(xmlMessage);

                    Assert.True(rawData?.Count == 4, "Expected 4 load profiles");

                    Assert.All(rawData[0].Checks, ck => Assert.Equal(MdmLoadProfileValidityRawData.Ok, ck));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LoadProfilePublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0 LoadProfilePublish-1.0.xsd\">  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>LP01</tm:ErrorCode>  <tm:ErrorMessage>Info: No file was downloaded from the LVC</tm:ErrorMessage></tm:LoadProfilePublish>")]
        public void ParsePublishLoadProfile_Failed(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    StandardHesIntegrationV1XmlRepository repo = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    List<InternalQuarterHourLoadProfileRawDataV1> rawData = repo.ParsePublishLoadProfile(xmlMessage);

                    Assert.True(rawData == null, "Expected no load profiles");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LoadProfilePublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0 LoadProfilePublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:LoadProfiles>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedReactiveInductiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    </tm:LoadProfiles></tm:LoadProfilePublish>")]
        public void TestReceivingdateLoadProfile(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    StandardHesIntegrationV1XmlRepository repo = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    List<InternalQuarterHourLoadProfileRawDataV1> rawData = repo.ParsePublishLoadProfile(xmlMessage);

                    Assert.True(rawData[0].ReceivingDate > DateTime.MinValue);

                    var quarter = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(rawData[0], uow.Context);

                    Assert.True(rawData[0].ReceivingDate == quarter.DTE);

                    rawData[0].ReceivingDate = DateTime.MinValue;
                    quarter = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(rawData[0], uow.Context);

                    Assert.True(quarter.DTE != DateTime.MinValue);

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> ParsePublishCommissioningForDeviceData_Data()
        {
            yield return new object[] { "(COMM) PublishCommissioning Success", true, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CommissioningPublish tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0 CommissioningPublish-1.0.xsd\"><tm:Outcome>Success</tm:Outcome><tm:CommissioningTimestamp>2023-01-01T09:35:45</tm:CommissioningTimestamp><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:MeterStatus>Installed</tm:MeterStatus><tm:ExecutionTimestamp>2023-01-01T07:31:15</tm:ExecutionTimestamp><tm:LinePhase>R</tm:LinePhase><tm:InvertedPhase>true</tm:InvertedPhase><tm:Source>PLC</tm:Source></tm:CommissioningPublish>" };
            yield return new object[] { "(COMM) PublishCommissioning Failed", false, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CommissioningPublish tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0 CommissioningPublish-1.0.xsd\"><tm:Outcome>Failed</tm:Outcome><tm:CommissioningTimestamp>2023-01-01T09:35:45</tm:CommissioningTimestamp><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:MeterStatus>Installed</tm:MeterStatus><tm:LinePhase>R</tm:LinePhase><tm:InvertedPhase>true</tm:InvertedPhase><tm:Source>PLC</tm:Source><tm:ErrorCode>CO04</tm:ErrorCode><tm:ErrorMessage>Commissioning failed. Wrong meter keys.</tm:ErrorMessage></tm:CommissioningPublish>" };
        }

        [Theory, MemberData(nameof(ParsePublishCommissioningForDeviceData_Data))]
        public void StandardHesIntegrationXml_ParsePublishCommissioningForDeviceData(string testCaseName, bool outcome, string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        StandardHesIntegrationV1XmlRepository repo = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                        var pubblish = repo.ParsePublishCommissioningForDeviceData(xmlMessage);

                        if (pubblish == null)
                            throw new OperationCanceledException("pubblish is null");

                        if ((outcome && pubblish.Count != 1) || (!outcome && pubblish.Count != 0))
                        {
                            throw new OperationCanceledException("invalid pubblish");
                        }
                    }
                    catch (Exception ex)
                    {
                        Assert.Fail($"testCaseName:\"{testCaseName}\" - error: {ex.Message}");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> ParsePublishReadingOrderForReadings_Data()
        {
            yield return new object[] { "(RRO) ReadingOrderPublish Success", true, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderPublish tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/publishes/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/publishes/1.0 ReadingOrderPublish-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome><tm:ReadingOrderInfo><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:ReadingPeriod>LastBillingPeriod</tm:ReadingPeriod><tm:ExternalId>REA-01-01</tm:ExternalId></tm:ReadingOrderInfo><tm:Execution><tm:ExecutionMode>Remote</tm:ExecutionMode><tm:ExecutionTimestamp>2023-01-01T01:12:00</tm:ExecutionTimestamp><tm:Readings><tm:Reading><tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp><tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity><tm:Values>210$10$20$30$40$50$60</tm:Values><tm:Validity>Valid</tm:Validity></tm:Reading><tm:Reading><tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp><tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity><tm:Values>210$10$20$30$40$50$60</tm:Values><tm:Validity>Valid</tm:Validity></tm:Reading></tm:Readings></tm:Execution></tm:ReadingOrderPublish>" };
        }

        [Theory, MemberData(nameof(ParsePublishReadingOrderForReadings_Data))]
        public void StandardHesIntegrationXml_ParsePublishReadingOrderForReadings(string testCaseName, bool outcome, string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        StandardHesIntegrationV1XmlRepository repo = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                        var pubblish = repo.ParsePublishReadingOrderForReadings(xmlMessage);

                        if (pubblish == null)
                            throw new OperationCanceledException("pubblish is null");

                        if ((outcome && pubblish.Count < 1) || (!outcome && pubblish.Count != 0))
                        {
                            throw new OperationCanceledException("invalid pubblish");
                        }
                    }
                    catch (Exception ex)
                    {
                        Assert.Fail($"testCaseName:\"{testCaseName}\" - error: {ex.Message}");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> ParseEnterResponse_Data()
        {
            yield return new object[] { "(CMO) CustomerManagementOrderResponse Success", true, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "<?xml version =\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\"	tm:CompanyCode=\"0001\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0 CustomerManagementOrderResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:CustomerManagementOrderResponse>" };
            yield return new object[] { "(CMO) CustomerManagementOrderResponse Failed", true, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0 CustomerManagementOrderResponse-1.0.xsd\">  <tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE01</tm:ErrorCode><tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:CustomerManagementOrderResponse>" };

            yield return new object[] { "(RRO) ReadingOrderResponse Success", true, StandardHesIntegrationConstants.ReadingOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0 ReadingOrderResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:ReadingOrderResponse>" };
            yield return new object[] { "(RRO) ReadingOrderResponse Failed", true, StandardHesIntegrationConstants.ReadingOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0 ReadingOrderResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE01</tm:ErrorCode><tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:ReadingOrderResponse>" };
            
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryResponse Success", true, StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0 LowVoltageNetworkInventoryResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:LowVoltageNetworkInventoryResponse>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryResponse Failed", true, StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0 LowVoltageNetworkInventoryResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE03</tm:ErrorCode><tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:LowVoltageNetworkInventoryResponse>" };
            
            yield return new object[] { "(MET) MeterResponse Success", true, StandardHesIntegrationConstants.MeterResponseQueueName, "<?xml version =\"1.0\" encoding=\"UTF-8\"?><tm:MeterResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0 MeterResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:MeterResponse>" };
            yield return new object[] { "(MET) MeterResponse Failed", true, StandardHesIntegrationConstants.MeterResponseQueueName, "<?xml version =\"1.0\" encoding=\"UTF-8\"?><tm:MeterResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0 MeterResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE03</tm:ErrorCode><tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:MeterResponse>" };

            yield return new object[] { "(UOP) OperatorResponse Success", true, StandardHesIntegrationConstants.OperationalUnitResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperationalUnitResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0 OperationalUnitResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:OperationalUnitResponse>" };
            yield return new object[] { "(UOP) OperatorResponse Failed", true, StandardHesIntegrationConstants.OperationalUnitResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperationalUnitResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0 OperationalUnitResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE03</tm:ErrorCode><tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:OperationalUnitResponse>" };

            yield return new object[] { "(OPE) OperatorResponse Success", true, StandardHesIntegrationConstants.OperatorResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperatorResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0 OperatorResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:OperatorResponse>" };
            yield return new object[] { "(OPE) OperatorResponse Failed", true, StandardHesIntegrationConstants.OperatorResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperatorResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0 OperatorResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE03</tm:ErrorCode><tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:OperatorResponse>" };

            yield return new object[] { "(SUPMET) SupplyPointMeterInventory Success", true, StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointMeterInventoryResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0 SupplyPointMeterInventoryResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:SupplyPointMeterInventoryResponse>" };
            yield return new object[] { "(SUPMET) SupplyPointMeterInventory Failed", true, StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointMeterInventoryResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0 SupplyPointMeterInventoryResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE01</tm:ErrorCode><tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:SupplyPointMeterInventoryResponse>" };

            yield return new object[] { "(SUP) SupplyPointResponse Success", true, StandardHesIntegrationConstants.SupplyPointResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0 SupplyPointResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:SupplyPointResponse>" };
            yield return new object[] { "(SUP) SupplyPointResponse Failed", true, StandardHesIntegrationConstants.SupplyPointResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0 SupplyPointResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE01</tm:ErrorCode><tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:SupplyPointResponse>" };

            yield return new object[] { "(UWO) UnplannedOrderRequest Success", false, StandardHesIntegrationConstants.UnplannedOrderRequestQueueName, "<?xml version =\"1.0\" encoding=\"UTF-8\"?><tm:UnplannedOrderRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2022-12-30T12:00:00\" tm:Action=\"Create\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/unplannedorders/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/unplannedorders/requests/1.0 UnplannedOrderRequest-1.0.xsd\"><tm:Create><tm:Outcome>Success</tm:Outcome><tm:WorkOrderCode>EmergencySubstitution</tm:WorkOrderCode><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:SupplyPointGroup>001</tm:SupplyPointGroup><tm:ExecutionMode>WorkForce</tm:ExecutionMode><tm:ExecutionTimestamp>2023-01-01T01:12:00</tm:ExecutionTimestamp><tm:ExternalId>EXT-01-01</tm:ExternalId><tm:WorkForceInfo><tm:PositionAddress>Via Siria 96</tm:PositionAddress><tm:PositionMunicipality>Grosseto</tm:PositionMunicipality><tm:OperatorId>24211TG127YUSAYU</tm:OperatorId><tm:OperationalUnitId>2144231421</tm:OperationalUnitId><tm:OperatorExecutionNotes>Execution Notes</tm:OperatorExecutionNotes></tm:WorkForceInfo><tm:EmergencySubstitution><tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber><tm:InstalledMeterType>GISS</tm:InstalledMeterType><tm:MeterInstallationDate>2023-01-01T01:08:00</tm:MeterInstallationDate><tm:RemovedMeterSerialNumber>14T9M5C0000000001</tm:RemovedMeterSerialNumber><tm:MeterRemovalDate>2023-01-01T01:02:00</tm:MeterRemovalDate><tm:MeterRemovalCause>Removal cause</tm:MeterRemovalCause><tm:RemovedMeterInventoryStatus>Dismissed</tm:RemovedMeterInventoryStatus><tm:Parameters><tm:PrimaryElementRatioTransformer>125</tm:PrimaryElementRatioTransformer><tm:SecondaryElementRatioTransformer>5</tm:SecondaryElementRatioTransformer><tm:DisconnectableSupply>true</tm:DisconnectableSupply><tm:ReductionFactor>100</tm:ReductionFactor><tm:SupplyStatus>Activated</tm:SupplyStatus><tm:BidirectionalSupply>false</tm:BidirectionalSupply><tm:Powers><tm:EngagedPowerT1>3</tm:EngagedPowerT1><tm:EngagedPowerT2>3</tm:EngagedPowerT2><tm:EngagedPowerT3>3</tm:EngagedPowerT3><tm:EngagedPowerT4>3</tm:EngagedPowerT4><tm:EngagedPowerT5>3</tm:EngagedPowerT5><tm:EngagedPowerT6>3</tm:EngagedPowerT6><tm:AvailablePowerT1>3.3</tm:AvailablePowerT1><tm:AvailablePowerT2>3.3</tm:AvailablePowerT2><tm:AvailablePowerT3>3.3</tm:AvailablePowerT3><tm:AvailablePowerT4>3.3</tm:AvailablePowerT4><tm:AvailablePowerT5>3.3</tm:AvailablePowerT5><tm:AvailablePowerT6>3.3</tm:AvailablePowerT6></tm:Powers><tm:Tariffs><tm:TariffCode>TARCODE1</tm:TariffCode><tm:WeeklyConfigurations><tm:Monday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Monday><tm:Tuesday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Tuesday><tm:Wednesday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Wednesday><tm:Thursday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Thursday><tm:Friday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Friday><tm:Saturday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Saturday><tm:Sunday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Sunday><tm:Holiday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Holiday></tm:WeeklyConfigurations></tm:Tariffs><tm:PegiCode>001</tm:PegiCode><tm:Tsen>1</tm:Tsen><tm:CalendarCode>ITCAL</tm:CalendarCode><tm:ReadingDay>31</tm:ReadingDay><tm:ReadingMonth>1</tm:ReadingMonth><tm:ReadingRecurrence>1</tm:ReadingRecurrence><tm:SupplyStartDate>2023-01-01T00:00:00</tm:SupplyStartDate><tm:SupplyEndDate>2099-12-31T00:00:00</tm:SupplyEndDate><tm:BillingStartDate>2023-01-01T00:00:00</tm:BillingStartDate><tm:BillingPeriodicity>1</tm:BillingPeriodicity><tm:DeviceDisplay><tm:DisplayCode>DISPCODE01</tm:DisplayCode></tm:DeviceDisplay><tm:PLCConcentratorId>1211111</tm:PLCConcentratorId><tm:NormalStatusWord>000000000</tm:NormalStatusWord><tm:ExtendedStatusWord>100000000</tm:ExtendedStatusWord><tm:RemovedMeterNormalStatusWord>000000000</tm:RemovedMeterNormalStatusWord><tm:RemovedMeterExtendedStatusWord>11000000000</tm:RemovedMeterExtendedStatusWord><tm:HwVersion>1.1.1</tm:HwVersion><tm:SwVersion>2.3.4</tm:SwVersion><tm:FixedSwVersion>1.4.5</tm:FixedSwVersion></tm:Parameters></tm:EmergencySubstitution><tm:Readings><tm:Reading><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp><tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity><tm:Type>LastBillingPeriod</tm:Type><tm:Values>210$10$20$30$40$50$60</tm:Values><tm:Validity>Valid</tm:Validity></tm:Reading><tm:Reading><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp><tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity><tm:Type>LastBillingPeriod</tm:Type><tm:Values>210$10$20$30$40$50$60</tm:Values><tm:Validity>Valid</tm:Validity></tm:Reading><tm:Reading><tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber><tm:Timestamp>2023-01-01T01:08:00</tm:Timestamp><tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity><tm:Type>Instantaneous</tm:Type><tm:Values>0$0$0$0$0$0$0</tm:Values><tm:Validity>Valid</tm:Validity></tm:Reading><tm:Reading><tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber><tm:Timestamp>2023-01-01T01:08:00</tm:Timestamp><tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity><tm:Type>Instantaneous</tm:Type><tm:Values>0$0$0$0$0$0$0</tm:Values><tm:Validity>Valid</tm:Validity></tm:Reading></tm:Readings><tm:Attachments><tm:Attachment><tm:Id>0000000001</tm:Id><tm:FileName>20230101-1.jpg</tm:FileName><tm:Type>Image</tm:Type><tm:Folder>REA-01-01</tm:Folder></tm:Attachment><tm:Attachment><tm:Id>0000000002</tm:Id><tm:FileName>20230101-2.jpg</tm:FileName><tm:Type>Image</tm:Type><tm:Folder>REA-01-01</tm:Folder></tm:Attachment></tm:Attachments></tm:Create></tm:UnplannedOrderRequest>" };
        }
        [Theory, MemberData(nameof(ParseEnterResponse_Data))]
        public void StandardHesIntegrationV1Xml_ParseEnterResponse(string testCaseName, bool implemented, string queueName, string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    InternalCommandV1 response = null;

                    try
                    {
                        response = repoStandardHesIntegrationXml.ParseResponse(queueName, xmlMessage);

                        if (response == null)
                            throw new OperationCanceledException("response is null");
                    }
                    catch (Exception ex)
                    {
                        if (implemented)
                        {
                            Assert.Fail($"testCaseName:\"{testCaseName}\" - invalid xml from queue-name:\"{queueName}\", error: {ex.Message}");
                        }
                    }

                    if (response != null && !implemented)
                    {
                        Assert.Fail($"testCaseName:\"{testCaseName}\" - check if the queue has been implemented or if another error has been detected");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}