using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public static class CommandContentV1Helper
    {

        private static ICommandContent DeserializeElectricCommandContent(MdmServiceKind service, string code, StandAloneCommandContentV1 content, ITrnContext context)
        {
            switch (code)
            {
                case MdmCommandCode.AddSubstationToHes:
                    return content?.Raw?.DeserializeJson<AddSubstationToHesElectricCommandContentExtendedV1>(context) ?? new AddSubstationToHesElectricCommandContentExtendedV1();

                case MdmCommandCode.UpdateSubstationToHes:
                    return content?.Raw?.DeserializeJson<UpdateSubstationToHesElectricCommandContentExtendedV1>(context) ?? new UpdateSubstationToHesElectricCommandContentExtendedV1();

                case MdmCommandCode.RemoveSubstationFromHes:
                    return content?.Raw?.DeserializeJson<RemoveSubstationFromHesElectricCommandContentExtendedV1>(context) ?? new RemoveSubstationFromHesElectricCommandContentExtendedV1();

                case MdmCommandCode.AddTransformerToHes:
                    return content?.Raw?.DeserializeJson<AddTransformerToHesElectricCommandContentExtendedV1>(context) ?? new AddTransformerToHesElectricCommandContentExtendedV1();

                case MdmCommandCode.RemoveTransformerFromHes:
                    return content?.Raw?.DeserializeJson<RemoveTransformerFromHesElectricCommandContentExtendedV1>(context) ?? new RemoveTransformerFromHesElectricCommandContentExtendedV1();

                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                    return content?.Raw?.DeserializeJson<AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1>(context) ?? new AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1();

                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                    return content?.Raw?.DeserializeJson<RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1>(context) ?? new RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1();

                case MdmCommandCode.InterruptionsReading:
                    return content?.Raw?.DeserializeJson<InterruptionsReadingElectricCommandContentExtendedV1>(context) ?? new InterruptionsReadingElectricCommandContentExtendedV1();

                case MdmCommandCode.VoltageVariationsReading:
                    return content?.Raw?.DeserializeJson<VoltageVariationsReadingElectricCommandContentExtendedV1>(context) ?? new VoltageVariationsReadingElectricCommandContentExtendedV1();

                case MdmCommandCode.OutboundCallingSlotsConfiguration:
                    return content?.Raw?.DeserializeJson<OutboundCallingSlotsConfigurationElectricCommandContentExtendedV1>(context) ?? new OutboundCallingSlotsConfigurationElectricCommandContentExtendedV1();

                case MdmCommandCode.ClockSynchronization:
                    return content?.Raw?.DeserializeJson<ClockSynchronizationElectricCommandContentExtendedV1>(context) ?? new ClockSynchronizationElectricCommandContentExtendedV1();

                case MdmCommandCode.OutboundCall:
                    return content?.Raw?.DeserializeJson<OutboundCallElectricCommandContentExtendedV1>(context) ?? new OutboundCallElectricCommandContentExtendedV1();

                case MdmCommandCode.PartialLoadProfileRecovery:
                    return content?.Raw?.DeserializeJson<PartialLoadProfileRecoveryElectricCommandContentExtendedV1>(context) ?? new PartialLoadProfileRecoveryElectricCommandContentExtendedV1();

                case MdmCommandCode.AddLineToTransformerLinkToHes:
                    return content?.Raw?.DeserializeJson<AddLineToTransformerLinkToHesElectricCommandContentExtendedV1>(context) ?? new AddLineToTransformerLinkToHesElectricCommandContentExtendedV1();

                case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                    return content?.Raw?.DeserializeJson<RemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1>(context) ?? new RemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1();

                default:
                    return null;
            }
        }

        private static ICommandContent DeserializeGasCommandContent(MdmServiceKind service, string code, StandAloneCommandContentV1 content, ITrnContext context)
        {
            switch (code)
            {
                default:
                    return null;
            }
        }

        private static ICommandContent DeserializeMultiServiceCommandContent(MdmServiceKind service, string code, StandAloneCommandContentV1 content, ITrnContext context)
        {
            switch (code)
            {
                case MdmCommandCode.AddDeviceToHes:
                    return content?.Raw?.DeserializeJson<AddDeviceToHesCommandContentExtendedV1>(context) ?? new AddDeviceToHesCommandContentExtendedV1();

                case MdmCommandCode.UpdateDeviceToHes:
                    return content?.Raw?.DeserializeJson<UpdateDeviceToHesCommandContentExtendedV1>(context) ?? new UpdateDeviceToHesCommandContentExtendedV1();

                case MdmCommandCode.RemoveDeviceFromHes:
                    return content?.Raw?.DeserializeJson<RemoveDeviceFromHesCommandContentExtendedV1>(context) ?? new RemoveDeviceFromHesCommandContentExtendedV1();

                case MdmCommandCode.AddSupplyPointToHes:
                    return content?.Raw?.DeserializeJson<AddSupplyPointToHesCommandContentExtendedV1>(context) ?? new AddSupplyPointToHesCommandContentExtendedV1();

                case MdmCommandCode.UpdateSupplyPointToHes:
                    return content?.Raw?.DeserializeJson<UpdateSupplyPointToHesCommandContentExtendedV1>(context) ?? new UpdateSupplyPointToHesCommandContentExtendedV1();

                case MdmCommandCode.RemoveSupplyPointFromHes:
                    return content?.Raw?.DeserializeJson<RemoveSupplyPointFromHesCommandContentExtendedV1>(context) ?? new RemoveSupplyPointFromHesCommandContentExtendedV1();

                case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                    return content?.Raw?.DeserializeJson<AddDeviceToSupplyPointLinkToHesCommandContentExtendedV1>(context) ?? new AddDeviceToSupplyPointLinkToHesCommandContentExtendedV1();

                case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                    return content?.Raw?.DeserializeJson<UpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1>(context) ?? new UpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1();

                case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                    return content?.Raw?.DeserializeJson<RemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1>(context) ?? new RemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1();

                case MdmCommandCode.AddWorkForceOperatorToHes:
                    return content?.Raw?.DeserializeJson<AddWorkForceOperatorToHesCommandContentExtendedV1>(context) ?? new AddWorkForceOperatorToHesCommandContentExtendedV1();

                case MdmCommandCode.UpdateWorkForceOperatorToHes:
                    return content?.Raw?.DeserializeJson<UpdateWorkForceOperatorToHesCommandContentExtendedV1>(context) ?? new UpdateWorkForceOperatorToHesCommandContentExtendedV1();

                case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                    return content?.Raw?.DeserializeJson<RemoveWorkForceOperatorFromHesCommandContentExtendedV1>(context) ?? new RemoveWorkForceOperatorFromHesCommandContentExtendedV1();

                case MdmCommandCode.AddOperationalUnitToHes:
                    return content?.Raw?.DeserializeJson<AddOperationalUnitToHesCommandContentExtendedV1>(context) ?? new AddOperationalUnitToHesCommandContentExtendedV1();

                case MdmCommandCode.UpdateOperationalUnitToHes:
                    return content?.Raw?.DeserializeJson<UpdateOperationalUnitToHesCommandContentExtendedV1>(context) ?? new UpdateOperationalUnitToHesCommandContentExtendedV1();

                case MdmCommandCode.RemoveOperationalUnitFromHes:
                    return content?.Raw?.DeserializeJson<RemoveOperationalUnitFromHesCommandContentExtendedV1>(context) ?? new RemoveOperationalUnitFromHesCommandContentExtendedV1();

                default:
                    return null;
            }
        }

        public static ICommandContent DeserializeCommandContent(MdmServiceKind service, string code, StandAloneCommandContentV1 content, ITrnContext context)
        {
            Func<string, MdmServiceKind, string> getErrorMessage = (cmdCode, cmdService) =>
            {
                return $"Command Code {cmdCode} for Service {cmdService} not supported";
            };

            ICommandContent deserializedContent = null;

            switch (service)
            {
                case MdmServiceKind.Electric:
                    {
                        deserializedContent = DeserializeElectricCommandContent(service, code, content, context);
                        if (deserializedContent == null)
                            deserializedContent = DeserializeMultiServiceCommandContent(service, code, content, context);
                    }
                    break;

                case MdmServiceKind.Gas:
                    {
                        deserializedContent = DeserializeGasCommandContent(service, code, content, context);
                        if (deserializedContent == null)
                            deserializedContent = DeserializeMultiServiceCommandContent(service, code, content, context);
                    }
                    break;

                case MdmServiceKind.All:
                    {
                        deserializedContent = DeserializeMultiServiceCommandContent(service, code, content, context);
                    }
                    break;

                default:
                    throw new TrnNotSupportedException(getErrorMessage(code, service));
            }

            return deserializedContent;
        }

        public static void ValidateContent(string commandCode, MdmServiceKind service, ICommandContent commandContent, MdmHesPluginKind? hes, ITrnContext context)
        {
            bool applyMultiServiceValidation = false;

            if (service == MdmServiceKind.Electric)
            {
                switch (commandCode)
                {
                    case MdmCommandCode.AddSubstationToHes:
                        {
                            ValidateSpecializedContent((IAddSubstationToHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.UpdateSubstationToHes:
                        {
                            ValidateSpecializedContent((IUpdateSubstationToHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.RemoveSubstationFromHes:
                        {
                            ValidateSpecializedContent((IRemoveSubstationFromHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.AddTransformerToHes:
                        {
                            ValidateSpecializedContent((IAddTransformerToHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.RemoveTransformerFromHes:
                        {
                            ValidateSpecializedContent((IRemoveTransformerFromHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                        {
                            ValidateSpecializedContent((IAddSupplyPointToTransformerLinkToHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                        {
                            ValidateSpecializedContent((IRemoveSupplyPointToTransformerLinkFromHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.AddLineToTransformerLinkToHes:
                        {
                            ValidateSpecializedContent((IAddLineToTransformerLinkToHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                        {
                            ValidateSpecializedContent((IRemoveLineToTransformerLinkFromHesElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.InterruptionsReading:
                        {
                            ValidateSpecializedContent((IInterruptionsReadingElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.VoltageVariationsReading:
                        {
                            ValidateSpecializedContent((IVoltageVariationsReadingElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.OutboundCallingSlotsConfiguration:
                        {
                            ValidateSpecializedContent((IOutboundCallingSlotsConfigurationElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.ClockSynchronization:
                        {
                            ValidateSpecializedContent((IClockSynchronizationElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.OutboundCall:
                        {
                            ValidateSpecializedContent((IOutboundCallElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.PartialLoadProfileRecovery:
                        {
                            ValidateSpecializedContent((IPartialLoadProfileRecoveryElectricCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    default:
                        {
                            applyMultiServiceValidation = true;
                        }
                        break;
                }
            }
            if (service == MdmServiceKind.All || applyMultiServiceValidation)
            {
                switch (commandCode)
                {
                    case MdmCommandCode.AddDeviceToHes:
                    case MdmCommandCode.UpdateDeviceToHes:
                        {
                            ValidateSpecializedContent((IDeviceInfoCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.RemoveDeviceFromHes:
                        {
                            ValidateSpecializedContent((IRemoveDeviceFromHesCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                    case MdmCommandCode.AddSupplyPointToHes:
                    case MdmCommandCode.UpdateSupplyPointToHes:
                        {
                            ValidateSpecializedContent((ISupplyPointInfoCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;

                    case MdmCommandCode.RemoveSupplyPointFromHes:
                        {
                            ValidateSpecializedContent((IRemoveSupplyPointFromHesCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                    case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                    case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                        {
                            ValidateSpecializedContent((IDeviceToSupplyPointLinkInfoCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                    case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                        {
                            ValidateSpecializedContent((IRemoveDeviceToSupplyPointLinkFromHesCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                    case MdmCommandCode.AddWorkForceOperatorToHes:
                    case MdmCommandCode.UpdateWorkForceOperatorToHes:
                        {
                            ValidateSpecializedContent((IWorkForceOperatorInfoCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                    case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                        {
                            ValidateSpecializedContent((IRemoveWorkForceOperatorFromHesCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                    case MdmCommandCode.AddOperationalUnitToHes:
                    case MdmCommandCode.UpdateOperationalUnitToHes:
                        {
                            ValidateSpecializedContent((IOperationalUnitInfoCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                    case MdmCommandCode.RemoveOperationalUnitFromHes:
                        {
                            ValidateSpecializedContent((IRemoveOperationalUnitFromHesCommandContentV1)commandContent, hes, context.Resources);
                        }
                        break;
                }
            }
        }

        private static void ValidateSpecializedContent(IRemoveOperationalUnitFromHesCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            // no validation yet
        }

        private static void ValidateSpecializedContent(IOperationalUnitInfoCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            if (commandContent.Description.IsNullOrEmpty())
                throw new TrnMissingParameterException(resources, MdmProperty.Description);
        }

        private static void ValidateSpecializedContent(IRemoveWorkForceOperatorFromHesCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            // no validation yet
        }

        private static void ValidateSpecializedContent(IWorkForceOperatorInfoCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            if (commandContent.Description.IsNullOrEmpty())
                throw new TrnMissingParameterException(resources, MdmProperty.Description);
        }

        private static void ValidateSpecializedContent(IRemoveDeviceToSupplyPointLinkFromHesCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            if (!commandContent.RemovalDate.HasValue)
                throw new TrnMissingParameterException(resources, MdmProperty.RemovalDate);
        }

        private static void ValidateSpecializedContent(IDeviceToSupplyPointLinkInfoCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            if (!commandContent.InstallationDate.HasValue)
                throw new TrnMissingParameterException(resources, MdmProperty.InstallationDate);
        }

        private static void ValidateSpecializedContent(IRemoveSupplyPointFromHesCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            // no validation yet
        }

        private static void ValidateSpecializedContent(ISupplyPointInfoCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            if (!commandContent.PhysicalDeliveryPointsCategory.HasValue)
                throw new TrnMissingParameterException(resources, MdmProperty.PhysicalDeliveryPointsCategory);

            if (!commandContent.PhysicalDeliveryPointsCategory.HasDefinedValue())
                throw new TrnWrongParameterException(resources, MdmProperty.PhysicalDeliveryPointsCategory.ToKvp(commandContent.PhysicalDeliveryPointsCategory));
        }

        private static void ValidateSpecializedContent(IRemoveDeviceFromHesCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            // no validation yet
        }

        private static void ValidateSpecializedContent(IDeviceInfoCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService resources)
        {
            if (!commandContent.DeviceStatusKind.HasValue)
                throw new TrnMissingParameterException(resources, MdmProperty.DeviceStatusKind);

            if (!commandContent.DeviceStatusKind.HasDefinedValue())
                throw new TrnWrongParameterException(resources, MdmProperty.DeviceStatusKind.ToKvp(commandContent.DeviceStatusKind));
        }

        private static void ValidateSpecializedContent(IAddSubstationToHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            if (commandContent.SubstationCode.IsNullOrEmpty())
                throw new TrnMissingParameterException(Resources, MdmProperty.SubstationCode);

            if (commandContent.SubstationDescription.IsNullOrEmpty())
                throw new TrnMissingParameterException(Resources, MdmProperty.SubstationDescription);

            if (commandContent.Location.IsNullOrEmpty())
                throw new TrnMissingParameterException(Resources, MdmProperty.Location);

            if (hes != null && hes.Value == MdmHesPluginKind.Atlantica)
            {
                if (commandContent.GeographicalAreaCode.IsNullOrEmpty())
                    throw new TrnMissingParameterException(Resources, MdmProperty.GeographicalAreaCode);
            }
        }

        private static void ValidateSpecializedContent(IUpdateSubstationToHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            if (hes != null && hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                if (commandContent.SubstationCode.IsNullOrEmpty())
                    throw new TrnMissingParameterException(Resources, MdmProperty.SubstationCode);
            }
        }

        private static void ValidateSpecializedContent(IRemoveSubstationFromHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }

        private static void ValidateSpecializedContent(IAddTransformerToHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            if (commandContent.TransformerCode.IsNullOrEmpty())
                throw new TrnMissingParameterException(Resources, MdmProperty.TransformerCode);

            if (commandContent.SubstationExternalId.IsNullOrEmpty())
                throw new TrnMissingParameterException(Resources, MdmProperty.SubstationExternalId);
        }

        private static void ValidateSpecializedContent(IRemoveTransformerFromHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }

        private static void ValidateSpecializedContent(IAddSupplyPointToTransformerLinkToHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }

        private static void ValidateSpecializedContent(IRemoveSupplyPointToTransformerLinkFromHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }

        private static void ValidateSpecializedContent(IAddLineToTransformerLinkToHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            if (commandContent.TransformerExternalId.IsNullOrEmpty())
                throw new TrnMissingParameterException(Resources, MdmProperty.TransformerExternalId);
        }

        private static void ValidateSpecializedContent(IRemoveLineToTransformerLinkFromHesElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }

        private static void ValidateSpecializedContent(IInterruptionsReadingElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            if (!commandContent.Period.HasValue)
                throw new TrnMissingParameterException(Resources, MdmProperty.Period);
        }

        private static void ValidateSpecializedContent(IVoltageVariationsReadingElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            if (!commandContent.Period.HasValue)
                throw new TrnMissingParameterException(Resources, MdmProperty.Period);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddSubstationToHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
            specializedContent.GeographicalAreaCode = specializedContent.GeographicalAreaCode.GetGeographicalAreaCodeOrDefault(defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IUpdateSubstationToHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveSubstationFromHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddTransformerToHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveTransformerFromHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddLineToTransformerLinkToHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IInterruptionsReadingElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IVoltageVariationsReadingElectricCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddDeviceToSupplyPointLinkToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IUpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddSupplyPointToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveSupplyPointFromHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IUpdateSupplyPointToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddDeviceToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveDeviceFromHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IUpdateDeviceToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddOperationalUnitToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveOperationalUnitFromHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IUpdateOperationalUnitToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IAddWorkForceOperatorToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IRemoveWorkForceOperatorFromHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IUpdateWorkForceOperatorToHesCommandContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(commandCode, defaultWoSettings);
        }

        public static string GetCompanyCodeOrDefault(this string requestedCompanyCode, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            var commandSettings = commandCode.GetCommandCodeSettings();
            bool useCompanyCode = true;

            if (defaultWoSettings != null && commandSettings != null)
                useCompanyCode = !defaultWoSettings.EnabledCategoriesForCompanyCode.IsNullOrEmpty() && defaultWoSettings.EnabledCategoriesForCompanyCode.Contains(commandSettings.Category);

            return useCompanyCode ? requestedCompanyCode.IfNullOrWhiteSpace(() => defaultWoSettings?.CompanyCode) : null;
        }

        public static string GetDefaultCompanyCode(this string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return GetCompanyCodeOrDefault(null, commandCode, defaultWoSettings);
        }

        public static string GetGeographicalAreaCodeOrDefault(this string requestedGeographicalAreaCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return requestedGeographicalAreaCode.IfNullOrWhiteSpace(() => defaultWoSettings.GeographicalAreaCode);
        }

        public static void ValidateSpecializedContent(IOutboundCallingSlotsConfigurationElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            if (!commandContent.StartTime.HasValue)
                throw new TrnMissingParameterException(Resources, MdmProperty.StartTime);

            if (commandContent.StartTime.Value < 0 || commandContent.StartTime.Value > 23)
            {
                string message = "The start time must be between 0 and 23";
                throw new TrnWrongParameterException(Resources, message, message, MdmProperty.StartTime.ToKvp(commandContent.StartTime.Value));
            }

            if (!commandContent.EndTime.HasValue)
                throw new TrnMissingParameterException(Resources, MdmProperty.EndTime);

            if (commandContent.EndTime.Value < 1 || commandContent.EndTime.Value > 24)
            {
                string message = "The end time must be between 1 and 24";
                throw new TrnWrongParameterException(Resources, message, message, MdmProperty.EndTime.ToKvp(commandContent.EndTime.Value));
            }

            if (commandContent.EndTime.Value <= commandContent.StartTime.Value)
            {
                string message = "The end time must be after the start time";
                throw new TrnWrongParameterException(Resources, message, message, MdmProperty.EndTime.ToKvp(commandContent.EndTime.Value));
            }

            if (!commandContent.AttemptCallWindow.HasValue)
                throw new TrnMissingParameterException(Resources, MdmProperty.AttemptCallWindow);

            if (!commandContent.InterruptWindow.HasValue)
                throw new TrnMissingParameterException(Resources, MdmProperty.InterruptWindow);

        }

        public static void ValidateSpecializedContent(IClockSynchronizationElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }

        public static void ValidateSpecializedContent(IOutboundCallElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }

        public static void ValidateSpecializedContent(IPartialLoadProfileRecoveryElectricCommandContentV1 commandContent, MdmHesPluginKind? hes, ITrnResourcesService Resources)
        {
            //Nothing to do yet
        }
    }
}
