using System;
using System.Collections.Generic;
using System.Xml;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnelTwoBeatV1XmlMappingHelperTest : MdmParallelTester
    {
        [Fact]
        public void MapXmlRequestMessageElectric_AddLVN_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new AddSubstationToHesElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    SubstationCode = "YourSubstationCode",
                    SubstationDescription = "YourSubstationDescription",
                    GeographicalAreaCode = "YourGeographicalAreaCode",
                    Location = "YourLocation",
                    Street = "YourStreet",
                    HouseNumber = "YourHouseNumber",
                    NormativeArea = "YourNormativeArea",
                    XCoordinate = "10.0",
                    YCoordinate = "11.1",
                    ZCoordinate = "22.2"
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.AddSubstationToHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context)
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLVNRequest_1_2, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_RemoveLVN_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new AddSubstationToHesElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    SubstationCode = "YourSubstationCode",
                    SubstationDescription = "YourSubstationDescription",
                    GeographicalAreaCode = "YourGeographicalAreaCode",
                    Location = "YourLocation",
                    Street = "YourStreet",
                    HouseNumber = "YourHouseNumber",
                    NormativeArea = "YourNormativeArea",
                    XCoordinate = "10.0",
                    YCoordinate = "11.1",
                    ZCoordinate = "22.2"
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.RemoveSubstationFromHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context)
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLVNRequest_1_2, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_UpdateLVN_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new UpdateSubstationToHesElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    SubstationCode = "YourSubstationCode",
                    SubstationDescription = "YourSubstationDescription",
                    GeographicalAreaCode = "YourGeographicalAreaCode",
                    Location = "YourLocation",
                    Street = "YourStreet",
                    HouseNumber = "YourHouseNumber",
                    NormativeArea = "YourNormativeArea",
                    XCoordinate = "10.0",
                    YCoordinate = "11.1",
                    ZCoordinate = "22.2"
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.UpdateSubstationToHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context),
                    TargetExternalId = "YourSubstationCode"
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLVNRequest_1_2, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_AddLVT_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new UpdateSubstationToHesElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    SubstationCode = "YourSubstationCode",
                    SubstationDescription = "YourSubstationDescription",
                    GeographicalAreaCode = "YourGeographicalAreaCode",
                    Location = "YourLocation",
                    Street = "YourStreet",
                    HouseNumber = "YourHouseNumber",
                    NormativeArea = "YourNormativeArea",
                    XCoordinate = "10.0",
                    YCoordinate = "11.1",
                    ZCoordinate = "22.2"
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.AddTransformerToHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context),
                    TargetExternalId = "YourTransformerCode"
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLVNRequest_1_2, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_RemoveLVT_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new UpdateSubstationToHesElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    SubstationCode = "YourSubstationCode",
                    SubstationDescription = "YourSubstationDescription",
                    GeographicalAreaCode = "YourGeographicalAreaCode",
                    Location = "YourLocation",
                    Street = "YourStreet",
                    HouseNumber = "YourHouseNumber",
                    NormativeArea = "YourNormativeArea",
                    XCoordinate = "10.0",
                    YCoordinate = "11.1",
                    ZCoordinate = "22.2"
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.RemoveTransformerFromHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context),
                    TargetExternalId = "YourTransformerCode"
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLVNRequest_1_2, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_AddLinkToLVT_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new UpdateSubstationToHesElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    SubstationCode = "YourSubstationCode",
                    SubstationDescription = "YourSubstationDescription",
                    GeographicalAreaCode = "YourGeographicalAreaCode",
                    Location = "YourLocation",
                    Street = "YourStreet",
                    HouseNumber = "YourHouseNumber",
                    NormativeArea = "YourNormativeArea",
                    XCoordinate = "10.0",
                    YCoordinate = "11.1",
                    ZCoordinate = "22.2"
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.AddSupplyPointToTransformerLinkToHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context),
                    TargetExternalId = "YourTransformerCode"
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLVNRequest_1_2, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_RemoveLinkFromLVT_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new UpdateSubstationToHesElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    SubstationCode = "YourSubstationCode",
                    SubstationDescription = "YourSubstationDescription",
                    GeographicalAreaCode = "YourGeographicalAreaCode",
                    Location = "YourLocation",
                    Street = "YourStreet",
                    HouseNumber = "YourHouseNumber",
                    NormativeArea = "YourNormativeArea",
                    XCoordinate = "10.0",
                    YCoordinate = "11.1",
                    ZCoordinate = "22.2"
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context),
                    TargetExternalId = "YourTransformerCode"
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLVNRequest_1_2, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_AddDeviceRequest_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new RemoveDeviceFromHesElectricCommandContentExtendedV1()
                {
                    DeviceSerialNumber = "ABCDEFGHILMNO",
                    ExtendedStatusWord = "111",
                    ExtendedStatusWord2 = "222",
                    ExtendedStatusWord3 = "333",
                    StatusWord = "000",
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    WorkForceExecutionTimestamp = DateTime.Now,
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.AddDeviceToHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context)
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterMeterRequest_1_4, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
                Assert.Contains("000", xmlMessage);
                Assert.Contains("111222333", xmlMessage);
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_RemoveDeviceRequest_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new RemoveDeviceFromHesElectricCommandContentExtendedV1()
                {
                    DeviceSerialNumber = "ABCDEFGHILMNO",
                    ExtendedStatusWord = "111",
                    ExtendedStatusWord2 = "222",
                    ExtendedStatusWord3 = "333",
                    StatusWord = "000",
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    WorkForceExecutionTimestamp = DateTime.Now,
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.RemoveDeviceFromHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context)
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterMeterRequest_1_4, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
                Assert.Contains("000", xmlMessage);
                Assert.Contains("111222333", xmlMessage);
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_UpdateDeviceRequest_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var cancContent = new RemoveDeviceFromHesElectricCommandContentExtendedV1()
                {
                    DeviceSerialNumber = "ABCDEFGHILMNO",
                    ExtendedStatusWord = "111",
                    ExtendedStatusWord2 = "222",
                    ExtendedStatusWord3 = "333",
                    StatusWord = "000",
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    WorkForceExecutionTimestamp = DateTime.Now,
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.UpdateDeviceToHes,
                    HesTicket = Guid.NewGuid(),
                    Content = cancContent.SerializeAsJson(uow.Context)
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterMeterRequest_1_4, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
                Assert.Contains("000", xmlMessage);
                Assert.Contains("111222333", xmlMessage);
            }
        }

        [Fact]
        public void MapXmlRequestMessageElectric_CancellationRequest_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var hesTkt = SampleStorage.SampleGuid1;

                var cancContent = new CancellationCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    RequestIdToCancel = hesTkt.ToString(),
                };

                var hesCommand = new InternalCommandHesV1()
                {
                    Code = MdmCommandCode.Cancellation,
                    HesTicket = hesTkt,
                    Content = cancContent.SerializeAsJson(uow.Context)
                };

                var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityCancellationRequest2009_01_01, uow.Context);

                Assert.False(xmlMessage.IsNullOrWhiteSpace());
            }
        }

        public static IEnumerable<object[]> MapXmlRequestMessageElectricTestData()
        {
            yield return new object[] {
                "01", "codice", null, null, null, null, null, null, null,
                "<Display><Code>codice</Code><Language>it_IT</Language></Display>"
            };
            yield return new object[] {
                "02", "codice", MdmDeviceLanguage.en_UK, null, null, null, null, null, null,
                "<Display><Code>codice</Code><Language>en_UK</Language></Display>"
            };
            yield return new object[]
            {
                "03", "codice", null, "deviceDisplayCustomerCode", null, null, null, null, null,
                "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>EID_CUSTOMER</Key><Value>deviceDisplayCustomerCode</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
            yield return new object[] {
                "04", "codice", null, null, "deviceDisplayTraderDescription", null, null, null, null
                , "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>TRADER_NAME</Key><Value>deviceDisplayTraderDescription</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
            yield return new object[]
            {
                "05", "codice", null, null, null, "deviceDisplayTraderPhoneNumber", null, null, null
                , "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>TRADER_PHONE</Key><Value>deviceDisplayTraderPhoneNumber</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
            yield return new object[]
            {
                "06", "codice", null, null, null, null, new DateTime(2024, 4, 1, 13, 45, 56), null, null
                , "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>CONTRACT_START_DATE</Key><Value>01/04/24</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
            yield return new object[]
            {
                "07", "codice", null, null, null, null, null, new List<string>() { "msg1" }, null
                , "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>MESSAGE_1</Key><Value>msg1</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
            yield return new object[] {
                "08", "codice", null, null, null, null, null, new List<string>() { "msg1", "msg2", "msg3", "msg4", "msg5" }, null, "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>MESSAGE_1</Key><Value>msg1</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_2</Key><Value>msg2</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_3</Key><Value>msg3</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_4</Key><Value>msg4</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_5</Key><Value>msg5</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
            yield return new object[]
            {
                "09", "codice", null, null, null, null, null, null, MdmDeviceDisplayMessageMode.Configuration,
                "<Display><Code>codice</Code><Language>it_IT</Language></Display>"
            };
            yield return new object[]
            {
                "10", "codice", MdmDeviceLanguage.it_IT, "deviceDisplayCustomerCode", "deviceDisplayTraderDescription", "deviceDisplayTraderPhoneNumber", new DateTime(2024, 4, 1, 13, 45, 56), new List<string>() { "msg1", "msg2", "msg3", "msg4", "msg5" }, MdmDeviceDisplayMessageMode.Configuration, "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>EID_CUSTOMER</Key><Value>deviceDisplayCustomerCode</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>TRADER_NAME</Key><Value>deviceDisplayTraderDescription</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>TRADER_PHONE</Key><Value>deviceDisplayTraderPhoneNumber</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>CONTRACT_START_DATE</Key><Value>01/04/24</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_1</Key><Value>msg1</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_2</Key><Value>msg2</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_3</Key><Value>msg3</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_4</Key><Value>msg4</Value><Enabled>false</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_5</Key><Value>msg5</Value><Enabled>false</Enabled></DisplayMessage></Display>"
            };
            yield return new object[]
            {
                "11", "codice", MdmDeviceLanguage.it_IT, "deviceDisplayCustomerCode", "deviceDisplayTraderDescription", "deviceDisplayTraderPhoneNumber", new DateTime(2024, 4, 1, 13, 45, 56), new List<string>() { "msg1", "msg2", "msg3", "msg4", "msg5" }, MdmDeviceDisplayMessageMode.Visualization, "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>EID_CUSTOMER</Key><Value>deviceDisplayCustomerCode</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>TRADER_NAME</Key><Value>deviceDisplayTraderDescription</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>TRADER_PHONE</Key><Value>deviceDisplayTraderPhoneNumber</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>CONTRACT_START_DATE</Key><Value>01/04/24</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_1</Key><Value>msg1</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_2</Key><Value>msg2</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_3</Key><Value>msg3</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_4</Key><Value>msg4</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_5</Key><Value>msg5</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
            yield return new object[]
            {
                "12", "codice", MdmDeviceLanguage.it_IT, "deviceDisplayCustomerCode", "deviceDisplayTraderDescription", "deviceDisplayTraderPhoneNumber", new DateTime(2024, 4, 1, 13, 45, 56), new List<string>() { "msg1", null, "", null, "msg5" }, MdmDeviceDisplayMessageMode.Visualization, "<Display><Code>codice</Code><Language>it_IT</Language><DisplayMessage><Key>EID_CUSTOMER</Key><Value>deviceDisplayCustomerCode</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>TRADER_NAME</Key><Value>deviceDisplayTraderDescription</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>TRADER_PHONE</Key><Value>deviceDisplayTraderPhoneNumber</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>CONTRACT_START_DATE</Key><Value>01/04/24</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_1</Key><Value>msg1</Value><Enabled>true</Enabled></DisplayMessage><DisplayMessage><Key>MESSAGE_5</Key><Value>msg5</Value><Enabled>true</Enabled></DisplayMessage></Display>"
            };
        }

        [Theory(DisplayName = "Supply Activation - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricSupplyActivationTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.SupplyActivation;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.SupplyActivation;

                var woElectricContent = new WorkOrderSupplyActivationElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "SupplyDisconnection - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricSupplyDisconnectionTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.SupplyDisconnection;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.SupplyDisconnection;

                var woElectricContent = new WorkOrderSupplyDisconnectionElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "SupplyActivationPostArrearage - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricSupplyActivationPostArrearageTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.SupplyActivationPostArrearage;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.SupplyActivationPostArrearage;

                var woElectricContent = new WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "SupplyDisconnectionForArrearage - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricSupplyDisconnectionForArrearageTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.SupplyDisconnectionForArrearage;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.SupplyDisconnectionForArrearage;

                var woElectricContent = new WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "ContractDataVariations - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricContractDataVariationsTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.ContractDataVariations;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.ContractDataVariations;

                var woElectricContent = new WorkOrderContractDataVariationsElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "AccountTransfer - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricAccountTransferTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.AccountTransfer;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.AccountTransfer;

                var woElectricContent = new WorkOrderAccountTransferElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "DeviceReprogramming - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricDeviceReprogrammingTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.DeviceReprogramming;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.DeviceReprogramming;

                var woElectricContent = new DeviceReprogrammingElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "SupplyReductionForArrearage - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricSupplyReductionForArrearageTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.SupplyReductionForArrearage;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.SupplyReductionForArrearage;

                var woElectricContent = new WorkOrderSupplyReductionForArrearageElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "DeviceDisplayLanguageReprogramming - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricDeviceDisplayLanguageReprogrammingTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.DeviceDisplayLanguageReprogramming;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.DeviceReprogramming;

                var woElectricContent = new DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "DeviceDisplayReprogramming - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricDeviceDisplayReprogrammingTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.DeviceDisplayReprogramming;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.DeviceReprogramming;

                var woElectricContent = new DeviceDisplayReprogrammingElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "TariffReprogramming - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricTariffReprogrammingTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.TariffReprogramming;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.SupplyActivation;

                var woElectricContent = new TariffReprogrammingElectricCommandContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "DataReadingTotalizers - Totalizers - Current - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricDataReadingTotalizersCurrentTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.DataReadingTotalizers;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.DeviceDataReading;

                var woElectricContent = new WorkOrderDataReadingElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,                    
                };

                woElectricContent.Code = MdmDataReadingCode.Totalizers;
                woElectricContent.Criteria = MdmDataReadingFilterMode.Current;

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        [Theory(DisplayName = "DataReadingTotalizers - Totalizers - No Current - Map xml request message electric - Test")
            , MemberData(nameof(MapXmlRequestMessageElectricTestData))]
        public void MapXmlRequestMessageElectricDataReadingTotalizersNoCurrentTest(string useCaseDescription, string deviceDisplayCode, MdmDeviceLanguage? deviceDisplayLanguage, string deviceDisplayCustomerCode, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, DateTime? deviceDisplaySupplyContractStartDate, List<string> deviceDisplayCustomMessages, MdmDeviceDisplayMessageMode? deviceDisplayMessageMode, string expectedDisplayOutherXml)
        {
            try
            {
                var mdmCommandCode = MdmCommandCode.DataReadingTotalizers;
                var mdmInternalWorkOrderCode = MdmInternalWorkOrderCode.DeviceDataReading;

                var woElectricContent = new WorkOrderDataReadingElectricContentExtendedV1()
                {
                    CompanyCode = SampleStorage.SampleEnelTwoBeat.SampleCompanyCode,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    DeviceDisplayCode = deviceDisplayCode,
                    DeviceDisplayLanguage = deviceDisplayLanguage,
                    DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                    DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                    DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
                    DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                    DeviceDisplayCustomMessages = deviceDisplayCustomMessages,
                    DeviceDisplayMessageMode = deviceDisplayMessageMode,
                };

                woElectricContent.Code = MdmDataReadingCode.Totalizers;

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    MapXmlRequestMessageElectricTest(expectedDisplayOutherXml, mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - error:{ex.Message}");
            }
        }

        private static void MapXmlRequestMessageElectricTest<T>(string expectedDisplayOutherXml, string mdmCommandCode, MdmInternalWorkOrderCode mdmInternalWorkOrderCode, T woElectricContent, MdmV1UnitOfWork uow)
        {
            InternalCommandHesV1 hesCommand = MapInternalCommandHesV1(mdmCommandCode, mdmInternalWorkOrderCode, woElectricContent, uow);

            var xmlMessage = MapXmlRequestMessageElectric(hesCommand, uow);

            var displayOutherXml = GetDisplayOutherXml(xmlMessage);

            AssertXml(expectedDisplayOutherXml, displayOutherXml);
        }

        private static InternalCommandHesV1 MapInternalCommandHesV1<T>(string mdmCommandCode, MdmInternalWorkOrderCode mdmInternalWorkOrderCode, T woElectricContent, MdmV1UnitOfWork uow)
        {
            var internalCommandHes = new InternalCommandHesV1()
            {
                Code = mdmCommandCode,
                HesTicket = SampleStorage.SampleGuid1,
                Content = woElectricContent.SerializeAsJson(uow.Context),
            };

            internalCommandHes.WorkOrderCode = mdmInternalWorkOrderCode;

            return internalCommandHes;
        }

        private static string MapXmlRequestMessageElectric(InternalCommandHesV1 hesCommand, MdmV1UnitOfWork uow)
        {
            var xmlMessage = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityCancellationRequest2009_01_01, uow.Context);
            return xmlMessage;
        }

        private static string GetDisplayOutherXml(string xmlMessage)
        {
            var doc = new XmlDocument();
            doc.LoadXml(xmlMessage);
            var displayNode = doc["WorkOrderActivityExecutionRequest"]["Payload"]["WorkOrderActivityRequest"]["MeterConfiguration"]["Display"];
            var displayOutherXml = displayNode.OuterXml;
            displayOutherXml = displayOutherXml.Replace($"<Display xmlns=\"{displayNode.NamespaceURI}\">", "<Display>");
            return displayOutherXml;
        }

        private static void AssertXml(string expectedDisplayOutherXml, string displayOutherXml)
        {
            Assert.True(displayOutherXml == expectedDisplayOutherXml, $"expected display outher xml:[{expectedDisplayOutherXml}] instead of [{displayOutherXml}]");
        }
    }
}
