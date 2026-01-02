using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static partial class EnelTwoBeatV1XmlMappingHelper
    {
        private static string GetEnterLVN_Insert_Lvs_Request(InternalCommandHesV1 command, AddSubstationToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList enterLvsInsReq = new enterLvnRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvsInsReq.insertLvsRequest = new enterLvnRequestListInsertLvsRequest[1];

            enterLvsInsReq.insertLvsRequest[0] = new enterLvnRequestListInsertLvsRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvsExternalId = command.TargetExternalId,
                lvsCode = requestContent.SubstationCode,
                lvsName = requestContent.SubstationDescription,
                geographicalAreaCode = requestContent.GeographicalAreaCode,
                location = requestContent.Location,
                street = requestContent.Street,
                houseNumber = requestContent.HouseNumber
            };

            return enterLvsInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Insert_Lvs_Request1_2(InternalCommandHesV1 command, AddSubstationToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList1_2 enterLvsInsReq = new enterLvnRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvsInsReq.insertLvsRequest = new enterLvnRequestListInsertLvsRequest1_2[1];

            enterLvsInsReq.insertLvsRequest[0] = new enterLvnRequestListInsertLvsRequest1_2()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvsExternalId = command.TargetExternalId,
                lvsCode = requestContent.SubstationCode,
                lvsName = requestContent.SubstationDescription,
                geographicalAreaCode = requestContent.GeographicalAreaCode,
                location = requestContent.Location,
                street = requestContent.Street,
                houseNumber = requestContent.HouseNumber,
                xCoordinate = requestContent.XCoordinate,
                yCoordinate = requestContent.YCoordinate,
                zCoordinate = requestContent.ZCoordinate
            };

            return enterLvsInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Update_Lvs_Request(InternalCommandHesV1 command, UpdateSubstationToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList enterLvsUpdReq = new enterLvnRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvsUpdReq.updateLvsRequest = new enterLvnRequestListUpdateLvsRequest[1];

            enterLvsUpdReq.updateLvsRequest[0] = new enterLvnRequestListUpdateLvsRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvsExternalId = command.TargetExternalId,
                lvsCode = requestContent.SubstationCode,
                lvsName = requestContent.SubstationDescription,
                geographicalAreaCode = requestContent.GeographicalAreaCode,
                location = requestContent.Location,
                street = requestContent.Street,
                houseNumber = requestContent.HouseNumber,
            };

            return enterLvsUpdReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Update_Lvs_Request1_2(InternalCommandHesV1 command, UpdateSubstationToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList1_2 enterLvsUpdReq = new enterLvnRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvsUpdReq.updateLvsRequest = new enterLvnRequestListUpdateLvsRequest1_2[1];

            enterLvsUpdReq.updateLvsRequest[0] = new enterLvnRequestListUpdateLvsRequest1_2()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvsExternalId = command.TargetExternalId,
                lvsCode = requestContent.SubstationCode,
                lvsName = requestContent.SubstationDescription,
                geographicalAreaCode = requestContent.GeographicalAreaCode,
                location = requestContent.Location,
                street = requestContent.Street,
                houseNumber = requestContent.HouseNumber,
                xCoordinate = requestContent.XCoordinate,
                yCoordinate = requestContent.YCoordinate,
                zCoordinate = requestContent.ZCoordinate
            };

            return enterLvsUpdReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Remove_Lvs_Request(InternalCommandHesV1 command, RemoveSubstationFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList enterLvsRemReq = new enterLvnRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvsRemReq.removeLvsRequest = new enterLvnRequestListRemoveLvsRequest[1];

            enterLvsRemReq.removeLvsRequest[0] = new enterLvnRequestListRemoveLvsRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvsExternalId = command.TargetExternalId,
            };

            return enterLvsRemReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Remove_Lvs_Request1_2(InternalCommandHesV1 command, RemoveSubstationFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList1_2 enterLvsRemReq = new enterLvnRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvsRemReq.removeLvsRequest = new enterLvnRequestListRemoveLvsRequest1_2[1];

            enterLvsRemReq.removeLvsRequest[0] = new enterLvnRequestListRemoveLvsRequest1_2()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvsExternalId = command.TargetExternalId,
            };

            return enterLvsRemReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Insert_Lvt_Request(InternalCommandHesV1 command, AddTransformerToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList enterLvtInsReq = new enterLvnRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvtInsReq.insertLvtRequest = new enterLvnRequestListInsertLvtRequest[1];

            enterLvtInsReq.insertLvtRequest[0] = new enterLvnRequestListInsertLvtRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
                lvtCode = requestContent.TransformerCode,
                lvtTechnologySpecified = !requestContent.TransformerTechnology.IsNullOrWhiteSpace(),
                lvtTechnology = MapTransformerTechnology(requestContent.TransformerTechnology),
                lvsExternalId = requestContent.SubstationExternalId
            };

            return enterLvtInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Insert_Lvt_Request1_2(InternalCommandHesV1 command, AddTransformerToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList1_2 enterLvtInsReq = new enterLvnRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvtInsReq.insertLvtRequest = new enterLvnRequestListInsertLvtRequest1_2[1];

            enterLvtInsReq.insertLvtRequest[0] = new enterLvnRequestListInsertLvtRequest1_2()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
                lvtCode = requestContent.TransformerCode,
                lvtTechnology = requestContent.TransformerTechnology,
                lvsExternalId = requestContent.SubstationExternalId
            };

            return enterLvtInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Remove_Lvt_Request(InternalCommandHesV1 command, RemoveTransformerFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList enterLvtRemReq = new enterLvnRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvtRemReq.requestListIdentifier = requestIdentifier;

            enterLvtRemReq.removeLvtRequest = new enterLvnRequestListRemoveLvtRequest[1];

            enterLvtRemReq.removeLvtRequest[0] = new enterLvnRequestListRemoveLvtRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
            };

            return enterLvtRemReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Remove_Lvt_Request1_2(InternalCommandHesV1 command, RemoveTransformerFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList1_2 enterLvtRemReq = new enterLvnRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterLvtRemReq.requestListIdentifier = requestIdentifier;

            enterLvtRemReq.removeLvtRequest = new enterLvnRequestListRemoveLvtRequest1_2[1];

            enterLvtRemReq.removeLvtRequest[0] = new enterLvnRequestListRemoveLvtRequest1_2()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
            };

            return enterLvtRemReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Insert_SupplyPoint_Lvt_Request(InternalCommandHesV1 command, AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList enterSpLvtInsReq = new enterLvnRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterSpLvtInsReq.insertSpLvtLinkRequest = new enterLvnRequestListInsertSpLvtLinkRequest[1];

            enterSpLvtInsReq.insertSpLvtLinkRequest[0] = new enterLvnRequestListInsertSpLvtLinkRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
                supplyPointId = command.SupplyPointCode,
                feeder = requestContent.Feeder,
                networkConnectionPoint = requestContent.NetworkConnectionPoint,
                xCoordinate = requestContent.XCoordinate,
                yCoordinate = requestContent.YCoordinate
            };

            return enterSpLvtInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Insert_SupplyPoint_Lvt_Request1_2(InternalCommandHesV1 command, AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList1_2 enterSpLvtInsReq = new enterLvnRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterSpLvtInsReq.insertSpLvtLinkRequest = new enterLvnRequestListInsertSpLvtLinkRequest1_2[1];

            enterSpLvtInsReq.insertSpLvtLinkRequest[0] = new enterLvnRequestListInsertSpLvtLinkRequest1_2()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
                supplyPointId = command.SupplyPointCode,
                feeder = requestContent.Feeder,
                networkConnectionPoint = requestContent.NetworkConnectionPoint,
                xCoordinate = requestContent.XCoordinate,
                yCoordinate = requestContent.YCoordinate
            };

            return enterSpLvtInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Remove_SupplyPoint_Lvt_Request(InternalCommandHesV1 command, RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList enterSpLvtRemReq = new enterLvnRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterSpLvtRemReq.removeSpLvtLinkRequest = new enterLvnRequestListRemoveSpLvtLinkRequest[1];

            enterSpLvtRemReq.removeSpLvtLinkRequest[0] = new enterLvnRequestListRemoveSpLvtLinkRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
                supplyPointId = command.SupplyPointCode
            };

            return enterSpLvtRemReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterLVN_Remove_SupplyPoint_Lvt_Request1_2(InternalCommandHesV1 command, RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterLvnRequestList1_2 enterSpLvtRemReq = new enterLvnRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterSpLvtRemReq.removeSpLvtLinkRequest = new enterLvnRequestListRemoveSpLvtLinkRequest1_2[1];

            enterSpLvtRemReq.removeSpLvtLinkRequest[0] = new enterLvnRequestListRemoveSpLvtLinkRequest1_2()
            {
                requestId = requestIdentifier,
                itemId = 0,
                lvtExternalId = command.TargetExternalId,
                supplyPointId = command.SupplyPointCode
            };

            return enterSpLvtRemReq.SerializeAsXml(Encoding.UTF8);
        }

        private static enterLvnRequestListInsertLvtRequestLvtTechnology MapTransformerTechnology(string technology)
        {
            switch (technology)
            {
                case "LT":
                    return enterLvnRequestListInsertLvtRequestLvtTechnology.LT;
                case "MM":
                    return enterLvnRequestListInsertLvtRequestLvtTechnology.MM;
                case "ST":
                default: // rif: "R: 2G Megareti: LVN" di mercoledì 10/03/2021 16:27
                    return enterLvnRequestListInsertLvtRequestLvtTechnology.ST;
            }
        }
    }
}

