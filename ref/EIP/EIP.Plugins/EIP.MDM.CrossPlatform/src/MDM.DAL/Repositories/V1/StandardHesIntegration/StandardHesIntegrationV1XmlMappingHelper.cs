using DBEnum;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        public static string MapXmlMessage(InternalCommandHesV1 command, StandardHesIntegrationQueueKind messageVersion, ITrnContext context)
        {
            switch (command.Service)
            {
                default:
                case MdmServiceKind.Electric:
                    return MapXmlMessageElectric(command, messageVersion, context);
            }
        }

        public static string MapXmlRequestMessageGrouped(List<InternalCommandHesV1> commands, Guid hesTicketForGroup, StandardHesIntegrationQueueKind messageVersion, ITrnContext context)
        {
            switch (commands.First().Service)
            {
                case MdmServiceKind.Electric:
                    return MapXmlMessageElectricGrouped(commands, hesTicketForGroup, messageVersion, context);
            }

            throw new TrnNotSupportedException($"Commands Grouped with service {commands.First().Service} not mapped yet!");
        }

        public static string MapXmlMessageElectricGrouped(List<InternalCommandHesV1> commands, Guid hesTicketForGroup, StandardHesIntegrationQueueKind messageVersion, ITrnContext context)
        {
            string message = null;
            string code = commands.First().Code;

            switch (code)
            {
                case MdmCommandCode.TotalizersReading:
                case MdmCommandCode.DataReadingTotalizers:

                    switch (messageVersion)
                    {
                        case StandardHesIntegrationQueueKind.ReadingOrderRequest_1_0:
                        default:
                            message = GetReadingOrdersRequest(commands, hesTicketForGroup, context);
                            break;
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Commands Grouped for Work Order {commands.First().WorkOrderCode} and Service {commands.First().Service} not supported");
            }

            return message;
        }

        private static string MapXmlRequestMessageElectric(InternalCommandHesV1 command, StandardHesIntegrationQueueKind messageVersion, ITrnContext context)
        {
            string message = null;

            switch (command.Code)
            {
                //Supply Point
                case MdmCommandCode.AddSupplyPointToHes:
                    {
                        var content = command.Content.DeserializeJson<AddSupplyPointToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.SupplyPointRequest_1_0:
                            default:
                                message = GetSupplyPointCreate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateSupplyPointToHes:
                    {
                        var content = command.Content.DeserializeJson<UpdateSupplyPointToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.SupplyPointRequest_1_0:
                            default:
                                message = GetSupplyPointUpdate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveSupplyPointFromHes:
                    {
                        var content = command.Content.DeserializeJson<RemoveSupplyPointFromHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.SupplyPointRequest_1_0:
                            default:
                                message = GetSupplyPointRemove_Request(command, content);
                                break;
                        }
                    }
                    break;

                //Meter
                case MdmCommandCode.AddDeviceToHes:
                    {
                        var content = command.Content.DeserializeJson<AddDeviceToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.MeterRequest_1_0:
                            default:
                                message = GetMeterCreate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateDeviceToHes:
                    {
                        var content = command.Content.DeserializeJson<UpdateDeviceToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.MeterRequest_1_0:
                            default:
                                message = GetMeterUpdate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveDeviceFromHes:
                    {
                        var content = command.Content.DeserializeJson<RemoveDeviceFromHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.MeterRequest_1_0:
                            default:
                                message = GetMeterRemove_Request(command, content);
                                break;
                        }
                    }
                    break;

                //SupplyPoint-Meter
                case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                    {
                        var content = command.Content.DeserializeJson<AddDeviceToSupplyPointLinkToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0:
                            default:
                                message = GetDeviceToSupplyPointLinkCreate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                    {
                        var content = command.Content.DeserializeJson<UpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0:
                            default:
                                message = GetDeviceToSupplyPointLinkUpdate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                    {
                        var content = command.Content.DeserializeJson<RemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0:
                            default:
                                message = GetDeviceToSupplyPointLinkRemove_Request(command, content);
                                break;
                        }
                    }
                    break;

                //Operators
                case MdmCommandCode.AddWorkForceOperatorToHes:
                    {
                        var content = command.Content.DeserializeJson<AddWorkForceOperatorToHesCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.OperatorRequest_1_0:
                            default:
                                message = GetOperatorCreate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateWorkForceOperatorToHes:
                    {
                        var content = command.Content.DeserializeJson<UpdateWorkForceOperatorToHesCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.OperatorRequest_1_0:
                            default:
                                message = GetOperatorUpdate_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                    {
                        var content = command.Content.DeserializeJson<RemoveWorkForceOperatorFromHesCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.OperatorRequest_1_0:
                            default:
                                message = GetOperatorDelete_Request(command, content);
                                break;
                        }
                    }
                    break;

                //OperationalUnits
                case MdmCommandCode.AddOperationalUnitToHes:
                    {
                        var content = command.Content.DeserializeJson<AddOperationalUnitToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0:
                            default:
                                message = GetAddOperationalUnitToHes_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateOperationalUnitToHes:
                    {
                        var content = command.Content.DeserializeJson<UpdateOperationalUnitToHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0:
                            default:
                                message = GetUpdateOperationalUnitToHes_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveOperationalUnitFromHes:
                    {
                        var content = command.Content.DeserializeJson<RemoveOperationalUnitFromHesCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0:
                            default:
                                message = GetRemoveOperationalUnitFromHes_Request(command, content);
                                break;
                        }
                    }
                    break;

                //CustomerManagementOrder
                case MdmCommandCode.Installation:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderInstallationElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_Installation1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_Installation(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.Removal:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderRemovalElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_Removal1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_Removal(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SubstitutionWithoutReprogramming:
                case MdmCommandCode.Substitution:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderSubstitutionElectricContentExtendedV1>(context);

                        bool is1G2GSubstitution = IsSusbstitution1G2G(command.HesProtocolCode, content.ExpectedMeterCode);

                        if (is1G2GSubstitution)
                        {
                            switch (messageVersion)
                            {
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                    message = GetCustomerManagementOrderCreateRequest_Substitution1G2G1_1(command, content);
                                    break;
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                                default:
                                    message = GetCustomerManagementOrderCreateRequest_Substitution1G2G(command, content);
                                    break;
                            }
                        }
                        else
                        {
                            switch (messageVersion)
                            {
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                    message = GetCustomerManagementOrderCreateRequest_Substitution1_1(command, content);
                                    break;
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                                default:
                                    message = GetCustomerManagementOrderCreateRequest_Substitution(command, content);
                                    break;
                            }
                        }
                    }
                    break;

                case MdmCommandCode.ContractDataVariations:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderContractDataVariationsElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_ContractDataVariations1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_ContractDataVariations(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AccountTransfer:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderAccountTransferElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_AccountTransfer1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_AccountTransfer(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.DeviceReprogramming:
                    {
                        var content = command.Content.DeserializeJson<DeviceReprogrammingElectricCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_DeviceReprogramming1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_DeviceReprogramming(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.DiagnosticsReset:
                    {
                        var content = command.Content.DeserializeJson<DiagnosticsResetElectricCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_DiagnosticsReset1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_DiagnosticsReset(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyActivation:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderSupplyActivationElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_SupplyActivation1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_SupplyActivation(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyActivationPostArrearage:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_SupplyActivationPostArrearage1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_SupplyActivationPostArrearage(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyDisconnection:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_SupplyDisconnection1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_SupplyDisconnection(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyDisconnectionForArrearage:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_SupplyDisconnectionForArrearage1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_SupplyDisconnectionForArrearage(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyReductionForArrearage:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderSupplyReductionForArrearageElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_SupplyReductionForArrearage1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_SupplyReductionForArrearage(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.DeviceDisplayReprogramming:
                    {
                        var content = command.Content.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_DeviceDisplayReprogramming1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_DeviceDisplayReprogramming(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.TariffReprogramming:
                    {
                        var content = command.Content.DeserializeJson<TariffReprogrammingElectricCommandContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_TariffReprogramming1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_TariffReprogramming(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.CompleteMeasuresReading:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_CompleteMeasuresReading1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_CompleteMeasuresReading(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.LoadProfilesReading:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                message = GetCustomerManagementOrderCreateRequest_LoadProfilesReading1_1(command, content);
                                break;
                            case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                            default:
                                message = GetCustomerManagementOrderCreateRequest_LoadProfilesReading(command, content);
                                break;
                        }
                    }
                    break;


                case MdmCommandCode.TotalizersReading:
                    {
                        if (command.IsMassiveRemoteWorkOrder)
                        {
                            switch (messageVersion)
                            {
                                case StandardHesIntegrationQueueKind.ReadingOrderRequest_1_0:
                                default:
                                    message = GetReadingOrdersRequest(new List<InternalCommandHesV1>() { command }, command.HesTicket.Value, context);
                                    break;
                            }
                        }
                        else
                        {
                            var content = command.Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);

                            switch (messageVersion)
                            {
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                    message = GetCustomerManagementOrderCreateRequest_TotalizersReading1_1(command, content);
                                    break;
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                                default:
                                    message = GetCustomerManagementOrderCreateRequest_TotalizersReading(command, content);
                                    break;
                            }
                        }
                    }
                    break;

                case MdmCommandCode.Cancellation:
                    {
                        if (command.IsMassiveRemoteWorkOrder && command.LinkedCommandCode == MdmCommandCode.TotalizersReading)
                        {
                            switch (messageVersion)
                            {
                                case StandardHesIntegrationQueueKind.ReadingOrderRequest_1_0:
                                default:
                                    message = GetCancellationReadingOrdersRequest(new List<InternalCommandHesV1>() { command }, command.HesTicket.Value, context);
                                    break;
                            }
                        }
                        else
                        {
                            var content = command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(context);

                            switch (messageVersion)
                            {
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_1:
                                    message = GetCustomerManagementOrderCancellationRequest1_1(command, content);
                                    break;
                                case StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0:
                                default:
                                    message = GetCustomerManagementOrderCancellationRequest(command, content);
                                    break;
                            }
                        }
                    }
                    break;

                //Low Voltage Network
                case MdmCommandCode.AddSubstationToHes:
                    {
                        var addLvs = command.Content.DeserializeJson<AddSubstationToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GetAddSubstationToHes_Request(command, addLvs);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateSubstationToHes:
                    {
                        var updLvs = command.Content.DeserializeJson<UpdateSubstationToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GetUpdateSubstationToHes_Request(command, updLvs);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveSubstationFromHes:
                    {
                        var remLvs = command.Content.DeserializeJson<RemoveSubstationFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GetRemoveSubstationFromHes_Request(command, remLvs);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AddTransformerToHes:
                    {
                        var addLvt = command.Content.DeserializeJson<AddTransformerToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GetAddTransformerToHes_Request(command, addLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveTransformerFromHes:
                    {
                        var remLvt = command.Content.DeserializeJson<RemoveTransformerFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GetRemoveTransformerFromHes_Request(command, remLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                    {
                        var addSpLvt = command.Content.DeserializeJson<AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GeAddSupplyPointToTransformerLinkToHes_Request(command, addSpLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                    {
                        var remSpLvt = command.Content.DeserializeJson<RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GeRemoveSupplyPointToTransformerLinkFromHes_Request(command, remSpLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AddLineToTransformerLinkToHes:
                    {
                        var content = command.Content.DeserializeJson<AddLineToTransformerLinkToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GetAddLineToTransformerLinkToHes_Request(command, content);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                    {
                        var content = command.Content.DeserializeJson<RemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0:
                            default:
                                message = GeRemoveLineToTransformerLinkFromHes_Request(command, content);
                                break;
                        }
                    }
                    break;                

                default:
                    throw new TrnNotSupportedException($"Command REQUEST ({command.CleanId}) with Code {command.Code} for Service {command.Service} not mapped yet!");
            }

            return message;
        }

        private static string MapXmlResponseMessageElectric(InternalCommandHesV1 command, StandardHesIntegrationQueueKind messageVersion, ITrnContext context)
        {
            string message = null;

            switch (command.Code)
            {
                case MdmCommandResponseCode.UnplannedOrder:
                    {
                        var content = command.Content.DeserializeJson<WorkOrderResponseV1>(context);

                        switch (messageVersion)
                        {
                            case StandardHesIntegrationQueueKind.UnplannedOrderResponse_1_0:
                                message = GetUnplannedOrder_Response(command, content);
                                break;

                            default:
                                throw new TrnNotSupportedException($"Command RESPONSE ({command.CleanId}) with Code {command.Code} for Service {command.Service} not mapped yet!");
                        }
                    }
                    break;
            }

            return message;
        }

        public static string MapXmlMessageElectric(InternalCommandHesV1 command, StandardHesIntegrationQueueKind messageVersion, ITrnContext context)
        {
            string message = command.IsRequest ? MapXmlRequestMessageElectric(command, messageVersion, context) : MapXmlResponseMessageElectric(command, messageVersion, context);
            return message;
        }

        public static StandardHesIntegrationQueueKind GetXmlMessageVersionForCompanyOrDefault(string queueName, string serverFeaturesRaw)
        {
            var queueInfo = StandardHesIntegrationConstants.QueueInfos.Where(x => x.QueueName.ToLower().Contains(queueName.ToLower())).FirstOrDefault();
            var messageVersion = queueInfo.DefaultMessageVersion;

            if (serverFeaturesRaw.IsNullOrWhiteSpace())
                return messageVersion;

            var queueSettingsForCompany = serverFeaturesRaw.Split(new string[] { TrnSeparators.ValuesSeparator }, StringSplitOptions.None);

            foreach (var queueSetting in queueSettingsForCompany)
            {
                var queueSettingNameAndVersion = queueSetting.Split(new string[] { TrnSeparators.PropertiesSeparator }, StringSplitOptions.None);
                if (queueSettingNameAndVersion == null || queueSettingNameAndVersion.Length != 2)
                    continue;

                var queueSettingName = queueSettingNameAndVersion[0];
                var queueSettingVersion = queueSettingNameAndVersion[1];

                if (!queueSettingName.IsNullOrWhiteSpace() && !queueSettingVersion.IsNullOrWhiteSpace()
                    && queueInfo.QueueName.ToLower().Contains(queueSettingName.ToLower()) &&
                    DBEnum<StandardHesIntegrationQueueKind>.TryParseDBValue(queueSettingVersion, out messageVersion))
                {
                    return messageVersion;
                }
            }

            return messageVersion;
        }

        public static string BuildRequestIdentifier(InternalCommandHesV1 requestCommand)
        {
            var requestIdentifier = requestCommand.HesTicket?.ToString() ?? Guid.NewGuid().ToString();

            return requestIdentifier;
        }

        public static string BuildFailureInfoMessageFromXmlErrorInfo(string errorCode, string errorMessage)
        {
            return new string[] { errorCode, errorMessage }.SafeJoinNoNulls(TrnSeparators.ValuesSeparator);
        }

        public static bool IsSusbstitution1G2G(string removedMeterHesProtocol, string installedMeterExpectedCode)
        {
            bool isRemovedMeter1G = removedMeterHesProtocol.IsNullOrWhiteSpace() || !removedMeterHesProtocol.StartsWith(MdmConstants.EnelHesProtocolCode2GPrefix);
            bool isInstalledMeter2G = !installedMeterExpectedCode.IsNullOrWhiteSpace() && MdmElectricMeterCode.Enel2GMeterCodes.Contains(installedMeterExpectedCode);

            return isRemovedMeter1G && isInstalledMeter2G;
        }

        public static void FillValues(InternalReadingRawDataV1 item, string rawValue)
        {
            if (rawValue.IsNullOrEmpty() || item == null)
                return;

            string[] sampleValues = rawValue.Split('$');
            item.Value = Convert.ToDouble(sampleValues[0], CultureInfo.InvariantCulture);
            if (sampleValues.Length > 1)
                item.ValueRate1 = Convert.ToDouble(sampleValues[1], CultureInfo.InvariantCulture);
            if (sampleValues.Length > 2)
                item.ValueRate2 = Convert.ToDouble(sampleValues[2], CultureInfo.InvariantCulture);
            if (sampleValues.Length > 3)
                item.ValueRate3 = Convert.ToDouble(sampleValues[3], CultureInfo.InvariantCulture);
            if (sampleValues.Length > 4)
                item.ValueRate4 = Convert.ToDouble(sampleValues[4], CultureInfo.InvariantCulture);
            if (sampleValues.Length > 5)
                item.ValueRate5 = Convert.ToDouble(sampleValues[5], CultureInfo.InvariantCulture);
            if (sampleValues.Length > 6)
                item.ValueRate6 = Convert.ToDouble(sampleValues[6], CultureInfo.InvariantCulture);
        }
    }
}
