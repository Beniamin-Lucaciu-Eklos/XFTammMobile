using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    public static class TammMobileWorkOrderExtensions
    {
        public static WorkOrderContentV1 BuildWorkOrderContent(this WfmWorkForceOrderRequestV1 request, ITrnContext context)
        {
            Func<IEnumerable<TammMobileActivityOutcomeV1>, string, TammMobileActivityOutcomeV1> getActivityOutcome = (outcomeItems, activityCode) =>
             {
                 return outcomeItems.Where(x => x.ActivityCode == activityCode).FirstOrDefault();
             };

            string raw = null;

            if (request != null)
            {
                List<TammMobileActivityOutcomeV1> tmmOutcome = request.WorkForceResult.ExtractTammMobileWorkOrder(context);

                switch (request.Service.Value)
                {
                    case MdmServiceKind.Electric:
                        {
                            switch (request.Code)
                            {
                                case MdmWorkOrderCode.ContractDataVariations:
                                    {
                                        var content = new WorkOrderContractDataVariationsElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.AccountTransfer:
                                    {
                                        var content = new WorkOrderAccountTransferElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.DataReading:
                                    {
                                        var content = new WorkOrderDataReadingElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.DeviceDataReading:
                                    {
                                        var content = new WorkOrderDeviceDataReadingElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.DeviceReprogramming:
                                    {
                                        var commands = new List<CommandContentV1>();

                                        var outcomeDiagnosticsReset = getActivityOutcome(tmmOutcome, MdmCommandCode.DiagnosticsReset);

                                        if (outcomeDiagnosticsReset != null)
                                        {
                                            var command = new CommandContentV1()
                                            {
                                                Code = MdmCommandCode.DiagnosticsReset,
                                                Raw = (new DiagnosticsResetElectricCommandContentV1()).TrySerializeAsJson(context),
                                            };

                                            commands.Add(command);
                                        }

                                        var content = new WorkOrderDeviceReprogrammingElectricContentExtendedV1()
                                        {
                                            Commands = commands,
                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.Installation:
                                    {
                                        var content = new WorkOrderInstallationElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.EmergencyInstallation:
                                    {
                                        var outcome = getActivityOutcome(tmmOutcome, MdmCommandCode.Installation);

                                        var content = new WorkOrderEmergencyInstallationElectricContentExtendedV1()
                                        {
                                            AvailablePowerT1 = outcome?.ProgrammingParameters?.AvailablePowerT1,
                                            AvailablePowerT2 = outcome?.ProgrammingParameters?.AvailablePowerT2,
                                            AvailablePowerT3 = outcome?.ProgrammingParameters?.AvailablePowerT3,
                                            AvailablePowerT4 = outcome?.ProgrammingParameters?.AvailablePowerT4,
                                            AvailablePowerT5 = outcome?.ProgrammingParameters?.AvailablePowerT5,
                                            AvailablePowerT6 = outcome?.ProgrammingParameters?.AvailablePowerT6,
                                            BidirectionalSupply = outcome?.ProgrammingParameters?.BidirectionalSupply,
                                            BillingPeriodicity = outcome?.ProgrammingParameters?.BillingPeriodicity,
                                            BillingStartDate = outcome?.ProgrammingParameters?.BillingStartDate,
                                            CalendarCode = outcome?.ProgrammingParameters?.CalendarCode,
                                            DeviceDisplayCode = outcome?.ProgrammingParameters?.DeviceDisplayCode,
                                            DeviceDisplayCustomerCode = outcome?.ProgrammingParameters?.DeviceDisplayCustomerCode,
                                            DeviceDisplayCustomMessages = outcome?.ProgrammingParameters?.DeviceDisplayCustomMessages,
                                            DeviceDisplaySupplyContractStartDate = outcome?.ProgrammingParameters?.DeviceDisplaySupplyContractStartDate,
                                            DeviceDisplayTraderDescription = outcome?.ProgrammingParameters?.DeviceDisplayTraderDescription,
                                            DeviceDisplayTraderPhoneNumber = outcome?.ProgrammingParameters?.DeviceDisplayTraderPhoneNumber,
                                            DisconnectableSupply = outcome?.ProgrammingParameters?.AutomaticSupplyBreak,
                                            EngagedPowerT1 = outcome?.ProgrammingParameters?.EngagedPowerT1,
                                            EngagedPowerT2 = outcome?.ProgrammingParameters?.EngagedPowerT2,
                                            EngagedPowerT3 = outcome?.ProgrammingParameters?.EngagedPowerT3,
                                            EngagedPowerT4 = outcome?.ProgrammingParameters?.EngagedPowerT4,
                                            EngagedPowerT5 = outcome?.ProgrammingParameters?.EngagedPowerT5,
                                            EngagedPowerT6 = outcome?.ProgrammingParameters?.EngagedPowerT6,
                                            LoadProfileSamplingFrequency = outcome?.ProgrammingParameters?.LoadProfileSamplingFrequency,
                                            PegiCode = outcome?.ProgrammingParameters?.PegiCode,
                                            PrimaryElementRatioTransformer = outcome?.ProgrammingParameters?.PrimaryElementRatioTransformer,
                                            ReductionFactor = outcome?.ProgrammingParameters?.ReductionFactor,
                                            SecondaryElementRatioTransformer = outcome?.ProgrammingParameters?.SecondaryElementRatioTransformer,
                                            SupplyEndDate = outcome?.ProgrammingParameters?.SupplyEndDate,
                                            SupplyStartDate = outcome?.ProgrammingParameters?.SupplyStartDate,
                                            SupplyStatus = outcome?.ProgrammingParameters?.SupplyStatus,
                                            TariffCode = outcome?.ProgrammingParameters?.TariffCode,
                                            Tsen = outcome?.ProgrammingParameters?.Tsen,
                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.Removal:
                                    {
                                        var content = new WorkOrderRemovalElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.SupplyActivation:
                                    {
                                        var content = new WorkOrderSupplyActivationElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.SupplyActivationPostArrearage:
                                    {
                                        var content = new WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.SupplyDisconnection:
                                    {
                                        var content = new WorkOrderSupplyDisconnectionElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                                    {
                                        var content = new WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;
                                case MdmWorkOrderCode.SupplyReductionForArrearage:
                                    {
                                        var content = new WorkOrderSupplyReductionForArrearageElectricContentExtendedV1()
                                        {

                                        };
                                        raw = content.SerializeAsJson(context);
                                    }
                                    break;

                                default:
                                    throw new TrnNotSupportedException($"Build Work order content from Wfm Work force order request with code {request.Code} for service {request.Service.Value} not supported");

                            }
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Build Work order content from Wfm Work force order request with code {request.Code} for service {request.Service.Value} not supported");
                }
            }

            var woContent = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = raw
            };

            return woContent;
        }



    }
}