using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyActivationElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyActivationPostArrearageElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(MdmWorkOrderExecutionMode executionMode, ISupplyActivationElectricCommandContentV1 workOrderContent, bool? isSemidirectDevice)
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


            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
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

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyDisconnectionElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyDisconnectionForArrearageElectricContentV1 workOrderContent, bool? isSemidirectDevice)
        {
            ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(executionMode, workOrderContent, isSemidirectDevice);
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(MdmWorkOrderExecutionMode executionMode, ISupplyDisconnectionElectricCommandContentV1 workOrderContent, bool? isSemidirectDevice)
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

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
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

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderContractDataVariationsElectricContentV1 workOrderContent, bool? isSemidirectDevice)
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

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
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

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, DeviceReprogrammingElectricCommandContentV1 commandContent, bool? isSemidirectDevice)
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

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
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

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyReductionForArrearageElectricContentV1 workOrderContent, bool? isSemidirectDevice)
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

            if (executionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (!workOrderContent.BidirectionalSupply.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BidirectionalSupply);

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

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderInstallationElectricContentV1 workOrderContent)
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

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderAccountTransferElectricContentV1 workOrderContent, bool? isSemidirectDevice)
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

                if (isSemidirectDevice.HasValue && isSemidirectDevice.Value)
                {
                    if (!workOrderContent.PrimaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryElementRatioTransformer);

                    if (!workOrderContent.SecondaryElementRatioTransformer.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryElementRatioTransformer);
                }

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderShiftingElectricContentV1 workOrderContent)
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

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(MdmWorkOrderExecutionMode executionMode, IWorkOrderSubstitutionElectricContentV1 workOrderContent)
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

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, DeviceDisplayLanguageReprogrammingElectricCommandContentV1 commandContent, bool? isSemidirectDevice)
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

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, DeviceDisplayReprogrammingElectricCommandContentV1 commandContent, bool? isSemidirectDevice)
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

        private void ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderEmergencyInstallationElectricContentV1 workOrderContent)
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

                ValidateWeekTariffConfigurationCore(workOrderContent);
            }
        }
    }
}
