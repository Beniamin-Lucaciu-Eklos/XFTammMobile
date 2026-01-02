using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public class StandardHesIntegrationQueueRecognizer
    {
        private static readonly IReadOnlyList<StandardHesIntegrationQueueXmlInfo> _receivingQueuesInfo = new List<StandardHesIntegrationQueueXmlInfo>
        {
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.Unknown, string.Empty, string.Empty),

            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.PublishReadings_1_0, "ReadingPublish-1.0.xsd", "http://tamm.terranovasoftware.eu/measures/readings/publishes/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.PublishLoadProfiles_1_0, "LoadProfilePublish-1.0.xsd", "http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.PublishCommissioning_1_0, "CommissioningPublish-1.0.xsd", "http://tamm.terranovasoftware.eu/commissioning/publishes/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryResponse_1_0, "LowVoltageNetworkInventoryResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.SupplyPointResponse_1_0, "SupplyPointResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.MeterResponse_1_0, "MeterResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.SupplyPointMeterInventoryResponse_1_0, "SupplyPointMeterInventoryResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.OperatorResponse_1_0, "OperatorResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.OperationalUnitResponse_1_0, "OperationalUnitResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.CustomerManagementOrderResponse_1_0, "CustomerManagementOrderResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.ReadingOrderResponse_1_0, "ReadingOrderResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.UnplannedOrderRequest_1_0, "UnplannedOrderRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/unplannedorders/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.CustomerManagementOrderPublish_1_0, "CustomerManagementOrderPublish-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/customermanagementorders/publishes/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.ReadingOrderPublish_1_0, "ReadingOrderPublish-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/readingorders/publishes/1.0"),
        };

        private static readonly IReadOnlyList<StandardHesIntegrationQueueXmlInfo> _sendingQueuesInfo = new List<StandardHesIntegrationQueueXmlInfo>
        {
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.Unknown, string.Empty, string.Empty),

            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "LowVoltageNetworkInventoryRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.SupplyPointRequest_1_0, "SupplyPointRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/supplypoints/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.MeterRequest_1_0, "MeterRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/meters/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0, "SupplyPointMeterInventoryRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.OperatorRequest_1_0, "OperatorRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/operators/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0, "OperationalUnitRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/masterfiles/operationalunits/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0, "CustomerManagementOrderRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1, "CustomerManagementOrderRequest-1.1.xsd", "http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.1"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.ReadingOrderRequest_1_0, "ReadingOrderRequest-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/readingorders/requests/1.0"),
            new StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind.UnplannedOrderResponse_1_0, "UnplannedOrderResponse-1.0.xsd", "http://tamm.terranovasoftware.eu/workorders/unplannedorders/responses/1.0"),
        };

        private readonly Lazy<XElement> _xmlTree;
        private readonly Lazy<StandardHesIntegrationQueueXmlInfo> _receivingQueue;
        private readonly Lazy<StandardHesIntegrationQueueXmlInfo> _sendingQueue;

        public StandardHesIntegrationQueueRecognizer(string xml)
        {
            _xmlTree = new Lazy<XElement>(() =>
            {
                try
                {
                    return XElement.Parse(xml);
                }
                catch
                {
                    return XElement.Parse("<dummy />");
                }
            });

            Func<IReadOnlyList<StandardHesIntegrationQueueXmlInfo>, StandardHesIntegrationQueueXmlInfo> findWithNamespaceOrDefault = items =>
            {
                StandardHesIntegrationQueueXmlInfo info;

                try
                {
                    info = items.First(x => !x.Namespace.IsNullOrWhiteSpace()
                                                        && _xmlTree.Value.HasElementsWithNamespace(x.Namespace));
                }
                catch
                {
                    info = items.First(x => x.Kind == StandardHesIntegrationQueueKind.Unknown);
                }

                return info;
            };

            _receivingQueue = new Lazy<StandardHesIntegrationQueueXmlInfo>(() => findWithNamespaceOrDefault(_receivingQueuesInfo));

            _sendingQueue = new Lazy<StandardHesIntegrationQueueXmlInfo>(() => findWithNamespaceOrDefault(_sendingQueuesInfo));
        }

        public StandardHesIntegrationQueueXmlInfo ReceivingQueue => _receivingQueue.Value;
        public StandardHesIntegrationQueueXmlInfo SendingQueue => _sendingQueue.Value;
    }
}