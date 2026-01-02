using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static class StandardHesIntegrationConstants
    {
        public const string PublishesSuffix = "publishes";
        public const string RequestsSuffix = "requests";
        public const string ResponsesSuffix = "responses";

        //Load Profile
        public const string PublishLoadProfileQueueName = "measures/loadprofiles/publishes";

        //Daily Closures
        public const string PublishReadingsQueueName = "measures/readings/publishes";

        //Commissioning
        public const string PublishCommissioningQueueName = "commissioning/publishes";

        //Low Voltage Network Inventory
        public const string LowVoltageNetworkInventoryRequestQueueName = "lowvoltagenetwork/inventory/requests";
        public const string LowVoltageNetworkInventoryResponseQueueName = "lowvoltagenetwork/inventory/responses";

        //Supply Points
        public const string SupplyPointRequestQueueName = "masterfiles/supplypoints/requests";
        public const string SupplyPointResponseQueueName = "masterfiles/supplypoints/responses";

        //Meters
        public const string MeterRequestQueueName = "masterfiles/meters/requests";
        public const string MeterResponseQueueName = "masterfiles/meters/responses";

        //Supply Point-Meter Inventory
        public const string SupplyPointMeterInventoryRequestQueueName = "masterfiles/supplypointmeterinventory/requests";
        public const string SupplyPointMeterInventoryResponseQueueName = "masterfiles/supplypointmeterinventory/responses";

        //Operators
        public const string OperatorRequestQueueName = "masterfiles/operators/requests";
        public const string OperatorResponseQueueName = "masterfiles/operators/responses";

        //Operational Units
        public const string OperationalUnitRequestQueueName = "masterfiles/operationalunits/requests";
        public const string OperationalUnitResponseQueueName = "masterfiles/operationalunits/responses";

        //Customer Management Orders
        public const string CustomerManagementOrderRequestQueueName = "workorders/customermanagementorders/requests";
        public const string CustomerManagementOrderResponseQueueName = "workorders/customermanagementorders/responses";
        public const string CustomerManagementOrderPublishQueueName = "workorders/customermanagementorders/publishes";

        //Reading Orders
        public const string ReadingOrderRequestQueueName = "workorders/readingorders/requests";
        public const string ReadingOrderResponseQueueName = "workorders/readingorders/responses";
        public const string ReadingOrderPublishQueueName = "workorders/readingorders/publishes";

        //Unplanned Orders
        public const string UnplannedOrderRequestQueueName = "workorders/unplannedorders/requests";
        public const string UnplannedOrderResponseQueueName = "workorders/unplannedorders/responses";

        private static readonly Lazy<List<StandardHesIntegrationQueueInfo>> _queueInfos = new(BuildQueueInfos);

        public static List<StandardHesIntegrationQueueInfo> QueueInfos => _queueInfos.Value;

        private static List<StandardHesIntegrationQueueInfo> BuildQueueInfos()
        {
            List<StandardHesIntegrationQueueInfo> queueInfos = new List<StandardHesIntegrationQueueInfo>();

            //Load Profile
            queueInfos.Add(new StandardHesIntegrationQueueInfo(PublishLoadProfileQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.PublishLoadProfiles_1_0 }));

            //Daily Closure
            queueInfos.Add(new StandardHesIntegrationQueueInfo(PublishReadingsQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.PublishReadings_1_0 }));

            //Commissioning
            queueInfos.Add(new StandardHesIntegrationQueueInfo(PublishCommissioningQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.PublishCommissioning_1_0 }));

            //Low Voltage Network Inventory
            queueInfos.Add(new StandardHesIntegrationQueueInfo(LowVoltageNetworkInventoryRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(LowVoltageNetworkInventoryResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryResponse_1_0 }));

            //Supply Points
            queueInfos.Add(new StandardHesIntegrationQueueInfo(SupplyPointRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.SupplyPointRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(SupplyPointResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.SupplyPointResponse_1_0 }));

            //Meters
            queueInfos.Add(new StandardHesIntegrationQueueInfo(MeterRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.MeterRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(MeterResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.MeterResponse_1_0 }));

            //Supply Point-Meter Inventory
            queueInfos.Add(new StandardHesIntegrationQueueInfo(SupplyPointMeterInventoryRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(SupplyPointMeterInventoryResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.SupplyPointMeterInventoryResponse_1_0 }));

            //Operators
            queueInfos.Add(new StandardHesIntegrationQueueInfo(OperatorRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.OperatorRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(OperatorResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.OperatorResponse_1_0 }));

            //OperationalUnits
            queueInfos.Add(new StandardHesIntegrationQueueInfo(OperationalUnitRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(OperationalUnitResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.OperationalUnitResponse_1_0 }));

            //Customer Management Orders
            queueInfos.Add(new StandardHesIntegrationQueueInfo(CustomerManagementOrderRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0, StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(CustomerManagementOrderResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.CustomerManagementOrderResponse_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(CustomerManagementOrderPublishQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.CustomerManagementOrderPublish_1_0 }));

            //Reading Orders
            queueInfos.Add(new StandardHesIntegrationQueueInfo(ReadingOrderRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.ReadingOrderRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(ReadingOrderResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.ReadingOrderResponse_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(ReadingOrderPublishQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.ReadingOrderPublish_1_0 }));

            //Unplanned Orders
            queueInfos.Add(new StandardHesIntegrationQueueInfo(UnplannedOrderRequestQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.UnplannedOrderRequest_1_0 }));
            queueInfos.Add(new StandardHesIntegrationQueueInfo(UnplannedOrderResponseQueueName, new List<StandardHesIntegrationQueueKind>() { StandardHesIntegrationQueueKind.UnplannedOrderResponse_1_0 }));

            return queueInfos;
        }

        public static bool IsListenerQueue(string queueName)
        {
            if (queueName.IsNullOrWhiteSpace())
                return false;

            // NOTE: queueName may contain the IDN prefix
            var listenerQueues = GetDefaultListenerQueuesInfo();
            bool result = listenerQueues.Where(item => queueName.Contains(item.QueueName)).Count() > 0;

            return result;
        }

        public static List<StandardHesIntegrationQueueInfo> GetDefaultSenderQueuesInfo()
        {
            List<StandardHesIntegrationQueueInfo> queueItems = QueueInfos.Where(x =>
                x.QueueName == LowVoltageNetworkInventoryRequestQueueName ||
                x.QueueName == SupplyPointRequestQueueName ||
                x.QueueName == MeterRequestQueueName ||
                x.QueueName == SupplyPointMeterInventoryRequestQueueName ||
                x.QueueName == OperatorRequestQueueName ||
                x.QueueName == OperationalUnitRequestQueueName ||
                x.QueueName == CustomerManagementOrderRequestQueueName ||
                x.QueueName == ReadingOrderRequestQueueName ||
                x.QueueName == UnplannedOrderResponseQueueName
            ).ToList();

            return queueItems;
        }

        public static List<StandardHesIntegrationQueueInfo> GetDefaultListenerQueuesInfo()
        {
            List<StandardHesIntegrationQueueInfo> queueItems = QueueInfos.Where(x =>
                x.QueueName == PublishLoadProfileQueueName ||
                x.QueueName == PublishReadingsQueueName ||
                x.QueueName == PublishCommissioningQueueName ||
                x.QueueName == LowVoltageNetworkInventoryResponseQueueName ||
                x.QueueName == SupplyPointResponseQueueName ||
                x.QueueName == MeterResponseQueueName ||
                x.QueueName == SupplyPointMeterInventoryResponseQueueName ||
                x.QueueName == OperatorResponseQueueName ||
                x.QueueName == OperationalUnitResponseQueueName ||
                x.QueueName == CustomerManagementOrderResponseQueueName ||
                x.QueueName == CustomerManagementOrderPublishQueueName ||
                x.QueueName == ReadingOrderResponseQueueName ||
                x.QueueName == ReadingOrderPublishQueueName ||
                x.QueueName == UnplannedOrderRequestQueueName
            ).ToList();

            return queueItems;
        }

        public static string GetBaseQueueName(string queueName)
        {
            if (queueName.IsNullOrEmpty())
                return null;

            string baseQueueName = QueueInfos.FirstOrDefault(x => queueName.Contains(x.QueueName))?.QueueName;

            return baseQueueName;
        }

        public static string GetCompanyIdPrefix(string queueName)
        {
            if (queueName.IsNullOrEmpty())
                return null;

            var baseQueueName = GetBaseQueueName(queueName);

            if (baseQueueName.IsNullOrEmpty())
                return null;

            var baseIdx = queueName.IndexOf($"/{baseQueueName}");
            if (baseIdx <= 0)
                return null;

            var result = queueName.Substring(0, baseIdx);

            return result;
        }
    }
}
