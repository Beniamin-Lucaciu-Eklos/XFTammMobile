using System;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.LowVoltageNetwork.Inventory;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        private static LowVoltageNetworkInventoryRequest CreateLowVoltageNetworkInventoryRequestBase(InternalCommandHesV1 request)
        {
            var lowVoltageNetworkInventoryRequest = new LowVoltageNetworkInventoryRequest()
            {
                RequestId = BuildRequestIdentifier(request),
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
            };

            return lowVoltageNetworkInventoryRequest;
        }

        private static string GetAddSubstationToHes_Request(InternalCommandHesV1 request, AddSubstationToHesElectricCommandContentExtendedV1 addSubstationToHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = addSubstationToHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.AddSubstation;

            lowVoltageNetworkInventoryRequest.AddSubstation = new LowVoltageNetworkInventoryRequestAddSubstation()
            {
                SubstationCode = addSubstationToHes.SubstationCode,
                SubstationDescription = addSubstationToHes.SubstationDescription,
                SubstationExternalId = request.TargetExternalId,
                Location = addSubstationToHes.Location,
                Street = addSubstationToHes.Street,
                HouseNumber = addSubstationToHes.HouseNumber,
                GeographicalAreaCode = addSubstationToHes.GeographicalAreaCode,
                NormativeArea = addSubstationToHes.NormativeArea
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetUpdateSubstationToHes_Request(InternalCommandHesV1 request, UpdateSubstationToHesElectricCommandContentExtendedV1 updateSubstationToHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = updateSubstationToHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.UpdateSubstation;

            lowVoltageNetworkInventoryRequest.UpdateSubstation = new LowVoltageNetworkInventoryRequestUpdateSubstation()
            {
                SubstationCode = updateSubstationToHes.SubstationCode,
                SubstationDescription = updateSubstationToHes.SubstationDescription,
                SubstationExternalId = request.TargetExternalId,
                Location = updateSubstationToHes.Location,
                Street = updateSubstationToHes.Street,
                HouseNumber = updateSubstationToHes.HouseNumber,
                GeographicalAreaCode = updateSubstationToHes.GeographicalAreaCode,
                NormativeArea = updateSubstationToHes.NormativeArea
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetRemoveSubstationFromHes_Request(InternalCommandHesV1 request, RemoveSubstationFromHesElectricCommandContentExtendedV1 removeSubstationFromHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = removeSubstationFromHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.RemoveSubstation;

            lowVoltageNetworkInventoryRequest.RemoveSubstation = new LowVoltageNetworkInventoryRequestRemoveSubstation()
            {
                SubstationExternalId = request.TargetExternalId,
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetAddTransformerToHes_Request(InternalCommandHesV1 request, AddTransformerToHesElectricCommandContentExtendedV1 addTransformerToHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = addTransformerToHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.AddTransformerToSubstation;

            lowVoltageNetworkInventoryRequest.AddTransformerToSubstation = new LowVoltageNetworkInventoryRequestAddTransformerToSubstation()
            {
                TransformerCode = addTransformerToHes.TransformerCode,
                TransformerExternalId = request.TargetExternalId,
                SubstationExternalId = addTransformerToHes.SubstationExternalId,
                TransformerTechnologySpecified = !addTransformerToHes.TransformerTechnology.IsNullOrWhiteSpace(),
                TransformerTechnology = MapTransformerTechnology(addTransformerToHes.TransformerTechnology)
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetAddLineToTransformerLinkToHes_Request(InternalCommandHesV1 request, AddLineToTransformerLinkToHesElectricCommandContentExtendedV1 addLineToTransformerLinkToHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = addLineToTransformerLinkToHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.AddLineToTransformer;

            lowVoltageNetworkInventoryRequest.AddLineToTransformer = new LowVoltageNetworkInventoryRequestAddLineToTransformer()
            {
                TransformerCode = addLineToTransformerLinkToHes.TransformerCode,
                TransformerExternalId = addLineToTransformerLinkToHes.TransformerExternalId,
                LineCode = addLineToTransformerLinkToHes.LineCode,
                LineExternalId = request.TargetExternalId
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetRemoveTransformerFromHes_Request(InternalCommandHesV1 request, RemoveTransformerFromHesElectricCommandContentExtendedV1 removeTransformerFromHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = removeTransformerFromHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.RemoveTransformer;

            lowVoltageNetworkInventoryRequest.RemoveTransformer = new LowVoltageNetworkInventoryRequestRemoveTransformer()
            {
                TransformerExternalId = request.TargetExternalId,
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GeAddSupplyPointToTransformerLinkToHes_Request(InternalCommandHesV1 request, AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1 addSupplyPointToTransformerLinkToHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = addSupplyPointToTransformerLinkToHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.AddSupplyPointToTransformer;

            lowVoltageNetworkInventoryRequest.AddSupplyPointToTransformer = new LowVoltageNetworkInventoryRequestAddSupplyPointToTransformer()
            {
                SupplyPointCode = request.SupplyPointCode,
                Feeder = addSupplyPointToTransformerLinkToHes.Feeder,
                NetworkConnectionPoint = addSupplyPointToTransformerLinkToHes.NetworkConnectionPoint,
                XCoordinate = addSupplyPointToTransformerLinkToHes.XCoordinate,
                YCoordinate = addSupplyPointToTransformerLinkToHes.YCoordinate,
                TransformerExternalId = request.TargetExternalId
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GeRemoveSupplyPointToTransformerLinkFromHes_Request(InternalCommandHesV1 request, RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1 removeSupplyPointToTransformerLinkFromHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = removeSupplyPointToTransformerLinkFromHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.RemoveSupplyPointFromTransformer;

            lowVoltageNetworkInventoryRequest.RemoveSupplyPointFromTransformer = new LowVoltageNetworkInventoryRequestRemoveSupplyPointFromTransformer()
            {
                SupplyPointCode = request.SupplyPointCode,
                TransformerExternalId = request.TargetExternalId
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static string GeRemoveLineToTransformerLinkFromHes_Request(InternalCommandHesV1 request, RemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1 removeLineToTransformerLinkFromHes)
        {
            var lowVoltageNetworkInventoryRequest = CreateLowVoltageNetworkInventoryRequestBase(request);
            lowVoltageNetworkInventoryRequest.CompanyCode = removeLineToTransformerLinkFromHes.CompanyCode;
            lowVoltageNetworkInventoryRequest.Action = LowVoltageNetworkInventoryRequestAction.RemoveLineFromTransformer;

            lowVoltageNetworkInventoryRequest.RemoveLineFromTransformer = new LowVoltageNetworkInventoryRequestRemoveLineFromTransformer()
            {
                LineCode = removeLineToTransformerLinkFromHes.LineCode,
                LineExternalId = request.TargetExternalId
            };

            return lowVoltageNetworkInventoryRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static TransformerTechnologyType MapTransformerTechnology(string technology)
        {
            switch (technology)
            {
                case "LT":
                    return TransformerTechnologyType.LT;
                case "MM":
                    return TransformerTechnologyType.MM;
                case "ST":
                default:
                    return TransformerTechnologyType.ST;
            }
        }

        public static InternalCommandV1 MapLowVoltageNetworkInventoryResponse(LowVoltageNetworkInventoryResponse responseItem)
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
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationLowVoltageNetworkInventoryResponse,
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
    }
}
