using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Specialized info of a command 
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    [KnownType(typeof(SupplyManagmentGasCommandContentV1))]
    [KnownType(typeof(PrimaryHesReferenceGasCommandContentV1))]
    [KnownType(typeof(SecondaryHesReferenceGasCommandContentV1))]
    [KnownType(typeof(ConfigurationInBoundGasCommandContentV1))]
    [KnownType(typeof(LoadProfileReprogrammingElectricCommandContentV1))]
    [KnownType(typeof(MeasurementReprogrammingElectricCommandContentV1))]
    public class CommandContentV1 : ITrnDto
    {
        /// <summary>
        /// Command code, see <see cref="MdmCommandCode"/> 
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Serialized class content of request, depending on Code property
        /// <list type="bullet">
        /// <item>SupplyManagement: SupplyManagmentGasCommandContentV1</item>
        /// <item>PrimaryHesReference: PrimaryHesReferenceGasCommandContentV1</item>
        /// <item>SecondaryHesReference: SecondaryHesReferenceGasCommandContentV1</item>
        /// <item>AutoConnect: ConfigurationInBoundGasCommandContentV1</item>
        /// <item>Whatever string starting with "cus_" (no sensitive case): MDM does not know content, HES specific</item>
        /// </list>
        /// </summary>
        [TrnMap(TrnProperty.Raw)]
        public string Raw { get; set; }
    }
}
