using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.TraceLogged
{
    [Collection(NonParallelCollection)]
    public class TraceLoggedTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> StandardHesIntegrationConstantstDataForTest()
        {
            yield return new object[] { "S-01", StandardHesIntegrationConstants.PublishLoadProfileQueueName, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { "S-02", $" 00JC/{StandardHesIntegrationConstants.PublishLoadProfileQueueName}", MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { "S-03", $"{StandardHesIntegrationConstants.PublishLoadProfileQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-04", StandardHesIntegrationConstants.PublishReadingsQueueName, MdmCommunicationsTraceContentType.Reading };
            yield return new object[] { "S-05", $" 00JC/{StandardHesIntegrationConstants.PublishReadingsQueueName}", MdmCommunicationsTraceContentType.Reading };
            yield return new object[] { "S-06", $"{StandardHesIntegrationConstants.PublishReadingsQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-07", StandardHesIntegrationConstants.PublishCommissioningQueueName, MdmCommunicationsTraceContentType.Commissioning };
            yield return new object[] { "S-08", $" 00JC/{StandardHesIntegrationConstants.PublishCommissioningQueueName}", MdmCommunicationsTraceContentType.Commissioning };
            yield return new object[] { "S-09", $"{StandardHesIntegrationConstants.PublishCommissioningQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-10", StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmCommunicationsTraceContentType.LowVoltageNetwork };
            yield return new object[] { "S-11", $" 00JC/{StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName}", MdmCommunicationsTraceContentType.LowVoltageNetwork };
            yield return new object[] { "S-12", $"{StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-13",  StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName, MdmCommunicationsTraceContentType.LowVoltageNetwork };
            yield return new object[] { "S-14", $" 00JC/{StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName}", MdmCommunicationsTraceContentType.LowVoltageNetwork };
            yield return new object[] { "S-15", $"{StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };  
            yield return new object[] { "S-16", StandardHesIntegrationConstants.SupplyPointRequestQueueName, MdmCommunicationsTraceContentType.MasterfilesSupplyPoint };
            yield return new object[] { "S-17", $" 00JC/{StandardHesIntegrationConstants.SupplyPointRequestQueueName}", MdmCommunicationsTraceContentType.MasterfilesSupplyPoint };
            yield return new object[] { "S-18", $"{StandardHesIntegrationConstants.SupplyPointRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-19", StandardHesIntegrationConstants.SupplyPointResponseQueueName, MdmCommunicationsTraceContentType.MasterfilesSupplyPoint };
            yield return new object[] { "S-20", $" 00JC/{StandardHesIntegrationConstants.SupplyPointResponseQueueName}", MdmCommunicationsTraceContentType.MasterfilesSupplyPoint };
            yield return new object[] { "S-21", $"{StandardHesIntegrationConstants.SupplyPointResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-22", StandardHesIntegrationConstants.MeterRequestQueueName, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { "S-23", $" 00JC/{StandardHesIntegrationConstants.MeterRequestQueueName}", MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { "S-24", $"{StandardHesIntegrationConstants.MeterRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other }; 
            yield return new object[] { "S-25", StandardHesIntegrationConstants.MeterResponseQueueName, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { "S-26", $" 00JC/{StandardHesIntegrationConstants.MeterResponseQueueName}", MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { "S-27", $"{StandardHesIntegrationConstants.MeterResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other }; 
            yield return new object[] { "S-28", StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName, MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice };
            yield return new object[] { "S-29", $" 00JC/{StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName}", MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice };
            yield return new object[] { "S-30", $"{StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-31", StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName, MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice };
            yield return new object[] { "S-32", $" 00JC/{StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName}", MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice };
            yield return new object[] { "S-33", $"{StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-34", StandardHesIntegrationConstants.OperatorRequestQueueName, MdmCommunicationsTraceContentType.MasterfilesOperator };
            yield return new object[] { "S-35", $" 00JC/{StandardHesIntegrationConstants.OperatorRequestQueueName}", MdmCommunicationsTraceContentType.MasterfilesOperator };
            yield return new object[] { "S-36", $"{StandardHesIntegrationConstants.OperatorRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other }; 
            yield return new object[] { "S-37", StandardHesIntegrationConstants.OperatorResponseQueueName, MdmCommunicationsTraceContentType.MasterfilesOperator };
            yield return new object[] { "S-38", $" 00JC/{StandardHesIntegrationConstants.OperatorResponseQueueName}", MdmCommunicationsTraceContentType.MasterfilesOperator };
            yield return new object[] { "S-39", $"{StandardHesIntegrationConstants.OperatorResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-40", StandardHesIntegrationConstants.OperationalUnitRequestQueueName, MdmCommunicationsTraceContentType.MasterfilesOperationalUnit };
            yield return new object[] { "S-41", $" 00JC/{StandardHesIntegrationConstants.OperationalUnitRequestQueueName}", MdmCommunicationsTraceContentType.MasterfilesOperationalUnit };
            yield return new object[] { "S-42", $"{StandardHesIntegrationConstants.OperationalUnitRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };            
            yield return new object[] { "S-43", StandardHesIntegrationConstants.OperationalUnitResponseQueueName, MdmCommunicationsTraceContentType.MasterfilesOperationalUnit };
            yield return new object[] { "S-44", $" 00JC/{StandardHesIntegrationConstants.OperationalUnitResponseQueueName}", MdmCommunicationsTraceContentType.MasterfilesOperationalUnit };
            yield return new object[] { "S-45", $"{StandardHesIntegrationConstants.OperationalUnitResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other }; 
            yield return new object[] { "S-46", StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "S-47", $" 00JC/{StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName}", MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "S-48", $"{StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other }; 
            yield return new object[] { "S-49", StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "S-50", $" 00JC/{StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName}", MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "S-51", $"{StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other }; 
            yield return new object[] { "S-52", StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "S-53", $" 00JC/{StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName}", MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "S-54", $"{StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-55", StandardHesIntegrationConstants.ReadingOrderRequestQueueName, MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "S-56", $" 00JC/{StandardHesIntegrationConstants.ReadingOrderRequestQueueName}", MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "S-57", $"{StandardHesIntegrationConstants.ReadingOrderRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };        
            yield return new object[] { "S-58", StandardHesIntegrationConstants.ReadingOrderResponseQueueName, MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "S-59", $" 00JC/{StandardHesIntegrationConstants.ReadingOrderResponseQueueName}", MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "S-60", $"{StandardHesIntegrationConstants.ReadingOrderResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };    
            yield return new object[] { "S-61", StandardHesIntegrationConstants.ReadingOrderPublishQueueName, MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "S-62", $" 00JC/{StandardHesIntegrationConstants.ReadingOrderPublishQueueName}", MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "S-63", $"{StandardHesIntegrationConstants.ReadingOrderPublishQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "S-64", StandardHesIntegrationConstants.UnplannedOrderRequestQueueName, MdmCommunicationsTraceContentType.UnplannedWorkOrder };
            yield return new object[] { "S-65", $" 00JC/{StandardHesIntegrationConstants.UnplannedOrderRequestQueueName}", MdmCommunicationsTraceContentType.UnplannedWorkOrder };
            yield return new object[] { "S-66", $"{StandardHesIntegrationConstants.UnplannedOrderRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };  
            yield return new object[] { "S-67", StandardHesIntegrationConstants.UnplannedOrderResponseQueueName, MdmCommunicationsTraceContentType.UnplannedWorkOrder };
            yield return new object[] { "S-68", $" 00JC/{StandardHesIntegrationConstants.UnplannedOrderResponseQueueName}", MdmCommunicationsTraceContentType.UnplannedWorkOrder };
            yield return new object[] { "S-69", $"{StandardHesIntegrationConstants.UnplannedOrderResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
        }

        public static IEnumerable<object[]> JMSEnelTwoBeatContantsDataForTest()
        {
            yield return new object[] { "E-01", JMSEnelTwoBeatContants.EnterLpRequestQueueName, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { "E-02", $"00JC/{JMSEnelTwoBeatContants.EnterLpRequestQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-03", $"{JMSEnelTwoBeatContants.EnterLpRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-04", JMSEnelTwoBeatContants.EnterLpResponseQueueName, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { "E-05", $"00JC/{JMSEnelTwoBeatContants.EnterLpResponseQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-06", $"{JMSEnelTwoBeatContants.EnterLpResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-07", JMSEnelTwoBeatContants.PublishLpEventQueueName, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { "E-08", $"00JC/{JMSEnelTwoBeatContants.PublishLpEventQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-09", $"{JMSEnelTwoBeatContants.PublishLpEventQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-10", JMSEnelTwoBeatContants.EnterMeterRequestQueueName, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { "E-11", $"00JC/{JMSEnelTwoBeatContants.EnterMeterRequestQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-12", $"{JMSEnelTwoBeatContants.EnterMeterRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-13", JMSEnelTwoBeatContants.EnterMeterResponseQueueName, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { "E-14", $"00JC/{JMSEnelTwoBeatContants.EnterMeterResponseQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-15", $"{JMSEnelTwoBeatContants.EnterMeterResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-16", JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, MdmCommunicationsTraceContentType.Commissioning };
            yield return new object[] { "E-17", $"00JC/{JMSEnelTwoBeatContants.PublishCommissioningEventQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-18", $"{JMSEnelTwoBeatContants.PublishCommissioningEventQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-19", JMSEnelTwoBeatContants.EnterCmoRequestQueueName, MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "E-20", $"00JC/{JMSEnelTwoBeatContants.EnterCmoRequestQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-21", $"{JMSEnelTwoBeatContants.EnterCmoRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-22", JMSEnelTwoBeatContants.EnterCmoResponseQueueName, MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "E-23", $"00JC/{JMSEnelTwoBeatContants.EnterCmoResponseQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-24", $"{JMSEnelTwoBeatContants.EnterCmoResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-25", JMSEnelTwoBeatContants.PublishCmoQueueName, MdmCommunicationsTraceContentType.CustomerManagementOrder };
            yield return new object[] { "E-26", $"00JC/{JMSEnelTwoBeatContants.PublishCmoQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-27", $"{JMSEnelTwoBeatContants.PublishCmoQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-28", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "E-29", $"00JC/{JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-30", $"{JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-31", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName, MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "E-32", $"00JC/{JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-33", $"{JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-34", JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, MdmCommunicationsTraceContentType.ReadingOrder };
            yield return new object[] { "E-35", $"00JC/{JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-36", $"{JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-37", JMSEnelTwoBeatContants.PublishDCEventQueueName, MdmCommunicationsTraceContentType.Reading };
            yield return new object[] { "E-38", $"00JC/{JMSEnelTwoBeatContants.PublishDCEventQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-39", $"{JMSEnelTwoBeatContants.PublishDCEventQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-40", JMSEnelTwoBeatContants.EnterLvnRequestQueueName, MdmCommunicationsTraceContentType.LowVoltageNetwork };
            yield return new object[] { "E-41", $"00JC/{JMSEnelTwoBeatContants.EnterLvnRequestQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-42", $"{JMSEnelTwoBeatContants.EnterLvnRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-43", JMSEnelTwoBeatContants.EnterLvnResponseQueueName, MdmCommunicationsTraceContentType.LowVoltageNetwork };
            yield return new object[] { "E-44", $"00JC/{JMSEnelTwoBeatContants.EnterLvnResponseQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-45", $"{JMSEnelTwoBeatContants.EnterLvnResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-46", JMSEnelTwoBeatContants.EnterViroRequestQueueName, MdmCommunicationsTraceContentType.VoltageInterruption };
            yield return new object[] { "E-47", $"00JC/{JMSEnelTwoBeatContants.EnterViroRequestQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-48", $"{JMSEnelTwoBeatContants.EnterViroRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-49", JMSEnelTwoBeatContants.EnterViroResponseQueueName, MdmCommunicationsTraceContentType.VoltageInterruption };
            yield return new object[] { "E-50", $"00JC/{JMSEnelTwoBeatContants.EnterViroResponseQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-51", $"{JMSEnelTwoBeatContants.EnterViroResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-52", JMSEnelTwoBeatContants.PublishViroQueueName, MdmCommunicationsTraceContentType.VoltageInterruption };
            yield return new object[] { "E-53", $"00JC/{JMSEnelTwoBeatContants.PublishViroQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-54", $"{JMSEnelTwoBeatContants.PublishViroQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-55", JMSEnelTwoBeatContants.EnterVvroRequestQueueName, MdmCommunicationsTraceContentType.VoltageVariation };
            yield return new object[] { "E-56", $"00JC/{JMSEnelTwoBeatContants.EnterVvroRequestQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-57", $"{JMSEnelTwoBeatContants.EnterVvroRequestQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-58", JMSEnelTwoBeatContants.EnterVvroResponseQueueName, MdmCommunicationsTraceContentType.VoltageVariation };
            yield return new object[] { "E-59", $"00JC/{JMSEnelTwoBeatContants.EnterVvroResponseQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-60", $"{JMSEnelTwoBeatContants.EnterVvroResponseQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-61", JMSEnelTwoBeatContants.PublishVvroQueueName, MdmCommunicationsTraceContentType.VoltageVariation };
            yield return new object[] { "E-62", $"00JC/{JMSEnelTwoBeatContants.PublishVvroQueueName}", MdmCommunicationsTraceContentType.Other };
            yield return new object[] { "E-63", $"{JMSEnelTwoBeatContants.PublishVvroQueueName}/00JC", MdmCommunicationsTraceContentType.Other };
        }

        [Theory(DisplayName = "Mapping function of Mdm Communications Trace Content Type - Test")
            , MemberData(nameof(StandardHesIntegrationConstantstDataForTest))
            , MemberData(nameof(JMSEnelTwoBeatContantsDataForTest))]
        public static void MapMdmCommunicationsTraceContentTypeForQueueTechnologyTest(string useCaseDescription, string queueName, MdmCommunicationsTraceContentType expectedContentType)
        {
            try
            {
                var contentTypeMapped = MdmCommunicationsTracesServices.MapMdmCommunicationsTraceContentTypeForQueueTechnology(queueName);

                Assert.True(contentTypeMapped == expectedContentType, $"expected content type:\"{contentTypeMapped}\" instead of \"{expectedContentType}\"");
            }
            catch(Exception ex)
            {
                Assert.True(false, $"{useCaseDescription} - queueName:\"{queueName}\" - error: {ex.Message}");
            }
        }
    }
}
