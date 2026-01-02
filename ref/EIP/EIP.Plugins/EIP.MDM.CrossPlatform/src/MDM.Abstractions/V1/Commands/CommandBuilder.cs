using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public static class CommandBuilder
    {
        public static InternalCommandV1 Build(InternalStandAloneCommandV1 iscmd, DefaultWorkOrderCommandSettingsV1 defaultSettings, ITrnContext context)
        {
            var commandContent = CommandContentV1Helper.DeserializeCommandContent(iscmd.Service, iscmd.Code, iscmd.Request.Content, context);
            string content = null;

            bool applyMultiserviceStrategy = false;

            switch (iscmd.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        switch (iscmd.Code)
                        {
                            case MdmCommandCode.AddSubstationToHes:
                                {
                                    var specializedContent = (IAddSubstationToHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.UpdateSubstationToHes:
                                {
                                    var specializedContent = (IUpdateSubstationToHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.RemoveSubstationFromHes:
                                {
                                    var specializedContent = (IRemoveSubstationFromHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.AddTransformerToHes:
                                {
                                    var specializedContent = (IAddTransformerToHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.RemoveTransformerFromHes:
                                {
                                    var specializedContent = (IRemoveTransformerFromHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                                {
                                    var specializedContent = (IAddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                                {
                                    var specializedContent = (IRemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.AddLineToTransformerLinkToHes:
                                {
                                    var specializedContent = (IAddLineToTransformerLinkToHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                                {
                                    var specializedContent = (IRemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.InterruptionsReading:
                                {
                                    var specializedContent = (IInterruptionsReadingElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.VoltageVariationsReading:
                                {
                                    var specializedContent = (IVoltageVariationsReadingElectricCommandContentExtendedV1)commandContent;
                                    specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                                    content = specializedContent.SerializeAsJson(context);
                                }
                                break;

                            case MdmCommandCode.OutboundCallingSlotsConfiguration:
                            case MdmCommandCode.ClockSynchronization:
                            case MdmCommandCode.OutboundCall:
                            case MdmCommandCode.PartialLoadProfileRecovery:
                                {
                                    content = commandContent.SerializeAsJson(context);
                                }
                                break;

                            default:
                                {
                                    applyMultiserviceStrategy = true;
                                }
                                break;
                        }
                    }
                    break;

                case MdmServiceKind.Gas:
                case MdmServiceKind.Water:
                default:
                    {
                        applyMultiserviceStrategy = true;
                    }
                    break;
            }

            if (iscmd.Service == MdmServiceKind.All || applyMultiserviceStrategy)
            {
                switch (iscmd.Code)
                {
                    case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                        {
                            var specializedContent = (IAddDeviceToSupplyPointLinkToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                        {
                            var specializedContent = (IRemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                        {
                            var specializedContent = (IUpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.AddSupplyPointToHes:
                        {
                            var specializedContent = (IAddSupplyPointToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.RemoveSupplyPointFromHes:
                        {
                            var specializedContent = (IRemoveSupplyPointFromHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.UpdateSupplyPointToHes:
                        {
                            var specializedContent = (IUpdateSupplyPointToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.AddDeviceToHes:
                        {
                            var specializedContent = (IAddDeviceToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.RemoveDeviceFromHes:
                        {
                            var specializedContent = (IRemoveDeviceFromHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.UpdateDeviceToHes:
                        {
                            var specializedContent = (IUpdateDeviceToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.AddOperationalUnitToHes:
                        {
                            var specializedContent = (IAddOperationalUnitToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.RemoveOperationalUnitFromHes:
                        {
                            var specializedContent = (IRemoveOperationalUnitFromHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.UpdateOperationalUnitToHes:
                        {
                            var specializedContent = (IUpdateOperationalUnitToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.AddWorkForceOperatorToHes:
                        {
                            var specializedContent = (IAddWorkForceOperatorToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                        {
                            var specializedContent = (IRemoveWorkForceOperatorFromHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;

                    case MdmCommandCode.UpdateWorkForceOperatorToHes:
                        {
                            var specializedContent = (IUpdateWorkForceOperatorToHesCommandContentExtendedV1)commandContent;
                            specializedContent.FillSpecializedContentWithDefaultData(iscmd.Code, defaultSettings);

                            content = specializedContent.SerializeAsJson(context);
                        }
                        break;
                }
            }

            var command = InternalCommandV1.Create(MdmCommandSource.Standalone, iscmd.Id, iscmd.Code, content, iscmd.TargetId, true);
            return command;
        }
    }
}
