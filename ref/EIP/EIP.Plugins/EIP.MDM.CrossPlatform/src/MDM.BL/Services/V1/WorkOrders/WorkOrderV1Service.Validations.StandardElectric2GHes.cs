using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyActivationElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyActivationPostArrearageElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(MdmWorkOrderExecutionMode executionMode, ISupplyActivationElectricCommandContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            if (!workOrderContent.EngagedPowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

            if (!workOrderContent.EngagedPowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

            if (!workOrderContent.EngagedPowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

            if (!workOrderContent.EngagedPowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

            if (!workOrderContent.EngagedPowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

            if (!workOrderContent.EngagedPowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

            if (!workOrderContent.AvailablePowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

            if (!workOrderContent.AvailablePowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

            if (!workOrderContent.AvailablePowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

            if (!workOrderContent.AvailablePowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

            if (!workOrderContent.AvailablePowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

            if (!workOrderContent.AvailablePowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

            if (!workOrderContent.DisconnectableSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

            if (!workOrderContent.BidirectionalSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

            if (!workOrderContent.BillingStartDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

            if (!workOrderContent.BillingPeriodicity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

            if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

            if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!workOrderContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!workOrderContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!workOrderContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!workOrderContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }
            }

            ValidateWeekTariffConfigurationCore(workOrderContent);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyDisconnectionElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyDisconnectionForArrearageElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(MdmWorkOrderExecutionMode executionMode, ISupplyDisconnectionElectricCommandContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            if (!workOrderContent.EngagedPowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

            if (!workOrderContent.EngagedPowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

            if (!workOrderContent.EngagedPowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

            if (!workOrderContent.EngagedPowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

            if (!workOrderContent.EngagedPowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

            if (!workOrderContent.EngagedPowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

            if (!workOrderContent.AvailablePowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

            if (!workOrderContent.AvailablePowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

            if (!workOrderContent.AvailablePowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

            if (!workOrderContent.AvailablePowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

            if (!workOrderContent.AvailablePowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

            if (!workOrderContent.AvailablePowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

            if (!workOrderContent.DisconnectableSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

            if (!workOrderContent.BidirectionalSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

            if (!workOrderContent.BillingStartDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

            if (!workOrderContent.BillingPeriodicity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

            if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

            if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!workOrderContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!workOrderContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!workOrderContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!workOrderContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }
            }

            ValidateWeekTariffConfigurationCore(workOrderContent);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderContractDataVariationsElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            if (!workOrderContent.EngagedPowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

            if (!workOrderContent.EngagedPowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

            if (!workOrderContent.EngagedPowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

            if (!workOrderContent.EngagedPowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

            if (!workOrderContent.EngagedPowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

            if (!workOrderContent.EngagedPowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

            if (!workOrderContent.AvailablePowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

            if (!workOrderContent.AvailablePowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

            if (!workOrderContent.AvailablePowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

            if (!workOrderContent.AvailablePowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

            if (!workOrderContent.AvailablePowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

            if (!workOrderContent.AvailablePowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

            if (!workOrderContent.DisconnectableSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

            if (!workOrderContent.BidirectionalSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

            if (!workOrderContent.BillingStartDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

            if (!workOrderContent.BillingPeriodicity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

            if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

            if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!workOrderContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!workOrderContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!workOrderContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!workOrderContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }
            }

            ValidateWeekTariffConfigurationCore(workOrderContent);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderAccountTransferElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!workOrderContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!workOrderContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!workOrderContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!workOrderContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!workOrderContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!workOrderContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!workOrderContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!workOrderContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!workOrderContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!workOrderContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!workOrderContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!workOrderContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!workOrderContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!workOrderContent.BidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

                if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

                if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!workOrderContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!workOrderContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }

                if (!workOrderContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!workOrderContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!workOrderContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (!workOrderContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!workOrderContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, DeviceReprogrammingElectricCommandContentV1 commandContent, bool? isSemidirectDevice)
        {
            if (!commandContent.EngagedPowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

            if (!commandContent.EngagedPowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

            if (!commandContent.EngagedPowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

            if (!commandContent.EngagedPowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

            if (!commandContent.EngagedPowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

            if (!commandContent.EngagedPowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

            if (!commandContent.AvailablePowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

            if (!commandContent.AvailablePowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

            if (!commandContent.AvailablePowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

            if (!commandContent.AvailablePowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

            if (!commandContent.AvailablePowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

            if (!commandContent.AvailablePowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

            if (!commandContent.DisconnectableSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

            if (!commandContent.BidirectionalSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

            if (!commandContent.ReductionFactor.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

            if (!commandContent.BillingStartDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

            if (!commandContent.BillingPeriodicity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

            if (commandContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

            if (commandContent.BidirectionalSupply.HasValue && commandContent.BidirectionalSupply.Value && !commandContent.MaximumProducedPower.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!commandContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!commandContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!commandContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!commandContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }
            }

            ValidateWeekTariffConfigurationCore(commandContent);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyReductionForArrearageElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            if (!workOrderContent.EngagedPowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

            if (!workOrderContent.EngagedPowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

            if (!workOrderContent.EngagedPowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

            if (!workOrderContent.EngagedPowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

            if (!workOrderContent.EngagedPowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

            if (!workOrderContent.EngagedPowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

            if (!workOrderContent.AvailablePowerT1.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

            if (!workOrderContent.AvailablePowerT2.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

            if (!workOrderContent.AvailablePowerT3.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

            if (!workOrderContent.AvailablePowerT4.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

            if (!workOrderContent.AvailablePowerT5.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

            if (!workOrderContent.AvailablePowerT6.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

            if (!workOrderContent.DisconnectableSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

            if (!workOrderContent.BidirectionalSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

            if (!workOrderContent.BillingStartDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

            if (!workOrderContent.BillingPeriodicity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

            if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

            if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!workOrderContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!workOrderContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!workOrderContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!workOrderContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }
            }

            ValidateWeekTariffConfigurationCore(workOrderContent);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderInstallationElectricContentV1 workOrderContent)
        {
            if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                if (!workOrderContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!workOrderContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!workOrderContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!workOrderContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!workOrderContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!workOrderContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!workOrderContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!workOrderContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!workOrderContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!workOrderContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!workOrderContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!workOrderContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!workOrderContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!workOrderContent.BidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

                if (!workOrderContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!workOrderContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!workOrderContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

                if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderShiftingElectricContentV1 workOrderContent)
        {
            if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                if (!workOrderContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!workOrderContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!workOrderContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!workOrderContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!workOrderContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!workOrderContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!workOrderContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!workOrderContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!workOrderContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!workOrderContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!workOrderContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!workOrderContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!workOrderContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!workOrderContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!workOrderContent.BidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

                if (!workOrderContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!workOrderContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

                if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(MdmWorkOrderExecutionMode executionMode, IWorkOrderSubstitutionElectricContentV1 workOrderContent)
        {
            if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                if (!workOrderContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!workOrderContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!workOrderContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!workOrderContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!workOrderContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!workOrderContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!workOrderContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!workOrderContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!workOrderContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!workOrderContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!workOrderContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!workOrderContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!workOrderContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!workOrderContent.BidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

                if (!workOrderContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!workOrderContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!workOrderContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

                if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, DeviceDisplayLanguageReprogrammingElectricCommandContentV1 commandContent, bool? isSemidirectDevice)
        {
            if (!commandContent.DeviceDisplayLanguage.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayLanguage);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!commandContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!commandContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!commandContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!commandContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!commandContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!commandContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!commandContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!commandContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!commandContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!commandContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!commandContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!commandContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!commandContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!commandContent.BidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

                if (!commandContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!commandContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!commandContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (commandContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

                if (commandContent.BidirectionalSupply.HasValue && commandContent.BidirectionalSupply.Value && !commandContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                if (!commandContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!commandContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!commandContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!commandContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }

                ValidateWeekTariffConfigurationCore(commandContent);
            }
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, DeviceDisplayReprogrammingElectricCommandContentV1 commandContent, bool? isSemidirectDevice)
        {
            if (!commandContent.BidirectionalSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

            if (commandContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!commandContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!commandContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!commandContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!commandContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!commandContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!commandContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!commandContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!commandContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!commandContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!commandContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!commandContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!commandContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!commandContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!commandContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!commandContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!commandContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (commandContent.BidirectionalSupply.HasValue && commandContent.BidirectionalSupply.Value && !commandContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                if (!commandContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!commandContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!commandContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!commandContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }
            }

            ValidateWeekTariffConfigurationCore(commandContent);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, TariffReprogrammingElectricCommandContentV1 commandContent, bool? isSemidirectDevice)
        {
            if (!commandContent.BidirectionalSupply.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!commandContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!commandContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!commandContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!commandContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!commandContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!commandContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!commandContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!commandContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!commandContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!commandContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!commandContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!commandContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!commandContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!commandContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!commandContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!commandContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (commandContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

                if (commandContent.BidirectionalSupply.HasValue && commandContent.BidirectionalSupply.Value && !commandContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                if (!commandContent.CurrentBidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentBidirectionalSupply);

                if (!commandContent.CurrentSupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentSupplyStatus);

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!commandContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!commandContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }
            }
            else
            {
                if (!commandContent.SupplyStatus.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyStatus);
            }

            ValidateWeekTariffConfigurationCore(commandContent);
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderEmergencyInstallationElectricContentV1 workOrderContent)
        {
            if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                if (!workOrderContent.EngagedPowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT1);

                if (!workOrderContent.EngagedPowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT2);

                if (!workOrderContent.EngagedPowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT3);

                if (!workOrderContent.EngagedPowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT4);

                if (!workOrderContent.EngagedPowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT5);

                if (!workOrderContent.EngagedPowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.EngagedPowerT6);

                if (!workOrderContent.AvailablePowerT1.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT1);

                if (!workOrderContent.AvailablePowerT2.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT2);

                if (!workOrderContent.AvailablePowerT3.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT3);

                if (!workOrderContent.AvailablePowerT4.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT4);

                if (!workOrderContent.AvailablePowerT5.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT5);

                if (!workOrderContent.AvailablePowerT6.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AvailablePowerT6);

                if (!workOrderContent.DisconnectableSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DisconnectableSupply);

                if (!workOrderContent.BidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

                if (!workOrderContent.ReductionFactor.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReductionFactor);

                if (!workOrderContent.BillingStartDate.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingStartDate);

                if (!workOrderContent.BillingPeriodicity.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriodicity);

                if (workOrderContent.DeviceDisplayCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceDisplayCode);

                if (workOrderContent.BidirectionalSupply.HasValue && workOrderContent.BidirectionalSupply.Value && !workOrderContent.MaximumProducedPower.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MaximumProducedPower);

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderDeviceDataReadingElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            if (workOrderContent.Code.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (workOrderContent.Code != MdmDataReadingCode.Totalizers)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(workOrderContent.Code));

            if (workOrderContent.Code == MdmDataReadingCode.Totalizers)
            {
                if (!workOrderContent.TotalizersKind.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TotalizersKind);

                if (!workOrderContent.TotalizersKind.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.TotalizersKind.ToKvp(workOrderContent.TotalizersKind));

                if (!workOrderContent.TotalizerPhysicalQuantities.IsNullOrEmpty() && workOrderContent.TotalizerPhysicalQuantities.Any(x => !x.HasDefinedValue()))
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.TotalizerPhysicalQuantities.ToKvp(workOrderContent.TotalizerPhysicalQuantities));
            }
        }

        private void ValidateWeekTariffConfigurationCore(IWeekTariffConfigurationV1 weekTariffConfiguration)
        {
            if (weekTariffConfiguration != null)
            {
                if (weekTariffConfiguration.HasCustomConfiguration() && !weekTariffConfiguration.HasApplicableCustomConfiguration())
                {
                    string message = "Invalid custom tariff configuration";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.TariffConfigurations.ToKvp(weekTariffConfiguration.TrySerializeAsJson(UnitOfWork.Context)));
                }
            }
        }
    }
}
