using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        private static CustomerManagementOrderRequest CreateBaseCustomerManagementOrderRequest(InternalCommandHesV1 request)
        {
            var cmoRequest = new CustomerManagementOrderRequest()
            {
                RequestId = BuildRequestIdentifier(request),
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                Action = CustomerManagementOrderRequestAction.Create,
            };

            cmoRequest.Create = new CustomerManagementOrderRequestCreate()
            {
                ExecutionMode = MapExecutionModeForCmoRequest(request.WorkOrderExecutionMode, request.WorkOrderExecutionModeStrategy),
                SupplyPointCode = request.SupplyPointCode,
                SupplyPointGroup = request.SupplyPointGroup,
                DueDate = request.DueDate.AsUnspecified(),
                StartDate = (request.StartDate ?? DateTime.Now).AsUnspecified(),
                ExternalId = request.WorkOrder?.ExternalId,
            };

            if (request.WorkForceInfo != null)
            {
                cmoRequest.Create.WorkForceInfo = new CustomerManagementOrderRequestCreateWorkForceInfo()
                {
                    CustomerPhoneNumber = request.WorkForceInfo.CustomerPhoneNumber,
                    OperationalUnitId = request.WorkForceInfo.OperationalUnitExternalId,
                    OperatorId = request.WorkForceInfo.OperatorExternalId,
                    OperatorNotes = request.WorkForceInfo.Notes,
                    PositionAddress = request.WorkForceInfo.PositionAddress,
                    PositionMunicipality = request.WorkForceInfo.PositionMunicipality,
                    CustomerDescription = request.WorkForceInfo.CustomerDescription,
                };

                if (request.WorkForceInfo.AppointmentDate.HasValue)
                {
                    cmoRequest.Create.WorkForceInfo.AppointmentDateSpecified = true;
                    cmoRequest.Create.WorkForceInfo.AppointmentDate = request.WorkForceInfo.AppointmentDate.Value.AsUnspecified();
                }
            }

            return cmoRequest;
        }

        private static CustomerManagementOrderRequest1_1 CreateBaseCustomerManagementOrderRequest1_1(InternalCommandHesV1 request)
        {
            var cmoRequest = new CustomerManagementOrderRequest1_1()
            {
                RequestId = BuildRequestIdentifier(request),
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                Action = CustomerManagementOrderRequestAction1_1.Create,
            };

            cmoRequest.Create = new CustomerManagementOrderRequestCreate1_1()
            {
                ExecutionMode = MapExecutionModeForCmoRequest1_1(request.WorkOrderExecutionMode, request.WorkOrderExecutionModeStrategy),
                SupplyPointCode = request.SupplyPointCode,
                SupplyPointGroup = request.SupplyPointGroup,
                DueDate = request.DueDate.AsUnspecified(),
                StartDate = (request.StartDate ?? DateTime.Now).AsUnspecified(),
                ExternalId = request.WorkOrder?.ExternalId,
            };

            if (request.WorkForceInfo != null)
            {
                cmoRequest.Create.WorkForceInfo = new CustomerManagementOrderRequestCreateWorkForceInfo1_1()
                {
                    CustomerPhoneNumber = request.WorkForceInfo.CustomerPhoneNumber,
                    OperationalUnitId = request.WorkForceInfo.OperationalUnitExternalId,
                    OperatorId = request.WorkForceInfo.OperatorExternalId,
                    OperatorNotes = request.WorkForceInfo.Notes,
                    PositionAddress = request.WorkForceInfo.PositionAddress,
                    PositionMunicipality = request.WorkForceInfo.PositionMunicipality,
                    CustomerDescription = request.WorkForceInfo.CustomerDescription,
                };

                if (request.WorkForceInfo.AppointmentDate.HasValue)
                {
                    cmoRequest.Create.WorkForceInfo.AppointmentDateSpecified = true;
                    cmoRequest.Create.WorkForceInfo.AppointmentDate = request.WorkForceInfo.AppointmentDate.Value.AsUnspecified();
                }
            }

            return cmoRequest;
        }

        public static string GetCustomerManagementOrderCreateRequest_ContractDataVariations(InternalCommandHesV1 command, WorkOrderContractDataVariationsElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.ContractDataVariations;

            cmoRequest.Create.ContractDataVariations = new CustomerManagementOrderRequestCreateContractDataVariations()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.ContractDataVariations.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.ContractDataVariations.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.SupplyEndDateSpecified = true;
                cmoRequest.Create.ContractDataVariations.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.SupplyStartDateSpecified = true;
                cmoRequest.Create.ContractDataVariations.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_ContractDataVariations1_1(InternalCommandHesV1 command, WorkOrderContractDataVariationsElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.ContractDataVariations;

            cmoRequest.Create.ContractDataVariations = new CustomerManagementOrderRequestCreateContractDataVariations1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType1_1(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.ContractDataVariations.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.ContractDataVariations.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.SupplyEndDateSpecified = true;
                cmoRequest.Create.ContractDataVariations.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.ContractDataVariations.SupplyStartDateSpecified = true;
                cmoRequest.Create.ContractDataVariations.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_AccountTransfer(InternalCommandHesV1 command, WorkOrderAccountTransferElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.AccountTransfer;

            cmoRequest.Create.AccountTransfer = new CustomerManagementOrderRequestCreateAccountTransfer()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.AccountTransfer.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.AccountTransfer.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.AccountTransfer.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.AccountTransfer.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.AccountTransfer.SupplyEndDateSpecified = true;
                cmoRequest.Create.AccountTransfer.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.AccountTransfer.SupplyStartDateSpecified = true;
                cmoRequest.Create.AccountTransfer.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_AccountTransfer1_1(InternalCommandHesV1 command, WorkOrderAccountTransferElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.AccountTransfer;

            cmoRequest.Create.AccountTransfer = new CustomerManagementOrderRequestCreateAccountTransfer1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType1_1(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.AccountTransfer.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.AccountTransfer.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.AccountTransfer.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.AccountTransfer.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.AccountTransfer.SupplyEndDateSpecified = true;
                cmoRequest.Create.AccountTransfer.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.AccountTransfer.SupplyStartDateSpecified = true;
                cmoRequest.Create.AccountTransfer.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyActivation(InternalCommandHesV1 command, WorkOrderSupplyActivationElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.SupplyActivation;

            cmoRequest.Create.SupplyActivation = new CustomerManagementOrderRequestCreateSupplyActivation()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusActivatedType.Activated,
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivation.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivation.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivation.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivation.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.SupplyActivation.SupplyEndDateSpecified = true;
                cmoRequest.Create.SupplyActivation.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.SupplyActivation.SupplyStartDateSpecified = true;
                cmoRequest.Create.SupplyActivation.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyActivation1_1(InternalCommandHesV1 command, WorkOrderSupplyActivationElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.SupplyActivation;

            cmoRequest.Create.SupplyActivation = new CustomerManagementOrderRequestCreateSupplyActivation1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusActivatedType1_1.Activated,
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivation.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivation.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivation.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivation.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.SupplyActivation.SupplyEndDateSpecified = true;
                cmoRequest.Create.SupplyActivation.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.SupplyActivation.SupplyStartDateSpecified = true;
                cmoRequest.Create.SupplyActivation.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_DeviceReprogramming(InternalCommandHesV1 command, DeviceReprogrammingElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.DeviceReprogramming;

            cmoRequest.Create.DeviceReprogramming = new CustomerManagementOrderRequestCreateDeviceReprogramming()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.DeviceReprogramming.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.DeviceReprogramming.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.SupplyEndDateSpecified = true;
                cmoRequest.Create.DeviceReprogramming.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.SupplyStartDateSpecified = true;
                cmoRequest.Create.DeviceReprogramming.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_DeviceReprogramming1_1(InternalCommandHesV1 command, DeviceReprogrammingElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.DeviceReprogramming;

            cmoRequest.Create.DeviceReprogramming = new CustomerManagementOrderRequestCreateDeviceReprogramming1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType1_1(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.DeviceReprogramming.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.DeviceReprogramming.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.SupplyEndDateSpecified = true;
                cmoRequest.Create.DeviceReprogramming.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.DeviceReprogramming.SupplyStartDateSpecified = true;
                cmoRequest.Create.DeviceReprogramming.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_DiagnosticsReset(InternalCommandHesV1 command, DiagnosticsResetElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.DiagnosticsReset;

            cmoRequest.Create.DiagnosticsReset = new CustomerManagementOrderRequestCreateDiagnosticsReset()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_DiagnosticsReset1_1(InternalCommandHesV1 command, DiagnosticsResetElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.DiagnosticsReset;

            cmoRequest.Create.DiagnosticsReset = new CustomerManagementOrderRequestCreateDiagnosticsReset1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Installation(InternalCommandHesV1 command, WorkOrderInstallationElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.Installation;

            cmoRequest.Create.Installation = new CustomerManagementOrderRequestCreateInstallation()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
                ExpectedMeterType = MapExpectedMeterType(request.ExpectedMeterCode),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Installation.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Installation.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Installation.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Installation.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.Installation.SupplyEndDateSpecified = true;
                cmoRequest.Create.Installation.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.Installation.SupplyStartDateSpecified = true;
                cmoRequest.Create.Installation.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Installation1_1(InternalCommandHesV1 command, WorkOrderInstallationElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.Installation;

            cmoRequest.Create.Installation = new CustomerManagementOrderRequestCreateInstallation1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType1_1(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
                ExpectedMeterType = MapExpectedMeterType1_1(request.ExpectedMeterCode),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Installation.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Installation.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Installation.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Installation.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.Installation.SupplyEndDateSpecified = true;
                cmoRequest.Create.Installation.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.Installation.SupplyStartDateSpecified = true;
                cmoRequest.Create.Installation.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Substitution(InternalCommandHesV1 command, WorkOrderSubstitutionElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.Substitution;

            cmoRequest.Create.Substitution = new CustomerManagementOrderRequestCreateSubstitution()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
                ExpectedMeterType = MapExpectedMeterType(request.ExpectedMeterCode),
                ExpectedMeterSerialNumber = request.ExpectedDeviceSerialNumber,
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.Substitution.SupplyEndDateSpecified = true;
                cmoRequest.Create.Substitution.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.Substitution.SupplyStartDateSpecified = true;
                cmoRequest.Create.Substitution.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Substitution1_1(InternalCommandHesV1 command, WorkOrderSubstitutionElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.Substitution;

            cmoRequest.Create.Substitution = new CustomerManagementOrderRequestCreateSubstitution1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType1_1(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
                ExpectedMeterType = MapExpectedMeterType1_1(request.ExpectedMeterCode),
                ExpectedMeterSerialNumber = request.ExpectedDeviceSerialNumber,
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.Substitution.SupplyEndDateSpecified = true;
                cmoRequest.Create.Substitution.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.Substitution.SupplyStartDateSpecified = true;
                cmoRequest.Create.Substitution.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Substitution1G2G(InternalCommandHesV1 command, WorkOrderSubstitutionElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.Substitution1G2G;

            cmoRequest.Create.Substitution1G2G = new CustomerManagementOrderRequestCreateSubstitution1G2G()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
                ExpectedMeterType = MapExpectedMeterType(request.ExpectedMeterCode),
                ExpectedMeterSerialNumber = request.ExpectedDeviceSerialNumber,
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution1G2G.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution1G2G.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.SupplyEndDateSpecified = true;
                cmoRequest.Create.Substitution1G2G.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.SupplyStartDateSpecified = true;
                cmoRequest.Create.Substitution1G2G.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Substitution1G2G1_1(InternalCommandHesV1 command, WorkOrderSubstitutionElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.Substitution1G2G;

            cmoRequest.Create.Substitution1G2G = new CustomerManagementOrderRequestCreateSubstitution1G2G1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = MapSupplyStatusType1_1(request.SupplyStatus, request.ReductionFactor.Value),
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
                ExpectedMeterType = MapExpectedMeterType1_1(request.ExpectedMeterCode),
                ExpectedMeterSerialNumber = request.ExpectedDeviceSerialNumber,
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution1G2G.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.Substitution1G2G.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.SupplyEndDateSpecified = true;
                cmoRequest.Create.Substitution1G2G.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.Substitution1G2G.SupplyStartDateSpecified = true;
                cmoRequest.Create.Substitution1G2G.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Removal(InternalCommandHesV1 command, WorkOrderRemovalElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.Removal;

            cmoRequest.Create.Removal = new CustomerManagementOrderRequestCreateRemoval()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_Removal1_1(InternalCommandHesV1 command, WorkOrderRemovalElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.Removal;

            cmoRequest.Create.Removal = new CustomerManagementOrderRequestCreateRemoval1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyActivationPostArrearage(InternalCommandHesV1 command, WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.SupplyActivationPostArrearage;

            cmoRequest.Create.SupplyActivationPostArrearage = new CustomerManagementOrderRequestCreateSupplyActivationPostArrearage()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusActivatedType.Activated,
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyEndDateSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyStartDateSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyActivationPostArrearage1_1(InternalCommandHesV1 command, WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.SupplyActivationPostArrearage;

            cmoRequest.Create.SupplyActivationPostArrearage = new CustomerManagementOrderRequestCreateSupplyActivationPostArrearage1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BidirectionalSupply = request.BidirectionalSupply ?? false,
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                PegiCode = request.PegiCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                Powers = BuildPowers1_1(request.AvailablePowerT1, request.AvailablePowerT2, request.AvailablePowerT3, request.AvailablePowerT4, request.AvailablePowerT5, request.AvailablePowerT6, request.EngagedPowerT1, request.EngagedPowerT2, request.EngagedPowerT3, request.EngagedPowerT4, request.EngagedPowerT5, request.EngagedPowerT6, request.MaximumProducedPower),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusActivatedType1_1.Activated,
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
                Tsen = request.Tsen.Value.ToString(),
            };

            if (request.PrimaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.PrimaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.PrimaryElementRatioTransformer = request.PrimaryElementRatioTransformer.Value;
            }

            if (request.SecondaryElementRatioTransformer.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.SecondaryElementRatioTransformerSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.SecondaryElementRatioTransformer = request.SecondaryElementRatioTransformer.Value;
            }

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyEndDateSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyStartDateSpecified = true;
                cmoRequest.Create.SupplyActivationPostArrearage.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyDisconnection(InternalCommandHesV1 command, WorkOrderSupplyDisconnectionElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.SupplyDisconnection;

            cmoRequest.Create.SupplyDisconnection = new CustomerManagementOrderRequestCreateSupplyDisconnection()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusDisconnectedType.Disconnected,
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyDisconnection1_1(InternalCommandHesV1 command, WorkOrderSupplyDisconnectionElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.SupplyDisconnection;

            cmoRequest.Create.SupplyDisconnection = new CustomerManagementOrderRequestCreateSupplyDisconnection1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusDisconnectedType1_1.Disconnected,
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyDisconnectionForArrearage(InternalCommandHesV1 command, WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.SupplyDisconnectionForArrearage;

            cmoRequest.Create.SupplyDisconnectionForArrearage = new CustomerManagementOrderRequestCreateSupplyDisconnectionForArrearage()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusDisconnectedType.Disconnected,
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_SupplyDisconnectionForArrearage1_1(InternalCommandHesV1 command, WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.SupplyDisconnectionForArrearage;

            cmoRequest.Create.SupplyDisconnectionForArrearage = new CustomerManagementOrderRequestCreateSupplyDisconnectionForArrearage1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusDisconnectedType1_1.Disconnected,
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }


        public static string GetCustomerManagementOrderCreateRequest_SupplyReductionForArrearage(InternalCommandHesV1 command, WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.SupplyReductionForArrearage;

            cmoRequest.Create.SupplyReductionForArrearage = new CustomerManagementOrderRequestCreateSupplyReductionForArrearage()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusActivatedType.Activated,
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }


        public static string GetCustomerManagementOrderCreateRequest_SupplyReductionForArrearage1_1(InternalCommandHesV1 command, WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.SupplyReductionForArrearage;

            cmoRequest.Create.SupplyReductionForArrearage = new CustomerManagementOrderRequestCreateSupplyReductionForArrearage1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DisconnectableSupply = request.DisconnectableSupply ?? true,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReductionFactor = request.ReductionFactor.Value.ToString(),
                SupplyStatus = SupplyStatusActivatedType1_1.Activated,
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCancellationRequest(InternalCommandHesV1 command, CancellationCommandContentExtendedV1 request)
        {
            var cmoRequest = new CustomerManagementOrderRequest()
            {
                RequestId = BuildRequestIdentifier(command),
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                Action = CustomerManagementOrderRequestAction.Cancel,
            };

            var woCode = MapToWorkOrderCode(command.WorkOrderCode, command.LinkedCommandCode);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Cancel = new CustomerManagementOrderRequestCancel()
            {
                RequestId = request.RequestIdToCancel,
            };

            if(woCode.HasValue)
            {
                cmoRequest.Cancel.WorkOrderCode = woCode.Value;
                cmoRequest.Cancel.WorkOrderCodeSpecified = true;
            }
            else
            {
                cmoRequest.Cancel.WorkOrderCodeSpecified = false;
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCancellationRequest1_1(InternalCommandHesV1 command, CancellationCommandContentExtendedV1 request)
        {
            var cmoRequest = new CustomerManagementOrderRequest1_1()
            {
                RequestId = BuildRequestIdentifier(command),
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                Action = CustomerManagementOrderRequestAction1_1.Cancel,
            };

            var woCode = MapToWorkOrderCode1_1(command.WorkOrderCode, command.LinkedCommandCode);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Cancel = new CustomerManagementOrderRequestCancel1_1()
            {
                RequestId = request.RequestIdToCancel,
            };

            if (woCode.HasValue)
            {
                cmoRequest.Cancel.WorkOrderCode = woCode.Value;
                cmoRequest.Cancel.WorkOrderCodeSpecified = true;
            }
            else
            {
                cmoRequest.Cancel.WorkOrderCodeSpecified = false;
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_TotalizersReading(InternalCommandHesV1 command, WorkOrderDataReadingElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.TotalizersReading;

            DateTime defaultFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);

            Func<TotalizersReadingType> getType = () =>
            {
                switch (request.Criteria)
                {
                    case MdmDataReadingFilterMode.Billing:
                        {
                            if (request.BillingPeriod == MdmDataReadingBillingPeriod.Previous)
                                return TotalizersReadingType.PreviousBillingPeriod;
                            else
                                return TotalizersReadingType.LastBillingPeriod;
                        }

                    case MdmDataReadingFilterMode.Current:
                        return TotalizersReadingType.Instantaneous;

                    case MdmDataReadingFilterMode.Last:
                    case MdmDataReadingFilterMode.First:
                    case MdmDataReadingFilterMode.Equal:
                    default:
                        return TotalizersReadingType.Daily;
                }
            };

            var type = getType();

            cmoRequest.Create.TotalizersReading = new CustomerManagementOrderRequestCreateTotalizersReading()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                Type = type,
            };

            if (request.FromPeriod.HasValue && type == TotalizersReadingType.Daily)
            {
                cmoRequest.Create.TotalizersReading.FromPeriodSpecified = true;
                cmoRequest.Create.TotalizersReading.FromPeriod = request.FromPeriod.Value.AsUnspecified();
            }

            if (request.ToPeriod.HasValue && type == TotalizersReadingType.Daily)
            {
                cmoRequest.Create.TotalizersReading.ToPeriodSpecified = true;
                cmoRequest.Create.TotalizersReading.ToPeriod = request.ToPeriod.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_TotalizersReading1_1(InternalCommandHesV1 command, WorkOrderDataReadingElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.TotalizersReading;

            DateTime defaultFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);

            Func<TotalizersReadingType1_1> getType = () =>
            {
                switch (request.Criteria)
                {
                    case MdmDataReadingFilterMode.Billing:
                        {
                            if (request.BillingPeriod == MdmDataReadingBillingPeriod.Previous)
                                return TotalizersReadingType1_1.PreviousBillingPeriod;
                            else
                                return TotalizersReadingType1_1.LastBillingPeriod;
                        }

                    case MdmDataReadingFilterMode.Current:
                        return TotalizersReadingType1_1.Instantaneous;

                    case MdmDataReadingFilterMode.Last:
                    case MdmDataReadingFilterMode.First:
                    case MdmDataReadingFilterMode.Equal:
                    default:
                        return TotalizersReadingType1_1.Daily;
                }
            };

            var type = getType();

            cmoRequest.Create.TotalizersReading = new CustomerManagementOrderRequestCreateTotalizersReading1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                Type = type,
            };

            if (request.FromPeriod.HasValue && type == TotalizersReadingType1_1.Daily)
            {
                cmoRequest.Create.TotalizersReading.FromPeriodSpecified = true;
                cmoRequest.Create.TotalizersReading.FromPeriod = request.FromPeriod.Value.AsUnspecified();
            }

            if (request.ToPeriod.HasValue && type == TotalizersReadingType1_1.Daily)
            {
                cmoRequest.Create.TotalizersReading.ToPeriodSpecified = true;
                cmoRequest.Create.TotalizersReading.ToPeriod = request.ToPeriod.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_LoadProfilesReading(InternalCommandHesV1 command, WorkOrderDataReadingElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.LoadProfilesReading;

            cmoRequest.Create.LoadProfilesReading = new CustomerManagementOrderRequestCreateLoadProfilesReading()
            {
                //NOT IMPLEMENTED YET
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_LoadProfilesReading1_1(InternalCommandHesV1 command, WorkOrderDataReadingElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.LoadProfilesReading;

            cmoRequest.Create.LoadProfilesReading = new CustomerManagementOrderRequestCreateLoadProfilesReading1_1()
            {
                //NOT IMPLEMENTED YET
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_DeviceDisplayReprogramming(InternalCommandHesV1 command, DeviceDisplayReprogrammingElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.DeviceDisplayReprogramming;

            cmoRequest.Create.DeviceDisplayReprogramming = new CustomerManagementOrderRequestCreateDeviceDisplayReprogramming()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode)
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_DeviceDisplayReprogramming1_1(InternalCommandHesV1 command, DeviceDisplayReprogrammingElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.DeviceDisplayReprogramming;

            cmoRequest.Create.DeviceDisplayReprogramming = new CustomerManagementOrderRequestCreateDeviceDisplayReprogramming1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                PegiCode = request.PegiCode
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_TariffReprogramming(InternalCommandHesV1 command, TariffReprogrammingElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.TariffReprogramming;

            cmoRequest.Create.TariffReprogramming = new CustomerManagementOrderRequestCreateTariffReprogramming()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DeviceDisplay = BuildDeviceDisplay(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                Tariffs = BuildTariffs(request.TariffCode, request.TariffConfigurations),
            };

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.TariffReprogramming.SupplyEndDateSpecified = true;
                cmoRequest.Create.TariffReprogramming.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.TariffReprogramming.SupplyStartDateSpecified = true;
                cmoRequest.Create.TariffReprogramming.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_TariffReprogramming1_1(InternalCommandHesV1 command, TariffReprogrammingElectricCommandContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.TariffReprogramming;

            cmoRequest.Create.TariffReprogramming = new CustomerManagementOrderRequestCreateTariffReprogramming1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
                BillingPeriodicity = request.BillingPeriodicity.Value.ToString(),
                BillingStartDate = request.BillingStartDate.Value.AsUnspecified(),
                CalendarCode = request.CalendarCode,
                DeviceDisplay = BuildDeviceDisplay1_1(request.DeviceDisplayCode, request.DeviceDisplayCustomerCode, request.DeviceDisplayTraderDescription, request.DeviceDisplayTraderPhoneNumber, request.DeviceDisplaySupplyContractStartDate, request.DeviceDisplayCustomMessages, request.DeviceDisplayMessageMode),
                ReadingDay = request.ReadingDay.Value.ToString(),
                ReadingMonth = request.ReadingMonth.Value.ToString(),
                ReadingRecurrence = request.ReadingRecurrence.Value.ToString(),
                Tariffs = BuildTariffs1_1(request.TariffCode, request.TariffConfigurations),
            };

            if (request.SupplyEndDate.HasValue)
            {
                cmoRequest.Create.TariffReprogramming.SupplyEndDateSpecified = true;
                cmoRequest.Create.TariffReprogramming.SupplyEndDate = request.SupplyEndDate.Value.AsUnspecified();
            }

            if (request.SupplyStartDate.HasValue)
            {
                cmoRequest.Create.TariffReprogramming.SupplyStartDateSpecified = true;
                cmoRequest.Create.TariffReprogramming.SupplyStartDate = request.SupplyStartDate.Value.AsUnspecified();
            }

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_CompleteMeasuresReading(InternalCommandHesV1 command, WorkOrderDataReadingElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode.CompleteMeasuresReading;

            cmoRequest.Create.CompleteMeasuresReading = new CustomerManagementOrderRequestCreateCompleteMeasuresReading()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCustomerManagementOrderCreateRequest_CompleteMeasuresReading1_1(InternalCommandHesV1 command, WorkOrderDataReadingElectricContentExtendedV1 request)
        {
            var cmoRequest = CreateBaseCustomerManagementOrderRequest1_1(command);

            cmoRequest.CompanyCode = request.CompanyCode;
            cmoRequest.Create.WorkOrderCode = WorkOrderCode1_1.CompleteMeasuresReading;

            cmoRequest.Create.CompleteMeasuresReading = new CustomerManagementOrderRequestCreateCompleteMeasuresReading1_1()
            {
                MeterSerialNumber = command.TargetExternalId.IfNullOrEmpty(() => command.DeviceSerialNumber),
            };

            return cmoRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static Powers BuildPowers(uint? availablePowerT1, uint? availablePowerT2, uint? availablePowerT3, uint? availablePowerT4, uint? availablePowerT5, uint? availablePowerT6, uint? engagedPowerT1, uint? engagedPowerT2, uint? engagedPowerT3, uint? engagedPowerT4, uint? engagedPowerT5, uint? engagedPowerT6, uint? maximumProducedPower)
        {
            var powers = new Powers()
            {
                AvailablePowerT1 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT1)),
                AvailablePowerT2 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT2)),
                AvailablePowerT3 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT3)),
                AvailablePowerT4 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT4)),
                AvailablePowerT5 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT5)),
                AvailablePowerT6 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT6)),
                EngagedPowerT1 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT1)),
                EngagedPowerT2 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT2)),
                EngagedPowerT3 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT3)),
                EngagedPowerT4 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT4)),
                EngagedPowerT5 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT5)),
                EngagedPowerT6 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT6)),
            };

            if (maximumProducedPower.HasValue)
            {
                powers.MaximumProducedPowerSpecified = true;
                powers.MaximumProducedPower = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(maximumProducedPower));
            }

            return powers;
        }

        private static Powers1_1 BuildPowers1_1(uint? availablePowerT1, uint? availablePowerT2, uint? availablePowerT3, uint? availablePowerT4, uint? availablePowerT5, uint? availablePowerT6, uint? engagedPowerT1, uint? engagedPowerT2, uint? engagedPowerT3, uint? engagedPowerT4, uint? engagedPowerT5, uint? engagedPowerT6, uint? maximumProducedPower)
        {
            var powers = new Powers1_1()
            {
                AvailablePowerT1 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT1)),
                AvailablePowerT2 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT2)),
                AvailablePowerT3 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT3)),
                AvailablePowerT4 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT4)),
                AvailablePowerT5 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT5)),
                AvailablePowerT6 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(availablePowerT6)),
                EngagedPowerT1 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT1)),
                EngagedPowerT2 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT2)),
                EngagedPowerT3 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT3)),
                EngagedPowerT4 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT4)),
                EngagedPowerT5 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT5)),
                EngagedPowerT6 = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(engagedPowerT6)),
            };

            if (maximumProducedPower.HasValue)
            {
                powers.MaximumProducedPowerSpecified = true;
                powers.MaximumProducedPower = Convert.ToDecimal(StandardHesIntegrationV1XmlExtensions.ConvertWattTokWattOrDefault(maximumProducedPower));
            }

            return powers;
        }

        private static Tariffs BuildTariffs(string code, List<DayTariffConfigurationV1> configurations)
        {
            var tariffItems = new Tariffs()
            {
                TariffCode = code
            };

            if (configurations != null && configurations?.Count > 0)
            {
                tariffItems.WeeklyConfigurations = new TariffsWeeklyConfigurations();
                tariffItems.WeeklyConfigurations.Monday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Monday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Tuesday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Tuesday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Wednesday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Wednesday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Thursday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Thursday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Friday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Friday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Saturday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Saturday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Sunday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Sunday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Holiday = MapTariffsForDay(configurations.Where(x => x.Day == MdmTariffDay.Holiday).FirstOrDefault());
            }

            return tariffItems;
        }

        private static Tariffs1_1 BuildTariffs1_1(string code, List<DayTariffConfigurationV1> configurations)
        {
            var tariffItems = new Tariffs1_1()
            {
                TariffCode = code
            };

            if (configurations != null && configurations?.Count > 0)
            {
                tariffItems.WeeklyConfigurations = new TariffsWeeklyConfigurations1_1();
                tariffItems.WeeklyConfigurations.Monday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Monday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Tuesday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Tuesday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Wednesday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Wednesday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Thursday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Thursday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Friday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Friday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Saturday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Saturday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Sunday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Sunday).FirstOrDefault());
                tariffItems.WeeklyConfigurations.Holiday = MapTariffsForDay1_1(configurations.Where(x => x.Day == MdmTariffDay.Holiday).FirstOrDefault());
            }

            return tariffItems;
        }

        private static TariffConfiguration[] MapTariffsForDay(DayTariffConfigurationV1 mdmDayTariffConfiguration)
        {
            if (mdmDayTariffConfiguration == null || mdmDayTariffConfiguration.Configurations.IsNullOrEmpty())
                return null;

            mdmDayTariffConfiguration.Configurations = mdmDayTariffConfiguration.Configurations.OrderBy(x => x.EndTime).ToList();

            var mdmTiersCount = mdmDayTariffConfiguration.Configurations.Count();
            var dayTiers = new TariffConfiguration[mdmTiersCount];

            for (int i = 0; i < mdmTiersCount; i++)
            {
                var mdmDayTier = mdmDayTariffConfiguration.Configurations.ElementAt(i);

                int tmpId;
                if (!int.TryParse(mdmDayTier.Code, out tmpId))
                    throw new OperationCanceledException($"Could not parse DayTariffConfigurationV1.Code \"{mdmDayTier.Code}\" to a IdTOU (not a number?)");

                var dayTier = new TariffConfiguration()
                {
                    TariffId = tmpId.ToString()
                };

                if (i < mdmTiersCount - 1)
                {
                    dayTier.EndOfTariffHour = mdmDayTier.EndTime.Value.Hours;
                    dayTier.EndOfTariffMinutes = mdmDayTier.EndTime.Value.Minutes;
                }
                else
                {
                    dayTier.EndOfTariffHour = 0;
                    dayTier.EndOfTariffMinutes = 0;
                }

                dayTiers[i] = dayTier;
            }

            return dayTiers;
        }

        private static TariffConfiguration1_1[] MapTariffsForDay1_1(DayTariffConfigurationV1 mdmDayTariffConfiguration)
        {
            if (mdmDayTariffConfiguration == null || mdmDayTariffConfiguration.Configurations.IsNullOrEmpty())
                return null;

            mdmDayTariffConfiguration.Configurations = mdmDayTariffConfiguration.Configurations.OrderBy(x => x.EndTime).ToList();

            var mdmTiersCount = mdmDayTariffConfiguration.Configurations.Count();
            var dayTiers = new TariffConfiguration1_1[mdmTiersCount];

            for (int i = 0; i < mdmTiersCount; i++)
            {
                var mdmDayTier = mdmDayTariffConfiguration.Configurations.ElementAt(i);

                int tmpId;
                if (!int.TryParse(mdmDayTier.Code, out tmpId))
                    throw new OperationCanceledException($"Could not parse DayTariffConfigurationV1.Code \"{mdmDayTier.Code}\" to a IdTOU (not a number?)");

                var dayTier = new TariffConfiguration1_1()
                {
                    TariffId = tmpId.ToString()
                };

                if (i < mdmTiersCount - 1)
                {
                    dayTier.EndOfTariffHour = mdmDayTier.EndTime.Value.Hours;
                    dayTier.EndOfTariffMinutes = mdmDayTier.EndTime.Value.Minutes;
                }
                else
                {
                    dayTier.EndOfTariffHour = 0;
                    dayTier.EndOfTariffMinutes = 0;
                }

                dayTiers[i] = dayTier;
            }

            return dayTiers;
        }

        private static DeviceDisplay BuildDeviceDisplay(string code, string customerCode, string traderDesccription, string traderPhoneNumber, DateTime? supplyContractStartDate, List<string> customMessages, MdmDeviceDisplayMessageMode? messageMode)
        {
            var deviceDisplay = new DeviceDisplay()
            {
                DisplayCode = code,
                CustomerCode = customerCode,
                TraderDescription = traderDesccription,
                TraderPhoneNumber = traderPhoneNumber,
                CustomMessages = BuildDeviceDisplayCustomMessages(customMessages),
                MessageModeSpecified = messageMode.HasValue,
                MessageMode = MapMdmMessageMode(messageMode),
            };

            if (supplyContractStartDate.HasValue)
            {
                deviceDisplay.SupplyContractStartDateSpecified = true;
                deviceDisplay.SupplyContractStartDate = supplyContractStartDate.Value.AsUnspecified();
            }

            return deviceDisplay;
        }

        private static DeviceDisplay1_1 BuildDeviceDisplay1_1(string code, string customerCode, string traderDesccription, string traderPhoneNumber, DateTime? supplyContractStartDate, List<string> customMessages, MdmDeviceDisplayMessageMode? messageMode)
        {
            var deviceDisplay = new DeviceDisplay1_1()
            {
                DisplayCode = code,
                CustomerCode = customerCode,
                TraderDescription = traderDesccription,
                TraderPhoneNumber = traderPhoneNumber,
                CustomMessages = BuildDeviceDisplayCustomMessages1_1(customMessages),
                MessageModeSpecified = messageMode.HasValue,
                MessageMode = MapMdmMessageMode1_1(messageMode),
            };

            if (supplyContractStartDate.HasValue)
            {
                deviceDisplay.SupplyContractStartDateSpecified = true;
                deviceDisplay.SupplyContractStartDate = supplyContractStartDate.Value.AsUnspecified();
            }

            return deviceDisplay;
        }

        private static MessageModeType MapMdmMessageMode(MdmDeviceDisplayMessageMode? messageMode)
        {
            if (!messageMode.HasValue)
                return MessageModeType.Visualization;

            switch (messageMode.Value)
            {
                case MdmDeviceDisplayMessageMode.Configuration:
                    return MessageModeType.Configuration;

                default:
                case MdmDeviceDisplayMessageMode.Visualization:
                    return MessageModeType.Visualization;
            }
        }

        private static MessageModeType1_1 MapMdmMessageMode1_1(MdmDeviceDisplayMessageMode? messageMode)
        {
            if (!messageMode.HasValue)
                return MessageModeType1_1.Visualization;

            switch (messageMode.Value)
            {
                case MdmDeviceDisplayMessageMode.Configuration:
                    return MessageModeType1_1.Configuration;

                default:
                case MdmDeviceDisplayMessageMode.Visualization:
                    return MessageModeType1_1.Visualization;
            }
        }

        private static CustomMessagesType BuildDeviceDisplayCustomMessages(List<string> customMessages)
        {
            if (customMessages.IsNullOrEmpty() || customMessages.Where(x => !x.IsNullOrEmpty()).Count() == 0)
                return null;

            var customMessagesType = new CustomMessagesType();

            customMessagesType.CustomMessage1 = SearchForDeviceDisplayCustomMessageValue(customMessages, 1);
            customMessagesType.CustomMessage2 = SearchForDeviceDisplayCustomMessageValue(customMessages, 2);
            customMessagesType.CustomMessage3 = SearchForDeviceDisplayCustomMessageValue(customMessages, 3);
            customMessagesType.CustomMessage4 = SearchForDeviceDisplayCustomMessageValue(customMessages, 4);
            customMessagesType.CustomMessage5 = SearchForDeviceDisplayCustomMessageValue(customMessages, 5);

            return customMessagesType;
        }

        private static CustomMessagesType1_1 BuildDeviceDisplayCustomMessages1_1(List<string> customMessages)
        {
            if (customMessages.IsNullOrEmpty() || customMessages.Where(x => !x.IsNullOrEmpty()).Count() == 0)
                return null;

            var customMessagesType = new CustomMessagesType1_1();

            customMessagesType.CustomMessage1 = SearchForDeviceDisplayCustomMessageValue(customMessages, 1);
            customMessagesType.CustomMessage2 = SearchForDeviceDisplayCustomMessageValue(customMessages, 2);
            customMessagesType.CustomMessage3 = SearchForDeviceDisplayCustomMessageValue(customMessages, 3);
            customMessagesType.CustomMessage4 = SearchForDeviceDisplayCustomMessageValue(customMessages, 4);
            customMessagesType.CustomMessage5 = SearchForDeviceDisplayCustomMessageValue(customMessages, 5);

            return customMessagesType;
        }

        private static string SearchForDeviceDisplayCustomMessageValue(List<string> customMessages, int index)
        {
            if (customMessages == null || index == 0 || customMessages.Count < index)
                return null;

            return customMessages[index - 1];
        }

        private static SupplyStatusType MapSupplyStatusType(MdmSupplyStatus? status, uint reductionFactor)
        {
            var defaultSupplyStatus = reductionFactor > 0 ? SupplyStatusType.Activated : SupplyStatusType.Disconnected;

            if (!status.HasValue)
                return defaultSupplyStatus;

            switch (status.Value)
            {
                case MdmSupplyStatus.Activated:
                    return SupplyStatusType.Activated;
                case MdmSupplyStatus.Disconnected:
                    return SupplyStatusType.Disconnected;
                default:
                    throw new TrnNotSupportedException($"MdmSupplyStatus {status} not supported");
            }
        }

        private static SupplyStatusType1_1 MapSupplyStatusType1_1(MdmSupplyStatus? status, uint reductionFactor)
        {
            var defaultSupplyStatus = reductionFactor > 0 ? SupplyStatusType1_1.Activated : SupplyStatusType1_1.Disconnected;

            if (!status.HasValue)
                return defaultSupplyStatus;

            switch (status.Value)
            {
                case MdmSupplyStatus.Activated:
                    return SupplyStatusType1_1.Activated;
                case MdmSupplyStatus.Disconnected:
                    return SupplyStatusType1_1.Disconnected;
                default:
                    throw new TrnNotSupportedException($"MdmSupplyStatus {status} not supported (version 1.1)");
            }
        }

        public static InternalCommandV1 MapCustomerManagementOrderPublishOutcome(CustomerManagementOrderPublish publishItem)
        {
            Guid tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishItem.RequestId, out tempHesTkt) ? Guid.Parse(publishItem.RequestId) : (Guid?)null,
                ExecutionDate = publishItem.Execution?.ExecutionTimestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishCustomerManagementOrder,
                    Raw = publishItem.SerializeAsXml(Encoding.UTF8),
                },
                Status = MapMdmCommandStatus(publishItem.Outcome)
            };

            if (publishItem.Outcome == OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(publishItem.ErrorCode, publishItem.ErrorMessage)
                };
            }

            return item;
        }

        public static WorkForceCommandOutcomeContentV1 MapCustomerManagementOrderPublishForWorkForceOutcome(CustomerManagementOrderPublish publishItem)
        {
            var item = new WorkForceCommandOutcomeContentV1();
            item.Result = publishItem.Outcome == OutcomeType.Success;

            if (publishItem.Execution != null)
            {
                item.SerialNumber = publishItem.Execution.MeterSerialNumber;
                item.Readings = ParseCustomerManagementOrderPublishDataForReadings(publishItem);
                item.ExecutionDate = publishItem.Execution.ExecutionTimestamp;
                item.RemovedSerialNumber = publishItem.WorkOrderInfo.WorkOrderCode != WorkOrderCode.Removal ? publishItem.Execution.RemovedMeterSerialNumber : publishItem.Execution.MeterSerialNumber;
                item.DeviceInstallationDate = publishItem.Execution.MeterInstallationDateSpecified ? publishItem.Execution.MeterInstallationDate : null;
                item.DeviceRemovalDate = publishItem.Execution.MeterRemovalDateSpecified ? publishItem.Execution.MeterRemovalDate : null;
                item.RemovalCause = publishItem.Execution.MeterRemovalCause;
                item.RemovedDeviceStatus = publishItem.Execution.RemovedMeterInventoryStatusSpecified ? MapMeterInventoryStatus(publishItem.Execution.RemovedMeterInventoryStatus) : null;

                if (publishItem.Execution.Parameters != null)
                {
                    item.ExecutionParameters = new WorkOrderExecutionParametersV1();

                    if (!publishItem.Execution.Parameters.ReductionFactor.IsNullOrEmpty())
                    {
                        uint reductionFactor;
                        if (uint.TryParse(publishItem.Execution.Parameters.ReductionFactor, out reductionFactor))
                            item.ExecutionParameters.ReductionFactor = reductionFactor;
                    }

                    if (publishItem.Execution.Parameters.PrimaryElementRatioTransformerSpecified)
                        item.ExecutionParameters.PrimaryElementRatioTransformer = publishItem.Execution.Parameters.PrimaryElementRatioTransformer;

                    if (publishItem.Execution.Parameters.SecondaryElementRatioTransformerSpecified)
                        item.ExecutionParameters.SecondaryElementRatioTransformer = publishItem.Execution.Parameters.SecondaryElementRatioTransformer;
                }

                if (publishItem.Execution.WorkForceInfo != null)
                {
                    var wfmi = publishItem.Execution.WorkForceInfo;

                    item.Note = wfmi.OperatorExecutionNotes;
                    item.ExecutionInfo = new WorkForceExecutionInfoV1()
                    {
                        AppointmentDate = wfmi.AppointmentDateSpecified ? wfmi.AppointmentDate : null,
                        CustomerAttending = wfmi.CustomerAttendingSpecified ? wfmi.CustomerAttending : null,
                        OperationalUnitExternalId = wfmi.OperationalUnitId,
                        OperatorExternalId = wfmi.OperatorId,
                        OperatorNotes = wfmi.OperatorExecutionNotes,
                    };
                }

                if (publishItem.Execution.Attachments != null)
                {
                    item.Attachments = new List<WorkForceAttachmentInfoV1>();

                    foreach (var attachment in publishItem.Execution.Attachments)
                    {
                        item.Attachments.Add(new WorkForceAttachmentInfoV1()
                        {
                            Id = attachment.Id,
                            FileName = attachment.FileName,
                            Folder = attachment.Folder,
                            Category = MapAttachmentCategory(attachment.Type),
                        });
                    }
                }
            }

            return item;
        }

        private static MdmFileCategory MapAttachmentCategory(AttachmentType type)
        {
            switch (type)
            {
                case AttachmentType.Audio: return MdmFileCategory.Audio;
                case AttachmentType.Video: return MdmFileCategory.Video;
                case AttachmentType.Image: return MdmFileCategory.Image;
                default: return MdmFileCategory.Undefined;
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(OutcomeType outcome)
        {
            switch (outcome)
            {
                case OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }

        public static InternalCommandV1 MapCustomerManagementOrderResponse(CustomerManagementOrderResponse responseItem)
        {
            if (responseItem == null)
                return null;

            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(responseItem.RequestId, out tempHesTkt))
                responseTicket = tempHesTkt;

            var item = new InternalCommandV1()
            {
                HesTicket = responseTicket,
                Status = MapMdmCommandStatus(responseItem.Outcome),
                ExecutionDate = responseItem.MessageTimestamp,
                RequestAnswerDate = responseItem.MessageTimestamp,
                RequestAnswerContent = new CommandAnswerContentV1()
                {
                    Source = MdmCommandAnswerSource.StandardXmlHesIntegrationCustomerManagementOrderResponse,
                    Raw = responseItem.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (responseItem.Outcome == OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(responseItem.ErrorCode, responseItem.ErrorMessage)
                };
            }

            return item;
        }

        public static List<InternalReadingRawDataV1> ParseCustomerManagementOrderPublishDataForReadings(CustomerManagementOrderPublish publishItem)
        {
            var readings = new List<InternalReadingRawDataV1>();

            if (publishItem.Execution?.Measures?.Readings != null)
            {
                foreach (CustomerManagementOrderPublishExecutionMeasuresReading reading in publishItem.Execution.Measures.Readings.ToList())
                {
                    InternalReadingRawDataV1 internalReading = MapCustomerManagementOrderPublishDataForReadings(publishItem.Execution.MeterSerialNumber, publishItem.WorkOrderInfo.WorkOrderCode, reading);

                    readings.Add(internalReading);
                }
            }

            return readings;
        }

        public static InternalReadingRawDataV1 MapCustomerManagementOrderPublishDataForReadings(string meterSerialNumber, WorkOrderCode workOrderCode, CustomerManagementOrderPublishExecutionMeasuresReading reading)
        {
            var item = new InternalReadingRawDataV1()
            {
                DeviceSerialNumber = reading.MeterSerialNumber,
                Timestamp = reading.Timestamp,
                Source = MdmExternalDataSource.Hes,
                RemoteReadingId = MdmConstants.DefaultRemoteReadingId,
            };

            item.ReadingType = MapMdmReadingType(reading.Type);
            item.Origin = MapMdmReadingOriginForCustomerManagementOrder(meterSerialNumber, reading.MeterSerialNumber, workOrderCode);
            item.PhysicalQuantity = MapMdmReadingMeasureType(reading.PhysicalQuantity);
            item.ValidationStatus = MapMdmReadingValidity(reading.Validity);

            FillValues(item, reading.Values);

            return item;
        }

        public static List<InternalQuarterHourLoadProfileRawDataV1> ParseCustomerManagementOrderPublishDataForLoadProfiles(CustomerManagementOrderPublish publishItem)
        {
            var loadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();

            if (publishItem.Execution?.Measures?.LoadProfiles != null)
            {
                var publishLoadProfiles = publishItem.Execution.Measures.LoadProfiles.ToList();
                foreach (CustomerManagementOrderPublishExecutionMeasuresLoadProfile loadProfile in publishLoadProfiles)
                {
                    var timeZone = TrnTimeZone.WestEuropeStandardTime;
                    
                    var internalLoadProfile = MapPublishCustomerManagementOrderLoadProfile(publishItem.WorkOrderInfo?.ExternalId, loadProfile, timeZone);

                    loadProfiles.Add(internalLoadProfile);
                }
            }

            return loadProfiles;
        }

        private static MdmReadingValidity MapMdmReadingValidity(ValidityType validity)
        {
            switch (validity)
            {
                case ValidityType.Valid:
                    return MdmReadingValidity.Ok;
                case ValidityType.Partial:
                case ValidityType.Invalid:
                    return MdmReadingValidity.Invalid;
                default:
                    throw new TrnNotSupportedException($"ValidityType \"{validity}\" not supported");
            }
        }

        private static MdmReadingType MapMdmReadingType(ReadingType readingType)
        {
            switch (readingType)
            {
                case ReadingType.Daily:
                    return MdmReadingType.Daily;
                case ReadingType.Instantaneous:
                    return MdmReadingType.Instantaneous;
                case ReadingType.BillingPeriod:
                    return MdmReadingType.BillingPeriod;
                default:
                    throw new TrnNotSupportedException($"ReadingType \"{readingType}\" not supported");
            }
        }

        private static MdmReadingOrigin? MapMdmReadingOriginForCustomerManagementOrder(string meterSerialNumberFromPublish, string meterSerialNumberFromReading, WorkOrderCode workOrderCode)
        {
            switch (workOrderCode)
            {
                case WorkOrderCode.SupplyActivation:
                    return MdmReadingOrigin.SupplyActivation;
                case WorkOrderCode.SupplyActivationPostArrearage:
                    return MdmReadingOrigin.SupplyActivationPostArrearage;
                case WorkOrderCode.SupplyDisconnection:
                case WorkOrderCode.SupplyDisconnectionForArrearage:
                    return MdmReadingOrigin.SupplyDisconnection;
                case WorkOrderCode.SupplyReductionForArrearage:
                    return MdmReadingOrigin.SupplyReduction;
                case WorkOrderCode.Installation:
                    return MdmReadingOrigin.Installation;
                case WorkOrderCode.Removal:
                    return MdmReadingOrigin.Removal;
                case WorkOrderCode.DeviceReprogramming:
                case WorkOrderCode.DeviceDisplayReprogramming:
                case WorkOrderCode.TariffReprogramming:
                case WorkOrderCode.DiagnosticsReset:
                    return MdmReadingOrigin.DeviceReprogramming;
                case WorkOrderCode.AccountTransfer:
                    return MdmReadingOrigin.AccountTransfer;
                case WorkOrderCode.TotalizersReading:
                case WorkOrderCode.LoadProfilesReading:
                case WorkOrderCode.CompleteMeasuresReading:
                    return MdmReadingOrigin.DataReading;
                case WorkOrderCode.ContractDataVariations:
                    return MdmReadingOrigin.ContractDataVariations;
                case WorkOrderCode.Substitution:
                case WorkOrderCode.Substitution1G2G:
                    {
                        if (meterSerialNumberFromPublish != meterSerialNumberFromReading)
                            return MdmReadingOrigin.Removal;
                        else
                            return MdmReadingOrigin.Installation;
                    }

                default:
                    return null;

            }
        }

        private static MdmReadingMeasureType MapMdmReadingMeasureType(PhysicalQuantityType physicalQuantity)
        {
            switch (physicalQuantity)
            {
                case PhysicalQuantityType.ImportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Wit;
                case PhysicalQuantityType.ExportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Exc;
                case PhysicalQuantityType.ImportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Wit;
                case PhysicalQuantityType.ExportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Exc;
                case PhysicalQuantityType.ImportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Wit;
                case PhysicalQuantityType.ExportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Exc;
                case PhysicalQuantityType.ImportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Wit;
                case PhysicalQuantityType.ExportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Exc;
                case PhysicalQuantityType.ImportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Wit;
                case PhysicalQuantityType.ExportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Exc;
                case PhysicalQuantityType.ImportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Wit;
                case PhysicalQuantityType.ExportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Exc;
                case PhysicalQuantityType.ImportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Wit;
                case PhysicalQuantityType.ExportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Exc;
                default:
                    throw new TrnNotSupportedException($"PhysicalQuantityType \"{physicalQuantity}\" not supported for reading measures");
            }
        }

        private static MdmQuarterHourLoadProfileMeasureType MapMdmLoadProfileMeasureType(PhysicalQuantityType physicalQuantity)
        {
            switch (physicalQuantity)
            {
                case PhysicalQuantityType.ImportedActiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;
                case PhysicalQuantityType.ExportedActiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;
                case PhysicalQuantityType.ImportedReactiveInductiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import;
                case PhysicalQuantityType.ExportedReactiveInductiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export;
                case PhysicalQuantityType.ImportedReactiveCapacitiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import;
                case PhysicalQuantityType.ExportedReactiveCapacitiveEnergy:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export;
                default:
                    throw new TrnNotSupportedException($"PhysicalQuantityType \"{physicalQuantity}\" not supported for load profiles");
            }
        }

        private static ExecutionModeType MapExecutionModeForCmoRequest(MdmWorkOrderExecutionMode? executionMode, MdmWorkOrderExecutionModeStrategy? executionModeStrategy)
        {
            if (!executionMode.HasValue)
                return ExecutionModeType.Remote;

            switch (executionMode.Value)
            {
                case MdmWorkOrderExecutionMode.Remote:
                    if (executionModeStrategy.HasValue && executionModeStrategy.Value == MdmWorkOrderExecutionModeStrategy.SwitchToWorkForceIfRemoteExecutionFailed)
                        return ExecutionModeType.Auto;
                    else
                        return ExecutionModeType.Remote;
                case MdmWorkOrderExecutionMode.WorkForce:
                    return ExecutionModeType.WorkForce;
                default:
                    throw new TrnNotSupportedException($"MdmWorkOrderExecutionMode \"{executionMode}\" not supported");
            }
        }

        private static ExecutionModeType1_1 MapExecutionModeForCmoRequest1_1(MdmWorkOrderExecutionMode? executionMode, MdmWorkOrderExecutionModeStrategy? executionModeStrategy)
        {
            if (!executionMode.HasValue)
                return ExecutionModeType1_1.Remote;

            switch (executionMode.Value)
            {
                case MdmWorkOrderExecutionMode.Remote:
                    if (executionModeStrategy.HasValue && executionModeStrategy.Value == MdmWorkOrderExecutionModeStrategy.SwitchToWorkForceIfRemoteExecutionFailed)
                        return ExecutionModeType1_1.Auto;
                    else
                        return ExecutionModeType1_1.Remote;
                case MdmWorkOrderExecutionMode.WorkForce:
                    return ExecutionModeType1_1.WorkForce;
                default:
                    throw new TrnNotSupportedException($"MdmWorkOrderExecutionMode \"{executionMode}\" not supported (version 1.1)");
            }
        }

        private static MeterType MapExpectedMeterType(string expectedMeterCode)
        {
            switch (expectedMeterCode)
            {
                case MdmElectricMeterCode.GISS:
                    return MeterType.GISS;
                case MdmElectricMeterCode.GISM:
                    return MeterType.GISM;
                case MdmElectricMeterCode.GIST:
                    return MeterType.GIST;
                case MdmElectricMeterCode.GESIS:
                    return MeterType.GESIS;
                case MdmElectricMeterCode.GEMIS:
                    return MeterType.GEMIS;
                case MdmElectricMeterCode.GETIS:
                    return MeterType.GETIS;
                default:
                    throw new TrnNotSupportedException($"expectedMeterCode \"{expectedMeterCode}\" not supported");
            }
        }

        private static MeterType1_1 MapExpectedMeterType1_1(string expectedMeterCode)
        {
            switch (expectedMeterCode)
            {
                case MdmElectricMeterCode.GISS:
                    return MeterType1_1.GISS;
                case MdmElectricMeterCode.GISM:
                    return MeterType1_1.GISM;
                case MdmElectricMeterCode.GIST:
                    return MeterType1_1.GIST;
                case MdmElectricMeterCode.GESIS:
                    return MeterType1_1.GESIS;
                case MdmElectricMeterCode.GEMIS:
                    return MeterType1_1.GEMIS;
                case MdmElectricMeterCode.GETIS:
                    return MeterType1_1.GETIS;
                default:
                    throw new TrnNotSupportedException($"expectedMeterCode \"{expectedMeterCode}\" not supported (version 1.1)");
            }
        }

        private static MdmDeviceStatusKind MapMeterInventoryStatus(MeterInventoryStatusType status)
        {
            switch (status)
            {
                case MeterInventoryStatusType.Available:
                    return MdmDeviceStatusKind.Available;
                case MeterInventoryStatusType.Dismissed:
                    return MdmDeviceStatusKind.Removed;
                case MeterInventoryStatusType.Verification:
                    return MdmDeviceStatusKind.Verify;
                case MeterInventoryStatusType.Installed:
                    return MdmDeviceStatusKind.Installed;
                default:
                    throw new TrnNotSupportedException($"MeterInventoryStatusType {status} not supported");
            }
        }

        private static WorkOrderCode? MapToWorkOrderCode(MdmInternalWorkOrderCode workOrderCode, string commandCode)
        {
            switch (workOrderCode)
            {
                case MdmInternalWorkOrderCode.SupplyActivation:
                    return WorkOrderCode.SupplyActivation;

                case MdmInternalWorkOrderCode.SupplyDisconnection:
                    return WorkOrderCode.SupplyDisconnection;

                case MdmInternalWorkOrderCode.ContractDataVariations:
                    return WorkOrderCode.ContractDataVariations;

                case MdmInternalWorkOrderCode.AccountTransfer:
                    return WorkOrderCode.AccountTransfer;

                case MdmInternalWorkOrderCode.DeviceReprogramming:
                    return WorkOrderCode.DeviceReprogramming;

                case MdmInternalWorkOrderCode.DataReading:
                case MdmInternalWorkOrderCode.DeviceDataReading:
                    {
                        switch (commandCode)
                        {
                            case MdmCommandCode.CompleteMeasuresReading:
                                return WorkOrderCode.CompleteMeasuresReading;

                            case MdmCommandCode.LoadProfilesReading:
                                return WorkOrderCode.LoadProfilesReading;

                            case MdmCommandCode.TotalizersReading:
                            default:
                                return WorkOrderCode.TotalizersReading;
                        }
                    };

                case MdmInternalWorkOrderCode.SupplyReductionForArrearage:
                    return WorkOrderCode.SupplyReductionForArrearage;

                case MdmInternalWorkOrderCode.SupplyDisconnectionForArrearage:
                    return WorkOrderCode.SupplyDisconnectionForArrearage;

                case MdmInternalWorkOrderCode.SupplyActivationPostArrearage:
                    return WorkOrderCode.SupplyActivationPostArrearage;

                case MdmInternalWorkOrderCode.Installation:
                case MdmInternalWorkOrderCode.EmergencyInstallation:
                    return WorkOrderCode.Installation;

                case MdmInternalWorkOrderCode.Removal:
                case MdmInternalWorkOrderCode.EmergencyRemoval:
                    return WorkOrderCode.Removal;

                case MdmInternalWorkOrderCode.Substitution:
                case MdmInternalWorkOrderCode.EmergencySubstitution:
                case MdmInternalWorkOrderCode.UnplannedSubstitution:
                case MdmInternalWorkOrderCode.SubstitutionWithoutReprogramming:
                    return WorkOrderCode.Substitution;

                default:
                    return null;
            }
        }

        private static WorkOrderCode1_1? MapToWorkOrderCode1_1(MdmInternalWorkOrderCode workOrderCode, string commandCode)
        {
            switch (workOrderCode)
            {
                case MdmInternalWorkOrderCode.SupplyActivation:
                    return WorkOrderCode1_1.SupplyActivation;

                case MdmInternalWorkOrderCode.SupplyDisconnection:
                    return WorkOrderCode1_1.SupplyDisconnection;

                case MdmInternalWorkOrderCode.ContractDataVariations:
                    return WorkOrderCode1_1.ContractDataVariations;

                case MdmInternalWorkOrderCode.AccountTransfer:
                    return WorkOrderCode1_1.AccountTransfer;

                case MdmInternalWorkOrderCode.DeviceReprogramming:
                    return WorkOrderCode1_1.DeviceReprogramming;

                case MdmInternalWorkOrderCode.DataReading:
                case MdmInternalWorkOrderCode.DeviceDataReading:
                    {
                        switch (commandCode)
                        {
                            case MdmCommandCode.CompleteMeasuresReading:
                                return WorkOrderCode1_1.CompleteMeasuresReading;

                            case MdmCommandCode.LoadProfilesReading:
                                return WorkOrderCode1_1.LoadProfilesReading;

                            case MdmCommandCode.TotalizersReading:
                            default:
                                return WorkOrderCode1_1.TotalizersReading;
                        }
                    }
                    ;

                case MdmInternalWorkOrderCode.SupplyReductionForArrearage:
                    return WorkOrderCode1_1.SupplyReductionForArrearage;

                case MdmInternalWorkOrderCode.SupplyDisconnectionForArrearage:
                    return WorkOrderCode1_1.SupplyDisconnectionForArrearage;

                case MdmInternalWorkOrderCode.SupplyActivationPostArrearage:
                    return WorkOrderCode1_1.SupplyActivationPostArrearage;

                case MdmInternalWorkOrderCode.Installation:
                case MdmInternalWorkOrderCode.EmergencyInstallation:
                    return WorkOrderCode1_1.Installation;

                case MdmInternalWorkOrderCode.Removal:
                case MdmInternalWorkOrderCode.EmergencyRemoval:
                    return WorkOrderCode1_1.Removal;

                case MdmInternalWorkOrderCode.Substitution:
                case MdmInternalWorkOrderCode.EmergencySubstitution:
                case MdmInternalWorkOrderCode.UnplannedSubstitution:
                case MdmInternalWorkOrderCode.SubstitutionWithoutReprogramming:
                    return WorkOrderCode1_1.Substitution;

                default:
                    return null;
            }
        }
    }
}
