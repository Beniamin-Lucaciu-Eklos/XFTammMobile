using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Request of remote stand-alone command
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    [KnownType(typeof(AddSubstationToHesElectricCommandContentV1))]
    [KnownType(typeof(UpdateSubstationToHesElectricCommandContentV1))]
    [KnownType(typeof(RemoveSubstationFromHesElectricCommandContentV1))]
    [KnownType(typeof(AddTransformerToHesElectricCommandContentV1))]
    [KnownType(typeof(RemoveTransformerFromHesElectricCommandContentV1))]
    [KnownType(typeof(AddSupplyPointToTransformerLinkToHesElectricCommandContentV1))]
    [KnownType(typeof(RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentV1))]
    [KnownType(typeof(AddLineToTransformerLinkToHesElectricCommandContentV1))]
    [KnownType(typeof(RemoveLineToTransformerLinkFromHesElectricCommandContentV1))]
    [KnownType(typeof(AddDeviceToHesElectricCommandContentV1))]
    [KnownType(typeof(UpdateDeviceToHesElectricCommandContentV1))]
    [KnownType(typeof(RemoveDeviceFromHesElectricCommandContentV1))]
    [KnownType(typeof(AddOperationalUnitToHesCommandContentV1))]
    [KnownType(typeof(UpdateOperationalUnitToHesCommandContentV1))]
    [KnownType(typeof(RemoveOperationalUnitFromHesCommandContentV1))]
    [KnownType(typeof(AddWorkForceOperatorToHesCommandContentV1))]
    [KnownType(typeof(UpdateWorkForceOperatorToHesCommandContentV1))]
    [KnownType(typeof(RemoveWorkForceOperatorFromHesCommandContentV1))]
    [KnownType(typeof(AddDeviceToSupplyPointLinkToHesCommandContentV1))]
    [KnownType(typeof(UpdateDeviceToSupplyPointLinkToHesCommandContentV1))]
    [KnownType(typeof(RemoveDeviceToSupplyPointLinkFromHesCommandContentV1))]
    [KnownType(typeof(AddSupplyPointToHesCommandContentV1))]
    [KnownType(typeof(UpdateSupplyPointToHesCommandContentV1))]
    [KnownType(typeof(RemoveSupplyPointFromHesCommandContentV1))]
    public class StandAloneCommandRequestV1
    {
        /// <summary>
        /// Request Id, chosen by caller, should be unique
        /// </summary>
        public string RequestId { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Id of the command target, e.g. device serial number form meter
        /// </summary>
        public string TargetExternalId { get; set; }

        /// <summary>
        /// Reference to external command (e.g. RETI command Id)
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Code, <see cref="MdmCommandCode"/> for managed values 
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// Requested command Start date
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Command deadline
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Description of operator asking for command
        /// </summary>
        public string OperatorDescription { get; set; }

        /// <summary>
        /// External company code (e.g. IDN for RETI)
        /// </summary>
        public string ExternalCompanyCode { get; set; }

        /// <summary>
        /// Code of Software making the request, <see cref="MdmErpCode"/> for managed values
        /// </summary>
        public string ErpCode { get; set; }

        /// <summary>
        /// Serialized class content of request, depending on Code property.
        /// <list type="bullet">
        /// <item>Service Electric:
        /// <list type="bullet">
        /// <item>AddSubstationToHes: AddSubstationToHesElectricCommandContentV1</item>
        /// <item>UpdateSubstationToHes: UpdateSubstationToHesElectricCommandContentV1</item>
        /// <item>RemoveSubstationFromHes: RemoveSubstationFromHesElectricCommandContentV1</item>
        /// <item>AddTransformerToHes: AddTransformerToHesElectricCommandContentV1</item>
        /// <item>RemoveTransformerFromHes: RemoveTransformerFromHesElectricCommandContentV1</item>
        /// <item>AddSupplyPointToTransformerLinkToHes: AddSupplyPointToTransformerLinkToHesElectricCommandContentV1</item>
        /// <item>RemoveSupplyPointToTransformerLinkFromHes: RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentV1</item> 
        /// <item>AddLineToTransformerLinkToHesElectricCommandContentV1</item> 
        /// <item>RemoveLineToTransformerLinkFromHesElectricCommandContentV1</item> 
        /// <item>AddDeviceToHesElectricCommandContentV1</item> 
        /// <item>UpdateDeviceToHesElectricCommandContentV1</item> 
        /// <item>RemoveDeviceFromHesElectricCommandContentV1</item> 
        /// <item>AddOperationalUnitToHesCommandContentV1</item> 
        /// <item>UpdateOperationalUnitToHesCommandContentV1</item> 
        /// <item>RemoveOperationalUnitFromHesCommandContentV1</item> 
        /// <item>AddWorkForceOperatorToHesCommandContentV1</item> 
        /// <item>UpdateWorkForceOperatorToHesCommandContentV1</item> 
        /// <item>RemoveWorkForceOperatorFromHesCommandContentV1</item> 
        /// <item>AddDeviceToSupplyPointLinkToHesCommandContentV1</item> 
        /// <item>UpdateDeviceToSupplyPointLinkToHesCommandContentV1</item> 
        /// <item>RemoveDeviceToSupplyPointLinkFromHesCommandContentV1</item> 
        /// <item>AddSupplyPointToHesCommandContentV1</item> 
        /// <item>UpdateSupplyPointToHesCommandContentV1</item> 
        /// <item>RemoveSupplyPointFromHesCommandContentV1</item> 
        /// </list>
        /// </item>       
        /// </list>  
        /// </summary>
        public StandAloneCommandContentV1 Content { get; set; }

        /// <summary>
        /// Creation strategy, <see cref="MdmStandAloneCommandCreationStrategy"/> for managed values 
        /// </summary>
        public MdmStandAloneCommandCreationStrategy? CreationStrategy { get; set; }

        /// <summary>
        /// Preparatory Id: id of the command to execute before this request
        /// </summary>
        public string PreparatoryId { get; set; }
    }
}
