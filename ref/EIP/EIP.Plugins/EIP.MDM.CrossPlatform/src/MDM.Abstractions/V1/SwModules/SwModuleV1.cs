using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules
{
    /// <summary>
    /// A Sw Module
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwModuleV1 : SwModuleBaseInfoV1
    {
        /// <summary>
        /// Id of the Sw Module
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Code of the Sw Module
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Description of the Sw Module
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Application of the Sw Module
        /// </summary>
        [TrnMap(MdmProperty.Application)]
        public TrnEnum<TrnApplicationKind> Application { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
               .Add(nameof(Id), Id)
               .Add(nameof(Code), Code)
               .Add(nameof(Description), Description)
               .AddIf(() => nameof(Application), Application?.Value);
        }
    }
}