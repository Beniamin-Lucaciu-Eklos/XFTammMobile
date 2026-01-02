using System;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Meters;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        private static string GetSupplyPointCreate_Request(InternalCommandHesV1 request, AddSupplyPointToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var supplyPointRequest = new SupplyPointRequest()
            {
                RequestId = requestIdentifier,
                Action = SupplyPointRequestAction.Create,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            supplyPointRequest.Create = new SupplyPointRequestCreate()
            {
                SupplyPointCode = request.SupplyPointCode,
                SupplyPointRole = MapSupplyPointRoleType(content.PhysicalDeliveryPointsCategory),
                PositionAddress = content.PositionAddress,
                PositionMunicipality = content.PositionMunicipality,
                SupplyPointGroup = content.SupplyPointGroup,     
                LineExternalId = content.LineExternalId,
            };

            return supplyPointRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetSupplyPointUpdate_Request(InternalCommandHesV1 request, UpdateSupplyPointToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var supplyPointRequest = new SupplyPointRequest()
            {
                RequestId = requestIdentifier,
                Action = SupplyPointRequestAction.Update,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode,
            };

            supplyPointRequest.Update = new SupplyPointRequestUpdate()
            {
                SupplyPointCode = request.SupplyPointCode,
                SupplyPointRole = MapSupplyPointRoleType(content.PhysicalDeliveryPointsCategory),
                PositionAddress = content.PositionAddress,
                PositionMunicipality = content.PositionMunicipality,
                SupplyPointGroup = content.SupplyPointGroup,
                LineExternalId = content.LineExternalId,
            };

            return supplyPointRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetSupplyPointRemove_Request(InternalCommandHesV1 request, RemoveSupplyPointFromHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var supplyPointRequest = new SupplyPointRequest()
            {
                RequestId = requestIdentifier,
                Action = SupplyPointRequestAction.Delete,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            supplyPointRequest.Delete = new SupplyPointRequestDelete()
            {
                SupplyPointCode = request.SupplyPointCode,
            };

            return supplyPointRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetMeterCreate_Request(InternalCommandHesV1 request, AddDeviceToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var meterRequest = new MeterRequest()
            {
                RequestId = requestIdentifier,
                Action = MeterRequestAction.Create,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            meterRequest.Create = new MeterRequestCreate()
            {
                MeterSerialNumber = request.TargetExternalId,
                MeterInventoryStatus = MapMeterInventoryStatus(content.DeviceStatusKind)
            };

            return meterRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetMeterUpdate_Request(InternalCommandHesV1 request, UpdateDeviceToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var meterRequest = new MeterRequest()
            {
                RequestId = requestIdentifier,
                Action = MeterRequestAction.Update,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            meterRequest.Update = new MeterRequestUpdate()
            {
                MeterSerialNumber = request.TargetExternalId,
                MeterInventoryStatus = MapMeterInventoryStatus(content.DeviceStatusKind),
            };

            return meterRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetMeterRemove_Request(InternalCommandHesV1 request, RemoveDeviceFromHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var meterRequest = new MeterRequest()
            {
                RequestId = requestIdentifier,
                Action = MeterRequestAction.Delete,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            meterRequest.Delete = new MeterRequestDelete()
            {
                MeterSerialNumber = request.TargetExternalId,
            };

            return meterRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetDeviceToSupplyPointLinkCreate_Request(InternalCommandHesV1 request, AddDeviceToSupplyPointLinkToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var supplyPointMeterInventoryRequest = new SupplyPointMeterInventoryRequest()
            {
                RequestId = requestIdentifier,
                Action = SupplyPointMeterInventoryRequestAction.AddMeterToSupplyPoint,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            supplyPointMeterInventoryRequest.AddMeterToSupplyPoint = new SupplyPointMeterInventoryRequestAddMeterToSupplyPoint()
            {
                SupplyPointCode = request.SupplyPointCode,
                MeterSerialNumber = request.TargetExternalId,
                InstallationDate = content.InstallationDate.Value.AsUnspecified(),
            };

            return supplyPointMeterInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetDeviceToSupplyPointLinkUpdate_Request(InternalCommandHesV1 request, UpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var supplyPointMeterInventoryRequest = new SupplyPointMeterInventoryRequest()
            {
                RequestId = requestIdentifier,
                Action = SupplyPointMeterInventoryRequestAction.UpdateSupplyPointMeterInfo,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            supplyPointMeterInventoryRequest.UpdateSupplyPointMeterInfo = new SupplyPointMeterInventoryRequestUpdateSupplyPointMeterInfo()
            {
                SupplyPointCode = request.SupplyPointCode,
                MeterSerialNumber = request.TargetExternalId,
                InstallationDate = content.InstallationDate.Value.AsUnspecified(),
                MeterStatus = content.RemovalDate.HasValue ? MeterStatusType.Removed : MeterStatusType.Installed,
            };

            if (content.RemovalDate.HasValue)
            {
                supplyPointMeterInventoryRequest.UpdateSupplyPointMeterInfo.RemovalDateSpecified = true;
                supplyPointMeterInventoryRequest.UpdateSupplyPointMeterInfo.RemovalDate = content.RemovalDate.Value.AsUnspecified();
            }

            return supplyPointMeterInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetDeviceToSupplyPointLinkRemove_Request(InternalCommandHesV1 request, RemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var supplyPointMeterInventoryRequest = new SupplyPointMeterInventoryRequest()
            {
                RequestId = requestIdentifier,
                Action = SupplyPointMeterInventoryRequestAction.RemoveMeterFromSupplyPoint,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            supplyPointMeterInventoryRequest.RemoveMeterFromSupplyPoint = new SupplyPointMeterInventoryRequestRemoveMeterFromSupplyPoint()
            {
                SupplyPointCode = request.SupplyPointCode,
                MeterSerialNumber = request.TargetExternalId,
                RemovalDate = content.RemovalDate.Value.AsUnspecified(),
            };

            return supplyPointMeterInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetAddOperationalUnitToHes_Request(InternalCommandHesV1 request, AddOperationalUnitToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var operationalUnitRequest = new OperationalUnitRequest()
            {
                RequestId = requestIdentifier,
                Action = OperationalUnitRequestAction.Create,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            operationalUnitRequest.Create = new OperationalUnitRequestCreate()
            {
                OperationalUnitId = request.TargetExternalId,
                OperationalUnitDescription = content.Description,                
            };

            if (content.Kind.HasValue)
            {
                operationalUnitRequest.Create.OperationalUnitKindSpecified = true;
                operationalUnitRequest.Create.OperationalUnitKind = MapOperationalUnitKind(content.Kind.Value);
            }

            return operationalUnitRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetUpdateOperationalUnitToHes_Request(InternalCommandHesV1 request, UpdateOperationalUnitToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var operationalUnitRequest = new OperationalUnitRequest()
            {
                RequestId = requestIdentifier,
                Action = OperationalUnitRequestAction.Update,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            operationalUnitRequest.Update = new OperationalUnitRequestUpdate()
            {
                OperationalUnitId = request.TargetExternalId,
                OperationalUnitDescription = content.Description,
            };

            if (content.Kind.HasValue)
            {
                operationalUnitRequest.Update.OperationalUnitKindSpecified = true;
                operationalUnitRequest.Update.OperationalUnitKind = MapOperationalUnitKind(content.Kind.Value);
            }

            return operationalUnitRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetRemoveOperationalUnitFromHes_Request(InternalCommandHesV1 request, RemoveOperationalUnitFromHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var operationalUnitRequest = new OperationalUnitRequest()
            {
                RequestId = requestIdentifier,
                Action = OperationalUnitRequestAction.Delete,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            operationalUnitRequest.Delete = new OperationalUnitRequestDelete()
            {
                OperationalUnitId = request.TargetExternalId,
            };

            return operationalUnitRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetOperatorCreate_Request(InternalCommandHesV1 request, AddWorkForceOperatorToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var operatorRequest = new OperatorRequest()
            {
                RequestId = requestIdentifier,
                Action = OperatorRequestAction.Create,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            operatorRequest.Create = new OperatorRequestCreate()
            {
                OperatorId = request.TargetExternalId,
                OperationalUnitId = content.OperationalUnitExternalId?.ToArray(),
                OperatorDescription = content.Description,
                OperatorEmail = content.Email
            };

            return operatorRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetOperatorUpdate_Request(InternalCommandHesV1 request, UpdateWorkForceOperatorToHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var operatorRequest = new OperatorRequest()
            {
                RequestId = requestIdentifier,
                Action = OperatorRequestAction.Update,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            operatorRequest.Update = new OperatorRequestUpdate()
            {
                OperatorId = request.TargetExternalId,
                OperationalUnitId = content.OperationalUnitExternalId?.ToArray(),
                OperatorDescription = content.Description,
                OperatorEmail = content.Email
            };

            return operatorRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetOperatorDelete_Request(InternalCommandHesV1 request, RemoveWorkForceOperatorFromHesCommandContentExtendedV1 content)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            var operatorRequest = new OperatorRequest()
            {
                RequestId = requestIdentifier,
                Action = OperatorRequestAction.Delete,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
                CompanyCode = content.CompanyCode
            };

            operatorRequest.Delete = new OperatorRequestDelete()
            {
                OperatorId = request.TargetExternalId,
            };

            return operatorRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static OperationalUnitKindType MapOperationalUnitKind(MdmOperationalUnitKind kind)
        {
            switch (kind)
            {
                case MdmOperationalUnitKind.External:
                    return OperationalUnitKindType.External;

                case MdmOperationalUnitKind.Internal:
                default:
                    return OperationalUnitKindType.Internal;
            }
        }

        private static MeterInventoryStatusType MapMeterInventoryStatus(MdmDeviceStatusKind? statusKind)
        {
            switch (statusKind.Value)
            {
                case MdmDeviceStatusKind.Available:
                    return MeterInventoryStatusType.Available;
                case MdmDeviceStatusKind.Installed:
                    return MeterInventoryStatusType.Installed;
                case MdmDeviceStatusKind.Verify:
                    return MeterInventoryStatusType.Verification;
                case MdmDeviceStatusKind.Removed:
                    return MeterInventoryStatusType.Dismissed;
                default:
                    throw new TrnNotSupportedException($"MdmDeviceStatusKind {statusKind} not supported");
            }
        }

        private static SupplyPointRoleType MapSupplyPointRoleType(MdmPhysicalDeliveryPointsCategory? category)
        {
            switch (category)
            {
                case MdmPhysicalDeliveryPointsCategory.ElectricVirtualOutput:
                    return SupplyPointRoleType.VirtualOutput;
                case MdmPhysicalDeliveryPointsCategory.ElectricExchange:
                    return SupplyPointRoleType.Exchange;
                case MdmPhysicalDeliveryPointsCategory.ElectricOutput:
                    return SupplyPointRoleType.Output;
                case MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure:
                    return SupplyPointRoleType.CabinMeasure;
                case MdmPhysicalDeliveryPointsCategory.ElectricOutputInterconnection:
                    return SupplyPointRoleType.OutputInterconnection;
                case MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasureInput:
                    return SupplyPointRoleType.CabinMeasureInput;
                case MdmPhysicalDeliveryPointsCategory.ElectricProduction:
                    return SupplyPointRoleType.Production;
                case MdmPhysicalDeliveryPointsCategory.ElectricChargingStation:
                    return SupplyPointRoleType.ChargingStation;
                case MdmPhysicalDeliveryPointsCategory.ElectricSDAAbsorption:
                    return SupplyPointRoleType.SDAAbsorption;
                case MdmPhysicalDeliveryPointsCategory.ElectricSDARelease:
                    return SupplyPointRoleType.SDARelease;
                case MdmPhysicalDeliveryPointsCategory.ElectricInputInterconnection:
                    return SupplyPointRoleType.InputInterconnection;
                default:
                    throw new TrnNotSupportedException($"MdmPhysicalDeliveryPointsCategory {category} not supported");
            }
        }

        public static InternalCommandV1 MapMeterResponse(MeterResponse responseItem)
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
                OutcomeDate = responseItem.MessageTimestamp,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationMeterResponse,
                    Raw = responseItem.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (responseItem.Outcome == Queues.StandardIntegration.Electric.Masterfiles.Meters.OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(responseItem.ErrorCode, responseItem.ErrorMessage)
                };
            }

            return item;
        }

        public static InternalCommandV1 MapSupplyPointResponse(SupplyPointResponse responseItem)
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
                OutcomeDate = responseItem.MessageTimestamp,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationSupplyPointResponse,
                    Raw = responseItem.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (responseItem.Outcome == Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints.OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(responseItem.ErrorCode, responseItem.ErrorMessage)
                };
            }

            return item;
        }

        public static InternalCommandV1 MapSupplyPointMeterInventoryResponse(SupplyPointMeterInventoryResponse responseItem)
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
                OutcomeDate = responseItem.MessageTimestamp,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationSupplyPointMeterInventoryResponse,
                    Raw = responseItem.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (responseItem.Outcome == Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory.OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(responseItem.ErrorCode, responseItem.ErrorMessage)
                };
            }

            return item;
        }

        public static InternalCommandV1 MapOperatorResponse(OperatorResponse responseItem)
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
                OutcomeDate = responseItem.MessageTimestamp,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationOperatorResponse,
                    Raw = responseItem.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (responseItem.Outcome == Queues.StandardIntegration.Electric.Masterfiles.Operators.OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(responseItem.ErrorCode, responseItem.ErrorMessage)
                };
            }

            return item;
        }

        public static InternalCommandV1 MapOperationalUnitResponse(OperationalUnitResponse responseItem)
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
                OutcomeDate = responseItem.MessageTimestamp,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationOperationalUnitResponse,
                    Raw = responseItem.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (responseItem.Outcome == Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits.OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(responseItem.ErrorCode, responseItem.ErrorMessage)
                };
            }

            return item;
        }

        private static MdmCommandStatus MapMdmCommandStatus(Queues.StandardIntegration.Electric.Masterfiles.Meters.OutcomeType outcome)
        {
            switch (outcome)
            {
                case Queues.StandardIntegration.Electric.Masterfiles.Meters.OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case Queues.StandardIntegration.Electric.Masterfiles.Meters.OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints.OutcomeType outcome)
        {
            switch (outcome)
            {
                case Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints.OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints.OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory.OutcomeType outcome)
        {
            switch (outcome)
            {
                case Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory.OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory.OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(Queues.StandardIntegration.Electric.Masterfiles.Operators.OutcomeType outcome)
        {
            switch (outcome)
            {
                case Queues.StandardIntegration.Electric.Masterfiles.Operators.OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case Queues.StandardIntegration.Electric.Masterfiles.Operators.OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits.OutcomeType outcome)
        {
            switch (outcome)
            {
                case Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits.OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits.OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }
    }
}
