using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica
{
    public static class AtlanticaMasterfileCommandsV1Helper
    {
        public static List<StandAloneCommandRequestInfo> CreateCommandRequestInfo(EventTriggerV1 eventTrigger, List<string> deviceIds, IMdmContext context)
        {
            var result = new List<StandAloneCommandRequestInfo>();

            var triggerAction = eventTrigger.Action;
            switch (triggerAction)
            {
                case MdmEventTriggerAction.EnelMasterfileDeviceCreate:
                    {
                        var triggerMainInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalTriggerMainInfo>(context);
                        if (triggerMainInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerMainInfo.WarehouseDeviceId))
                        {
                            var commandContent = BuildAddDeviceToHesCommandContentV1(triggerMainInfo);
                            var requestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerMainInfo, commandContent, MdmCommandCode.AddDeviceToHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.EnelMasterfileDeviceUpdate:
                    {
                        var triggerMainInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalTriggerMainInfo>(context);
                        if (triggerMainInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerMainInfo.WarehouseDeviceId))
                        {
                            var commandContent = BuildUpdateDeviceToHesCommandContentV1(triggerMainInfo);
                            var requestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerMainInfo, commandContent, MdmCommandCode.UpdateDeviceToHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.EnelMasterfileDeviceDelete:
                    {
                        var triggerMainInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalTriggerMainInfo>(context);
                        if (triggerMainInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerMainInfo.WarehouseDeviceId))
                        {
                            var commandContent = BuildRemoveDeviceFromHesCommandContentV1(triggerMainInfo);
                            var requestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerMainInfo, commandContent, MdmCommandCode.RemoveDeviceFromHes, context);
                            result.Add(requestInfo);
                        }
                     }
                    break;
                case MdmEventTriggerAction.ExtMasterfileSupplyPointCreate:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildAddSupplyPointToHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildMasterfileSupplyPointRequestInfo(triggerInfo, commandContent, MdmCommandCode.AddSupplyPointToHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildUpdateSupplyPointToHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildMasterfileSupplyPointRequestInfo(triggerInfo, commandContent, MdmCommandCode.UpdateSupplyPointToHes, context);
                            result.Add(requestInfo);
                        }
                     }
                    break;
                case MdmEventTriggerAction.ExtMasterfileSupplyPointDelete:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildRemoveSupplyPointFromHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildMasterfileSupplyPointRequestInfo(triggerInfo, commandContent, MdmCommandCode.RemoveSupplyPointFromHes, context);
                            result.Add(requestInfo);
                        }
                     }
                    break;
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation:
                    {
                        var triggerMainInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalTriggerMainInfo>(context);
                        if (triggerMainInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerMainInfo.WarehouseDeviceId))
                        {
                            var commandContent = BuildAddDeviceToSupplyPointLinkToHesCommandContentV1(triggerMainInfo);
                            var requestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerMainInfo, commandContent, MdmCommandCode.AddDeviceToSupplyPointLinkToHes, context);
                            result.Add(requestInfo);
                        }
                     }
                    break;
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(context);
                        if (triggerInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerInfo.WarehouseDeviceId))
                        {
                            var commandContent = BuildUpdateDeviceToSupplyPointLinkToHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerInfo, commandContent, MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, context);
                            result.Add(requestInfo);
                        }
                     }
                    break;
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalDeviceRemovalTriggerInfo>(context);
                        if (triggerInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerInfo.WarehouseDeviceId))
                        {
                            var commandContent = BuildRemoveDeviceToSupplyPointLinkFromHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerInfo, commandContent, MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, context);
                            result.Add(requestInfo);
                        }
                     }
                    break;
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute:
                    {
                        var triggerSubstituteInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalDeviceSubstitutionTriggerInfo>(context);

                        if (triggerSubstituteInfo?.RemovalInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerSubstituteInfo.RemovalInfo.WarehouseDeviceId))
                        {
                            var removeCommandContent = BuildRemoveDeviceToSupplyPointLinkFromHesCommandContentV1ForSubstitution(triggerSubstituteInfo.RemovalInfo);
                            var removeRequestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerSubstituteInfo.RemovalInfo, removeCommandContent, MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, context);

                            result.Add(removeRequestInfo);
                        }

                        if (triggerSubstituteInfo?.InstallationInfo?.WarehouseDeviceId != null && deviceIds.Contains(triggerSubstituteInfo.InstallationInfo.WarehouseDeviceId))
                        {
                            var addCommandContent = BuildAddDeviceToSupplyPointLinkToHesCommandContentV1(triggerSubstituteInfo.InstallationInfo);
                            var addRequestInfo = BuildMasterfileDeviceAndSupplyPointRequestInfo(triggerSubstituteInfo.InstallationInfo, addCommandContent, MdmCommandCode.AddDeviceToSupplyPointLinkToHes, context);

                            result.Add(addRequestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalWorkforceOperatorCreateTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildAddWorkForceOperatorToHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildWorkForceOperatorRequestInfo(triggerInfo, commandContent, MdmCommandCode.AddWorkForceOperatorToHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildUpdateWorkForceOperatorToHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildWorkForceOperatorRequestInfo(triggerInfo, commandContent, MdmCommandCode.UpdateWorkForceOperatorToHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalWorkforceOperatorDeleteTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildRemoveWorkForceOperatorFromHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildWorkForceOperatorRequestInfo(triggerInfo, commandContent, MdmCommandCode.RemoveWorkForceOperatorFromHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalWorkforceOperationalUnitCreateTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildAddOperationalUnitToHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildWorkForceOperationlUnitRequestInfo(triggerInfo, commandContent, MdmCommandCode.AddOperationalUnitToHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalWorkforceOperationalUnitUpdateTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildUpdateOperationalUnitToHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildWorkForceOperationlUnitRequestInfo(triggerInfo, commandContent, MdmCommandCode.UpdateOperationalUnitToHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete:
                    {
                        var triggerInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalWorkforceOperationalUnitDeleteTriggerInfo>(context);
                        if (triggerInfo != null)
                        {
                            var commandContent = BuildRemoveOperationalUnitFromHesCommandContentV1(triggerInfo);
                            var requestInfo = BuildWorkForceOperationlUnitRequestInfo(triggerInfo, commandContent, MdmCommandCode.RemoveOperationalUnitFromHes, context);
                            result.Add(requestInfo);
                        }
                    }
                    break;
                default:
                    throw new Exception($"Cannot create command request content from trigger action {triggerAction}");
            }

            return result;
        }

        public static List<string> GetDeviceIds(EventTriggerV1 eventTrigger, IMdmContext context)
        {
            var deviceIds = new List<string>();

            var triggerAction = eventTrigger.Action;
            switch (triggerAction)
            {
                case MdmEventTriggerAction.EnelMasterfileDeviceCreate:
                case MdmEventTriggerAction.EnelMasterfileDeviceUpdate:
                case MdmEventTriggerAction.EnelMasterfileDeviceDelete:
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation:
                    {
                        var triggerMainInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalTriggerMainInfo>(context);
                        deviceIds.Add(triggerMainInfo?.WarehouseDeviceId);
                    }
                    break;
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate:
                    {
                        var triggerMainInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(context);
                        deviceIds.Add(triggerMainInfo?.WarehouseDeviceId);
                    }
                    break;
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove:
                    {
                        var triggerMainInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalDeviceRemovalTriggerInfo>(context);
                        deviceIds.Add(triggerMainInfo?.WarehouseDeviceId);
                    }
                    break;
                case MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute:
                    {
                        var triggerSubstituteInfo = eventTrigger.AdditionalInfo?.TryDeserializeJson<InternalDeviceSubstitutionTriggerInfo>(context);

                        if (triggerSubstituteInfo?.RemovalInfo?.WarehouseDeviceId != null)
                            deviceIds.Add(triggerSubstituteInfo.RemovalInfo.WarehouseDeviceId);
                        if (triggerSubstituteInfo?.InstallationInfo?.WarehouseDeviceId != null)
                            deviceIds.Add(triggerSubstituteInfo.InstallationInfo.WarehouseDeviceId);
                    }
                    break;
                default:
                    break;
            }

            return deviceIds;
        }

        private static StandAloneCommandRequestInfo BuildMasterfileSupplyPointRequestInfo(InternalSupplyPointConfigurationTriggerInfo triggerInfo, ICommandContent commandContent, string commandCode, IMdmContext context)
        {
            var commandInfo = new StandAloneCommandRequestInfo();

            // NOTE: Code could be null in case of device removal. In that case use OldCode.
            var supplyPointCode = triggerInfo.Code ?? triggerInfo.OldCode;
            commandInfo.TargetExternalId = supplyPointCode;
            commandInfo.ServiceKind = triggerInfo.Service;
            commandInfo.SupplyPointCode = supplyPointCode;
            commandInfo.ContentExtended = new CommandContentExt()
            {
                CommandCode = commandCode,
                CommandContent = commandContent
            };

            return commandInfo;
        }

        private static StandAloneCommandRequestInfo BuildMasterfileDeviceAndSupplyPointRequestInfo(InternalTriggerMainInfo triggerMainInfo, ICommandContent commandContent, string commandCode, IMdmContext context)
        {
            var commandInfo = new StandAloneCommandRequestInfo();

            // NOTE: SerialNumber could be null in case of device removal. In that case use OldSerialNumber.
            commandInfo.TargetExternalId = triggerMainInfo.SerialNumber ?? triggerMainInfo.OldSerialNumber;
            commandInfo.ServiceKind = triggerMainInfo.ServiceKind;
            commandInfo.SupplyPointCode = triggerMainInfo.SupplyPointCode;
            commandInfo.ContentExtended = new CommandContentExt()
            {
                CommandCode = commandCode,
                CommandContent = commandContent
            };

            return commandInfo;
        }

        private static StandAloneCommandRequestInfo BuildWorkForceOperatorRequestInfo(InternalWorkforceOperatorConfigurationTriggerInfo triggerInfo, ICommandContent commandContent, string commandCode, IMdmContext context)
        {
            var commandInfo = new StandAloneCommandRequestInfo();

            commandInfo.TargetExternalId = triggerInfo.ExternalId;
            commandInfo.ServiceKind = MdmServiceKind.All;
            commandInfo.SupplyPointCode = null;
            commandInfo.ContentExtended = new CommandContentExt()
                {
                    CommandCode = commandCode,
                    CommandContent = commandContent
                };

            return commandInfo;
        }

        private static StandAloneCommandRequestInfo BuildWorkForceOperationlUnitRequestInfo(InternalWorkforceOperationalUnitConfigurationTriggerInfo triggerInfo, ICommandContent commandContent, string commandCode, IMdmContext context)
        {
            var commandInfo = new StandAloneCommandRequestInfo();

            commandInfo.TargetExternalId = triggerInfo.ExternalId;
            commandInfo.ServiceKind = MdmServiceKind.All;
            commandInfo.SupplyPointCode = null;
            commandInfo.ContentExtended = new CommandContentExt()
            {
                CommandCode = commandCode,
                CommandContent = commandContent
            };

            return commandInfo;
        }

        private static ICommandContent BuildAddDeviceToHesCommandContentV1(InternalTriggerMainInfo info)
        {
            var content = new AddDeviceToHesCommandContentV1()
            {
                DeviceStatusKind = info.DeviceStatus,
            };
            return content;
        }

        private static ICommandContent BuildUpdateDeviceToHesCommandContentV1(InternalTriggerMainInfo info)
        {
            var content = new UpdateDeviceToHesCommandContentV1()
            {
                DeviceStatusKind = info.DeviceStatus,
            };
            return content;
        }

        private static ICommandContent BuildRemoveDeviceFromHesCommandContentV1(InternalTriggerMainInfo info)
        {
            var content = new RemoveDeviceFromHesCommandContentV1();
            return content;
        }

        private static ICommandContent BuildAddSupplyPointToHesCommandContentV1(InternalSupplyPointConfigurationTriggerInfo info)
        {
            string address = BuildAddress(info.Street, info.StreetNumber, info.StreetNumberExtension);

            var content = new AddSupplyPointToHesCommandContentV1()
            {
                PhysicalDeliveryPointsCategory = info.PhysicalDeliveryPointsCategory,
                SupplyPointGroup = info.SupplyPointGroup,
                PositionAddress = address,
                PositionMunicipality = info.Municipality,
                LineExternalId = info.LineExternalId,
            };

            return content;
        }

        private static ICommandContent BuildUpdateSupplyPointToHesCommandContentV1(InternalSupplyPointConfigurationTriggerInfo info)
        {
            string address = BuildAddress(info.Street, info.StreetNumber, info.StreetNumberExtension);

            var content = new UpdateSupplyPointToHesCommandContentV1()
            {
                PhysicalDeliveryPointsCategory = info.PhysicalDeliveryPointsCategory,
                SupplyPointGroup = info.SupplyPointGroup,
                PositionAddress = address,
                PositionMunicipality = info.Municipality,
                LineExternalId = info.LineExternalId,
            };

            return content;
        }

        private static ICommandContent BuildRemoveSupplyPointFromHesCommandContentV1(InternalSupplyPointConfigurationTriggerInfo info)
        {
            var content = new RemoveSupplyPointFromHesCommandContentV1();
            return content;
        }

        private static ICommandContent BuildAddDeviceToSupplyPointLinkToHesCommandContentV1(InternalTriggerMainInfo info)
        {
            var content = new AddDeviceToSupplyPointLinkToHesCommandContentV1()
            {
                InstallationDate = info.InstallationDate
            };
            return content;
        }

        private static ICommandContent BuildUpdateDeviceToSupplyPointLinkToHesCommandContentV1(InternalDeviceConfigurationTriggerInfo info)
        {
            var content = new UpdateDeviceToSupplyPointLinkToHesCommandContentV1()
            {
                InstallationDate = info.InstallationDate,
                RemovalDate = info.RemovalDate
            };
            return content;
        }

        private static ICommandContent BuildRemoveDeviceToSupplyPointLinkFromHesCommandContentV1(InternalDeviceRemovalTriggerInfo info)
        {
            var content = new RemoveDeviceToSupplyPointLinkFromHesCommandContentV1()
            {
                RemovalDate = info.RemovalDate
            };
            return content;
        }

        private static ICommandContent BuildRemoveDeviceToSupplyPointLinkFromHesCommandContentV1ForSubstitution(InternalDeviceRemovalTriggerInfo info)
        {
            var content = new RemoveDeviceToSupplyPointLinkFromHesCommandContentV1()
            {
                RemovalDate = info.RemovalDate
            };
            return content;
        }

        private static ICommandContent BuildAddWorkForceOperatorToHesCommandContentV1(InternalWorkforceOperatorCreateTriggerInfo info)
        {
            var content = new AddWorkForceOperatorToHesCommandContentV1()
            {
                Description = info.Description,
                Email = info.Email.IsNullOrEmpty() ? null : info.Email,
                OperationalUnitExternalId = info.OperationalUnits.Select(item => item.ExternalId).ToList()
            };
            return content;
        }

        private static ICommandContent BuildUpdateWorkForceOperatorToHesCommandContentV1(InternalWorkforceOperatorUpdateTriggerInfo info)
        {
            var content = new UpdateWorkForceOperatorToHesCommandContentV1()
            {
                Description = info.Description,
                Email = info.Email.IsNullOrEmpty() ? null : info.Email,
                OperationalUnitExternalId = info.OperationalUnits.Select(item => item.ExternalId).ToList()
            };
            return content;
        }

        private static ICommandContent BuildRemoveWorkForceOperatorFromHesCommandContentV1(InternalWorkforceOperatorDeleteTriggerInfo info)
        {
            var content = new RemoveWorkForceOperatorFromHesCommandContentV1();
            return content;
        }

        private static ICommandContent BuildAddOperationalUnitToHesCommandContentV1(InternalWorkforceOperationalUnitCreateTriggerInfo info)
        {
            var content = new AddOperationalUnitToHesCommandContentV1()
            {
                Description = info.Description,
                Kind = WorkForceSynchronizationHelper.MapOperationalUnitKind(info.Kind)
            };
            return content;
        }

        private static ICommandContent BuildUpdateOperationalUnitToHesCommandContentV1(InternalWorkforceOperationalUnitUpdateTriggerInfo info)
        {
            var content = new UpdateOperationalUnitToHesCommandContentV1()
            {
                Description = info.Description,
                Kind = WorkForceSynchronizationHelper.MapOperationalUnitKind(info.Kind)
            };
            return content;
        }

        private static ICommandContent BuildRemoveOperationalUnitFromHesCommandContentV1(InternalWorkforceOperationalUnitDeleteTriggerInfo info)
        {
            var content = new RemoveOperationalUnitFromHesCommandContentV1();
            return content;
        }

        private static string BuildAddress(string street, int? streetNumber, string streetNumberExtension)
        {
            string address = $"{street} {streetNumber} {streetNumberExtension}";
            return address;
        }
    }
}
